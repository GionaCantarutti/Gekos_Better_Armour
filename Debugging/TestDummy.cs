using BepInEx.Unity.IL2CPP.Utils;
using Comfort.Common;
using Diz.Jobs;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GekosBetterArmour.Debugging
{
    static class TestDummy
    {
        private const float HEALTH = 999999;
        private static readonly Vector3 position = new(-2, 0, 13);

        private static readonly Dictionary<string, string> vests = new()
        {
            { "Soft armour only", "5b44cd8b86f774503d30cba2" }, //IOTV Gen4
            { "SAPI", "5b44cd8b86f774503d30cba2" },
            { "Korund", "5f5f41476bdad616ad46d631" },
            { "6B13", "5c0e53c886f7747fa54205c7" }
        };

        public static bool Outdated;
        private static Player dummy;
        private static bool spawning;

        public static void Update(HideoutGame hideout, MonoBehaviour runner)
        {
            if (spawning) return;

            if (dummy != null && (Outdated || !DebugSettings.Dummy.Value)) Remove(hideout);
            Outdated = false;
            if (dummy == null && DebugSettings.Dummy.Value) runner.StartCoroutine(Spawn(hideout));
        }

        private static void Remove(HideoutGame hideout)
        {
            hideout._players.Remove(dummy.ProfileId);
            dummy.Dispose();
            AssetPoolObject.ReturnToPool(dummy.gameObject);
            dummy = null;
        }

        private static IEnumerator Spawn(HideoutGame hideout)
        {
            spawning = true;

            var wave = new Il2CppSystem.Collections.Generic.List<CountTypeBotWave>();
            wave.Add(new CountTypeBotWave(1, WildSpawnType.assault, BotDifficulty.normal));
            var generating = PatchConstants.BackEndSession.LoadBots(wave);
            while (!generating.IsCompleted) yield return null;

            Profile scav = generating.Result[0];
            foreach (var part in scav.Health.BodyParts.Values) part.Health.Current = part.Health.Maximum = HEALTH;
            Dress(scav.Inventory.Equipment, hideout.PlayerOwner.HideoutPlayer.OriginalInventory.Inventory.Equipment);

            var loading = HideoutPlayer.UpdateHideoutBundles(scav, JobYieldPriority.Low);
            while (!loading.IsCompleted) yield return null;

            Func<float> sensitivity = () => 1;
            var creating = LocalPlayer.Create(hideout.GameWorld, hideout.NextPlayerId(), position, Quaternion.Euler(0, 180, 0), "Player", "",
                EPointOfView.ThirdPerson, scav, true, hideout.UpdateQueue, Player.EUpdateMode.Auto, Player.EUpdateMode.Auto,
                AppEnvironment.Config.CharacterController.BotPlayerMode, sensitivity, sensitivity, new DumbStatisticsManager().Cast<IStatisticsManager>(),
                ThirdPersonCustomizationFilter.Default.Cast<ICustomizationFilter>(), null, ELocalMode.TRAINING, false, true);
            while (!creating.IsCompleted) yield return null;

            dummy = creating.Result;
            //The hideout cleans up everyone in this list when it closes
            hideout._players.Add(dummy.ProfileId, dummy);

            foreach (BodyPartCollider part in dummy._hitColliders)
            {
                if (part.BodyPartType is EBodyPart.Head or EBodyPart.LeftArm or EBodyPart.RightArm) part.Collider.enabled = false;
            }

            //The hideout can't play voices other than yours and throws errors, so make it think it's always busy talking
            dummy.Speaker.ReleaseTime = float.MaxValue;
            dummy.Speaker._importance = int.MaxValue;

            spawning = false;
        }

        private static void Dress(InventoryEquipment equipment, InventoryEquipment playerEquipment)
        {
            foreach (EquipmentSlot type in Enum.GetValues<EquipmentSlot>())
            {
                if (type is EquipmentSlot.Pockets or EquipmentSlot.SecuredContainer or EquipmentSlot.Dogtag) continue;
                Slot slot = equipment.GetSlot(type);
                if (slot?.ContainedItem != null) slot.RemoveItemWithoutRestrictions();
            }

            if (DebugSettings.DummyCopiesPlayer.Value)
            {
                foreach (EquipmentSlot type in new[] { EquipmentSlot.ArmorVest, EquipmentSlot.TacticalVest })
                {
                    Item worn = playerEquipment.GetSlot(type).ContainedItem;
                    if (worn != null) equipment.GetSlot(type).AddWithoutRestrictions(worn.CloneItem());
                }
            }
            else if (vests.TryGetValue(DebugSettings.DummyArmour.Value, out string id))
            {
                equipment.GetSlot(EquipmentSlot.ArmorVest).AddWithoutRestrictions(CreateVest(id));
            }
        }

        private static Item CreateVest(string id)
        {
            Item vest = Singleton<ItemFactory>.Instance.GetPresetItem(id);
            foreach (Slot slot in vest.Cast<CompoundItem>().Slots)
            {
                if (!IsWanted(slot.ID.ToLower())) slot.RemoveItemWithoutRestrictions();
            }
            return vest;
        }

        private static bool IsWanted(string slot)
        {
            if (!slot.Contains("plate")) return true;
            if (DebugSettings.DummyArmour.Value == "Soft armour only") return false;
            if (slot.Contains("front")) return DebugSettings.DummyFrontPlate.Value;
            if (slot.Contains("back")) return DebugSettings.DummyBackPlate.Value;
            return DebugSettings.DummySidePlates.Value;
        }

        //Otherwise the same shot would do more and more damage as the armour wears out
        public static void Repair(Player player)
        {
            if (dummy == null || player != dummy) return;

            var armours = new Il2CppSystem.Collections.Generic.List<ArmorComponent>();
            player.Inventory.GetPutOnArmorsNonAlloc(armours);
            foreach (ArmorComponent armour in armours) armour.Repairable.Durability = armour.Repairable.MaxDurability;
        }
    }
}

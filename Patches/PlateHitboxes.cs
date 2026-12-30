using Comfort.Common;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace GekosBetterArmour.Patches
{
    class PlateHitboxes : ModulePatch
    {
        //The game pools bodies, so one that already got resized can come back on a boss that should have vanilla sizes. Nothing gets recreated here, only resized
        private static readonly Dictionary<EArmorPlateCollider, Bounds> vanilla = new();

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.SetupHitColliders));
        }

        [PatchPostfix]
        private static void Postfix(Player __instance) => UpdatePlates(__instance);

        public static void UpdateEveryone()
        {
            if (!Singleton<GameWorld>.Instantiated) return;
            foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList) UpdatePlates(player);
        }

        private static void UpdatePlates(Player player)
        {
            bool affected = IsAffected(player);

            foreach (ArmorPlateCollider plate in player._armorPlateColliders)
            {
                BoxCollider box = plate.GetComponent<BoxCollider>();
                vanilla.TryAdd(plate.ArmorPlateColliderType, new Bounds(box.center, box.size));
                Bounds bounds = vanilla[plate.ArmorPlateColliderType];

                if (affected && Settings.ResizePlates.Value) bounds = Resize(bounds, plate.ArmorPlateColliderType);
                box.center = bounds.center;
                box.size = bounds.size;

                //Extra hitboxes that vanilla plates have around them
                foreach (Collider extra in plate.GetComponentsInChildren<Collider>(true))
                {
                    if (extra.name is "Left" or "Right") extra.gameObject.SetActive(!affected || Settings.PlatesCoverArmpits.Value);
                    if (extra.name == "Top") extra.gameObject.SetActive(!affected || Settings.PlatesCoverCollarbones.Value);
                }

#if DEBUG
                Debugging.PlateDrawing.Update(plate, bounds);
#endif
            }
        }

        //The bones are lying on their side: X goes down, Y goes forward and Z goes sideways
        private static Bounds Resize(Bounds bounds, EArmorPlateCollider type)
        {
            PlateSize plate = Settings.SizeOf(type);
            float width = plate.Width.Value / 100;
            float height = plate.Height.Value / 100;

            Vector3 center = bounds.center + Vector3.left * plate.Offset.Value / 100;
            Vector3 size = type.ToString().Contains("side")
                ? new Vector3(height, width, bounds.size.z)
                : new Vector3(height, bounds.size.y, width);
            return new Bounds(center, size);
        }

        public static bool IsAffected(Player player)
        {
            if (Settings.AffectBosses.Value) return true;

            //The game has an IsBoss for this, but it also counts PMCs, raiders and rogues
            string role = player.Profile.Info.Settings?.Role.ToString() ?? "";
            return !role.StartsWith("boss") && role is not ("followerBigPipe" or "followerBirdEye");
        }
    }
}

using EFT;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace GekosBetterArmour.Patches
{
    class OuterTorsoDamage : ModulePatch
    {
        //Where plates are supposed to be on people that aren't wearing them
        private const EArmorPlateCollider STANDARD_PLATES =
            EArmorPlateCollider.Plate_Granit_SAPI_chest | EArmorPlateCollider.Plate_Granit_SAPI_back |
            EArmorPlateCollider.Plate_Granit_SSAPI_side_left_high | EArmorPlateCollider.Plate_Granit_SSAPI_side_right_high;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ClientGameWorld), nameof(ClientGameWorld.ShotDelegate));
        }

        [PatchPrefix]
        private static void Prefix(Shot shotResult)
        {
            //The game calls this once without a shot while loading a raid
            if (shotResult == null) return;

            //Those are bullets leaving the body, or hitting a part of it that they already went through
            if (!shotResult.IsForwardHit || shotResult.AvoidAdditionalDamage) return;

            //Is it a torso hit?
            BodyPartCollider part = shotResult.HittedBallisticCollider?.TryCast<BodyPartCollider>();
            if (part == null || part.BodyPartType != EBodyPart.Chest || part.TryCast<ArmorPlateCollider>() != null) return;

            //The neck counts as part of the chest too
            if (part.BodyPartColliderType is EBodyPartColliderType.NeckFront or EBodyPartColliderType.NeckBack) return;

            Player player = part.Player?.TryCast<Player>();
            if (player == null || !PlateHitboxes.IsAffected(player)) return;

            bool unplated = !player._armorPlateColliders.Any(plate => plate.gameObject.activeSelf);
            if (unplated && !Settings.AffectUnplated.Value) return;

            bool outer = IsOuterTorso(shotResult, player);
            if (outer) shotResult.Damage *= Settings.OuterTorsoMultiplier.Value;

            if (Settings.LogHits.Value)
            {
                Plugin.LogSource.LogInfo($"{player.Profile.Nickname} got hit in the {(outer ? "outer" : "inner")} torso ({part.BodyPartColliderType}) for {shotResult.Damage} damage before armour");
            }
        }

        public static bool IsOuterTorso(Shot shot, Player player) => !player._armorPlateColliders.Any(plate => WentThrough(shot, plate));

        //Plates that aren't being worn are only turned off, so they still follow the body and we can check against them anyway
        private static bool WentThrough(Shot shot, ArmorPlateCollider plate)
        {
            if (!plate.gameObject.activeSelf && !STANDARD_PLATES.HasFlag(plate.ArmorPlateColliderType)) return false;

            BoxCollider box = plate.GetComponent<BoxCollider>();
            Ray backwards = new Ray(plate.transform.InverseTransformPoint(shot.HitPoint), plate.transform.InverseTransformDirection(-shot.Direction));
            return new Bounds(box.center, box.size).IntersectRay(backwards);
        }
    }
}

using EFT;
using EFT.Ballistics;
using GekosBetterArmour.Patches;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace GekosBetterArmour.Debugging
{
    class HitDisplay : ModulePatch
    {
        private const int MAX_LINES = 12;
        private const float SECONDS = 8;

        private static readonly Queue<(string text, float time)> lines = new();

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ClientGameWorld), nameof(ClientGameWorld.ShotDelegate));
        }

        [PatchPrefix]
        private static void Prefix(Shot shotResult, out float __state) => __state = HealthOfHitPart(shotResult);

        [PatchPostfix]
        private static void Postfix(Shot shotResult, float __state)
        {
            BodyPartCollider part = HitPart(shotResult);
            if (part == null) return;

            Player player = part.Player.Cast<Player>();
            if (DebugSettings.ShowHits.Value && shotResult.Player?.iPlayer?.IsYourPlayer == true)
            {
                lines.Enqueue(($"{Describe(shotResult, part, player)}: {__state - HealthOfHitPart(shotResult):0.#} health lost", Time.time));
                if (lines.Count > MAX_LINES) lines.Dequeue();
            }
            TestDummy.Repair(player);
        }

        private static string Describe(Shot shot, BodyPartCollider part, Player player)
        {
            ArmorPlateCollider plate = part.TryCast<ArmorPlateCollider>();
            if (plate != null) return $"Plate ({plate.ArmorPlateColliderType})";
            if (part.BodyPartType != EBodyPart.Chest || part.BodyPartColliderType is EBodyPartColliderType.NeckFront or EBodyPartColliderType.NeckBack)
            {
                return $"{part.BodyPartType} ({part.BodyPartColliderType})";
            }
            return $"{(OuterTorsoDamage.IsOuterTorso(shot, player) ? "Outer" : "Inner")} torso ({part.BodyPartColliderType})";
        }

        private static BodyPartCollider HitPart(Shot shot)
        {
            if (shot == null || !shot.IsForwardHit || shot.AvoidAdditionalDamage) return null;
            BodyPartCollider part = shot.HittedBallisticCollider?.TryCast<BodyPartCollider>();
            return part?.Player?.TryCast<Player>() == null ? null : part;
        }

        private static float HealthOfHitPart(Shot shot)
        {
            BodyPartCollider part = HitPart(shot);
            return part == null ? 0 : part.Player.Cast<Player>().HealthController.GetBodyPartHealth(part.BodyPartType).Current;
        }

        public static void Draw()
        {
            while (lines.Count > 0 && Time.time - lines.Peek().time > SECONDS) lines.Dequeue();
            if (lines.Count == 0) return;

            GUI.Label(new Rect(20, Screen.height / 3f, 600, 400), $"<size=18>{string.Join("\n", lines.Select(line => line.text))}</size>");
        }
    }
}

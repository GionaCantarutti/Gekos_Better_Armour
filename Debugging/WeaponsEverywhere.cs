using EFT;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace GekosBetterArmour.Debugging
{
    //The whole hideout gets treated as the shooting range
    static class WeaponsEverywhere
    {
        private static bool active;

        public static void Update(HideoutPlayerOwner owner)
        {
            bool wanted = DebugSettings.WeaponsEverywhere.Value && owner.FirstPersonMode;
            if (active != wanted && !owner.HideoutPlayer.IsUpdateHideoutPlayerInventoryInProgress)
            {
                active = wanted;
                if (active) owner.EnterShootingRange();
                else owner.ExitShootingRange();
            }

            //You might have put the weapon away with escape
            if (active && owner.InShootingRange) owner.DecidePatrolStatus();
        }

        //Normally you lower the weapon when you aren't facing the targets
        public class AllowLookingAway : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(HideoutPlayerOwner), nameof(HideoutPlayerOwner.DecidePatrolStatus));
            }

            [PatchPrefix]
            private static bool Prefix(HideoutPlayerOwner __instance)
            {
                if (!active) return true;
                if (__instance.HideoutPlayer.IsInPatrol) __instance.HideoutPlayer.SetPatrol(false);
                return false;
            }
        }

        public class KeepWeaponOut : ModulePatch
        {
            protected override MethodBase GetTargetMethod()
            {
                return AccessTools.Method(typeof(ShootingRangeBehaviour), nameof(ShootingRangeBehaviour.OnExitLocation));
            }

            [PatchPrefix]
            private static bool Prefix() => !active;
        }
    }
}

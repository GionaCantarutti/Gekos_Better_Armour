using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using GekosBetterArmour.Patches;

namespace GekosBetterArmour
{
    [BepInPlugin("com.geko.gekosbetterarmour", "Geko's Better Armour", "1.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;
            Settings.Load(Config);

            new PlateHitboxes().Enable();
            new OuterTorsoDamage().Enable();

            //Lets you tweak things in the middle of a raid
            Config.SettingChanged += (_, _) => PlateHitboxes.UpdateEveryone();

#if DEBUG
            Debugging.DebugSettings.Load(Config);
            new Debugging.WeaponsEverywhere.AllowLookingAway().Enable();
            new Debugging.WeaponsEverywhere.KeepWeaponOut().Enable();
            new Debugging.HitDisplay().Enable();
            AddComponent<Debugging.DebugTools>();
#endif
        }
    }
}

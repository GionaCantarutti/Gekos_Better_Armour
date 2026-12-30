using BepInEx.Configuration;

namespace GekosBetterArmour.Debugging
{
    static class DebugSettings
    {
        private const string SECTION = "9. Debug";

        public static ConfigEntry<bool> ShowPlates;
        public static ConfigEntry<bool> ShowHits;
        public static ConfigEntry<bool> WeaponsEverywhere;

        public static ConfigEntry<bool> Dummy;
        public static ConfigEntry<string> DummyArmour;
        public static ConfigEntry<bool> DummyFrontPlate;
        public static ConfigEntry<bool> DummyBackPlate;
        public static ConfigEntry<bool> DummySidePlates;
        public static ConfigEntry<bool> DummyCopiesPlayer;

        public static void Load(ConfigFile config)
        {
            ShowPlates = config.Bind(SECTION, "Show plates", false, "Draw the hitboxes of all worn plates");
            ShowHits = config.Bind(SECTION, "Show hits on screen", false, "Show where your shots land and how much health they take");
            WeaponsEverywhere = config.Bind(SECTION, "Weapons everywhere in the hideout", false,
                "Press escape to put the weapon away and use the hideout's areas. Leave first person and come back to take it out again");

            Dummy = config.Bind(SECTION, "Dummy", false, "Put a scav with a silly high amount of health in the shooting range. It has no head and arm hitboxes");
            DummyArmour = config.Bind(SECTION, "Dummy armour", "SAPI", new ConfigDescription(
                "The 6B13 has no side plates", new AcceptableValueList<string>("None", "Soft armour only", "SAPI", "Korund", "6B13")));
            DummyFrontPlate = config.Bind(SECTION, "Dummy front plate", true);
            DummyBackPlate = config.Bind(SECTION, "Dummy back plate", true);
            DummySidePlates = config.Bind(SECTION, "Dummy side plates", true);
            DummyCopiesPlayer = config.Bind(SECTION, "Dummy copies my armour", false, "Wears the same armour and rig as you instead of what's picked in the other options");

            foreach (ConfigEntryBase entry in new ConfigEntryBase[] { Dummy, DummyArmour, DummyFrontPlate, DummyBackPlate, DummySidePlates, DummyCopiesPlayer })
            {
                config.SettingChanged += (_, change) => { if (change.ChangedSetting == entry) TestDummy.Outdated = true; };
            }
        }
    }
}

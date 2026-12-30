using BepInEx.Configuration;
using EFT;

namespace GekosBetterArmour
{
    static class Settings
    {
        public static ConfigEntry<bool> AffectBosses;

        public static ConfigEntry<float> OuterTorsoMultiplier;
        public static ConfigEntry<bool> AffectUnplated;
        public static ConfigEntry<bool> LogHits;

        public static ConfigEntry<bool> ResizePlates;
        public static ConfigEntry<bool> PlatesCoverArmpits;
        public static ConfigEntry<bool> PlatesCoverCollarbones;

        private static PlateSize frontSapi, frontKorund, backSapi, back6B13, sides;

        public static void Load(ConfigFile config)
        {
            AffectBosses = config.Bind("1. General", "Affect bosses", true,
                "If disabled bosses keep the vanilla plate hitboxes and take vanilla damage. The Goons all count as bosses, guards don't");

            OuterTorsoMultiplier = config.Bind("2. Outer torso", "Damage multiplier", 0.7f, new ConfigDescription(
                "Multiply the damage of shots that hit the chest where a plate wouldn't cover it, such as the armpits. 1 is the same as vanilla",
                new AcceptableValueRange<float>(0, 2)));
            AffectUnplated = config.Bind("2. Outer torso", "Affect people without plates", true,
                "If disabled only people wearing at least one plate get the multiplier");
            LogHits = config.Bind("2. Outer torso", "Log hits", false,
                "Write every shot to the chest in the BepInEx log. Useful if you are tweaking the plates");

            ResizePlates = config.Bind("3. Plates", "Resize plates", true,
                "If disabled plates keep their vanilla size and all of the sizes below do nothing");
            PlatesCoverArmpits = config.Bind("3. Plates", "Plates cover the armpits", false,
                "In vanilla shots to the armpits count as hitting the plate. If disabled they only have to go through soft armour, if there's any there");
            PlatesCoverCollarbones = config.Bind("3. Plates", "Plates cover the collarbones", false,
                "Same as above, but for shots that come from above the plates");

            frontSapi = new PlateSize(config, "4. Front plates (SAPI)", "Used by most vests. Vanilla is 31 x 38.5", 24, 33, -2);
            frontKorund = new PlateSize(config, "5. Front plates (Korund)", "Used by the Korund, 6B13, 6B23, Zhuk, Gzhel and Bagariy. Vanilla is 31 x 38.5", 27, 40, -7);
            backSapi = new PlateSize(config, "6. Back plates (SAPI)", "Used by nearly every vest. Vanilla is 35 x 50", 24, 33, 4);
            back6B13 = new PlateSize(config, "7. Back plates (6B13)", "Only used by the 6B13. Vanilla is 35 x 50", 27, 37, 2.5f);
            sides = new PlateSize(config, "8. Side plates", "These are the same as vanilla by default", 24, 22.35f, 0);
        }

        public static PlateSize SizeOf(EArmorPlateCollider plate) => plate switch
        {
            EArmorPlateCollider.Plate_Granit_SAPI_chest => frontSapi,
            EArmorPlateCollider.Plate_Korund_chest => frontKorund,
            EArmorPlateCollider.Plate_Granit_SAPI_back => backSapi,
            EArmorPlateCollider.Plate_6B13_back => back6B13,
            _ => sides
        };
    }

    //All in centimeters
    class PlateSize
    {
        public readonly ConfigEntry<float> Width;
        public readonly ConfigEntry<float> Height;
        public readonly ConfigEntry<float> Offset;

        public PlateSize(ConfigFile config, string section, string description, float width, float height, float offset)
        {
            Width = Bind("Width", width, 1, 60);
            Height = Bind("Height", height, 1, 60);
            Offset = Bind("Vertical offset", offset, -20, 20);

            ConfigEntry<float> Bind(string key, float value, float min, float max) =>
                config.Bind(section, key, value, new ConfigDescription($"In centimeters. {description}", new AcceptableValueRange<float>(min, max)));
        }
    }
}

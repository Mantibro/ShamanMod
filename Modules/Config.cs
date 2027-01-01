using BepInEx.Configuration;
using UnityEngine;

namespace ShamanMod.Modules
{
    public static class Config
    {
        internal static ConfigEntry<bool> CreditAcolyteHits;

        public static void ReadConfig()
        {
            CreditAcolyteHits = ShamanPlugin.instance.Config.Bind("Minions", "Credit hits to Shaman", true,
                "Credit enemy damage, hit effects and kills from Shaman summons to their living owner. Host setting.");
        }

        // this helper automatically makes config entries for disabling survivors
        public static ConfigEntry<bool> CharacterEnableConfig(string characterName, string description = "Set to false to disable this character", bool enabledDefault = true) {

            return ShamanPlugin.instance.Config.Bind<bool>("General",
                                                          "Enable " + characterName,
                                                          enabledDefault,
                                                          description);
        }
    }
}
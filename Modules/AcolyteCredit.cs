using HarmonyLib;
using RoR2;
using ShamanMod.Modules.Characters;
using ShamanMod.Modules.Survivors;
using UnityEngine.Networking;

namespace ShamanMod.Modules
{
    // Both the original constructor and the 1.5 overloads go through this signature.
    [HarmonyPatch(typeof(DamageReport), MethodType.Constructor,
        new[] { typeof(DamageInfo), typeof(HealthComponent), typeof(float), typeof(float) })]
    internal static class AcolyteCredit
    {
        private static void Prefix(DamageInfo damageInfo, HealthComponent victim, float damageDealt)
        {
            if (!NetworkServer.active || !Config.CreditAcolyteHits.Value || !(damageDealt > 0f) ||
                damageInfo == null || damageInfo.rejected || !damageInfo.attacker ||
                !damageInfo.attacker.TryGetComponent(out CharacterBody pet) || pet.isPlayerControlled ||
                !IsAcolyte(pet) || !pet.master || !pet.teamComponent)
                return;

            var team = pet.teamComponent.teamIndex;
            if (!victim || !victim.body || !victim.body.teamComponent ||
                !TeamMask.GetEnemyTeams(team).HasTeam(victim.body.teamComponent.teamIndex))
                return;

            var ownership = pet.master.minionOwnership;
            var owner = ownership && ownership.ownerMaster ? ownership.ownerMaster.GetBody() : null;
            if (!owner || owner.baseNameToken != ShamanSurvivor.SHAMAN_PREFIX + "NAME" ||
                !owner.isPlayerControlled || !owner.healthComponent || !owner.healthComponent.alive ||
                !owner.teamComponent || owner.teamComponent.teamIndex != team)
                return;

            // Damage has already been calculated with the summon's stats. The report
            // and subsequent hit and kill handlers share this instance. Never replay a hit.
            damageInfo.attacker = owner.gameObject;
        }

        private static bool IsAcolyte(CharacterBody body)
        {
            return body.baseNameToken == AcolyteCharacter.ACOLYTE_PREFIX + "NAME" ||
                   body.baseNameToken == AcolyteBeastCharacter.ACOLYTE_PREFIX + "NAME" ||
                   body.baseNameToken == AcolyteAngelCharacter.ACOLYTEANGEL_PREFIX + "NAME";
        }
    }
}

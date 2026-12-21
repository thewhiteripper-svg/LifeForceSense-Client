using EFT;

namespace LifeForceSense
{
    public static class BotCategory
    {
        public static string Of(WildSpawnType role)
        {
            switch (role)
            {
                case WildSpawnType.pmcBEAR:
                case WildSpawnType.pmcUSEC:
                case WildSpawnType.pmcBot:
                case WildSpawnType.infectedPmc:
                    return "pmc";

                case WildSpawnType.bossBully:
                case WildSpawnType.bossKilla:
                case WildSpawnType.bossKojaniy:
                case WildSpawnType.bossGluhar:
                case WildSpawnType.bossSanitar:
                case WildSpawnType.bossTagilla:
                case WildSpawnType.bossTagillaAgro:
                case WildSpawnType.bossKillaAgro:
                case WildSpawnType.bossKnight:
                case WildSpawnType.bossZryachiy:
                case WildSpawnType.bossBoar:
                case WildSpawnType.bossBoarSniper:
                case WildSpawnType.bossKolontay:
                case WildSpawnType.bossPartisan:
                    return "boss";

                case WildSpawnType.exUsec:
                case WildSpawnType.arenaFighter:
                case WildSpawnType.arenaFighterEvent:
                    return "raider";

                case WildSpawnType.sectantWarrior:
                case WildSpawnType.sectantPriest:
                case WildSpawnType.sectactPriestEvent:
                case WildSpawnType.sectantPredvestnik:
                case WildSpawnType.sectantPrizrak:
                case WildSpawnType.sectantOni:
                    return "cultist";

                case WildSpawnType.infectedAssault:
                case WildSpawnType.infectedCivil:
                case WildSpawnType.infectedLaborant:
                case WildSpawnType.infectedTagilla:
                    return "zombie";

                default:
                    return "scav";
            }
        }
    }
}

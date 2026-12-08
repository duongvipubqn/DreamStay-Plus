using DreamStay.Eternity.Models.Stats;

namespace DreamStay.Eternity.Services.Stats
{
    public static class StatEngine
    {
        public static BattleStats CalculateBaseStats(CoreStats core)
        {
            var stats = new BattleStats
            {
                STR = core.STR,
                CON = core.CON,
                DEX = core.DEX,
                INT = core.INT,
                WIS = core.WIS,
                CHA = core.CHA,

                HP = 800 + ((core.STR + core.CON) * 40),
                MP = 200 + ((core.CON + core.INT) * 10),
                HPG = 40 + ((core.CON + core.WIS) * 2),
                MPG = 20 + ((core.DEX + core.CHA) * 1),
                TPC = 100,
                TPG = 4 + ((core.STR + core.INT) * 0.2),
                AP = 10,
                APC = 20,

                PATK = 80 + ((core.STR + core.DEX) * 4),
                MATK = 80 + ((core.INT + core.WIS) * 4),
                PDEF = 80 + ((core.CON + core.DEX) * 4),
                MDEF = 80 + ((core.WIS + core.CHA) * 4),

                PPEN = 40 + ((core.STR + core.CHA) * 2),
                MPEN = 40 + ((core.INT + core.CHA) * 2),
                CRT = 5.0,
                CDMG = 150.0,

                ACC = 80 + (core.INT * 4),
                EVA = 80 + (core.DEX * 4),
                FOR = 80 + (core.STR * 4),
                MAS = 80 + (core.CON * 4),
                IMP = 80 + (core.CHA * 4),
                TEN = 80 + (core.WIS * 4),

                OMN = 0.0,
                REC = 100.0,
                AMP = 0.0,
                ABS = 0.0,

                MOV = 2,
                VIS = 5,
                RAN = 1,
                SPD = 40 + ((core.DEX + core.WIS) * 1)
            };

            return stats;
        }
    }
}

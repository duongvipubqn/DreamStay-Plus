using System;

namespace DreamStay.Eternity.Services.Turn
{
    public static class TurnManager
    {
        public static int CalculateActionValue(double speed)
        {
            double spd = Math.Max(1.0, speed);
            return (int)Math.Round(10000.0 / spd);
        }

        public static int ApplyActionAdvance(int currentWaitTicks, double advancePercent, int baseWaitTicks)
        {
            if (advancePercent >= 100.0) return 0;
            int tickCut = (int)Math.Round(baseWaitTicks * (advancePercent / 100.0));
            return Math.Max(0, currentWaitTicks - tickCut);
        }

        public static int RegenTurnAP(int currentAP, int apCapacity = 20, int regenAmount = 10)
        {
            return Math.Min(apCapacity, currentAP + regenAmount);
        }

        public static double RegenTurnTP(double currentTP, double tpGrowth, double tpCapacity = 100.0)
        {
            return Math.Min(tpCapacity, currentTP + tpGrowth);
        }

        public static (int ApCost, int Tier) CalculateMovementCost(int distance, int mov)
        {
            if (distance <= 0) return (0, 0);

            if (distance <= mov)
            {
                return (0, 1);
            }

            if (distance <= mov * 2)
            {
                int tier2Tiles = distance - mov;
                return (tier2Tiles * 1, 2);
            }

            if (distance <= mov * 3)
            {
                int tier2Tiles = mov;
                int tier3Tiles = distance - (mov * 2);
                int cost = (tier2Tiles * 1) + (tier3Tiles * 2);
                return (cost, 3);
            }

            return (999, 4);
        }
    }
}

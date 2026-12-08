using System;
using DreamStay.Eternity.Models.Combat;

namespace DreamStay.Eternity.Services.Combat
{
    public static class CombatEngine
    {
        private static readonly Random Rnd = new Random();

        public static double CalculatePenetrationRate(double penetration, double defense)
        {
            if (penetration <= 0) return 0.0;
            double raw = (penetration / (penetration + defense)) * 100.0;
            return Math.Min(100.0, Math.Max(0.0, raw));
        }

        public static double CalculateEffectiveDefense(double defense, double penetrationRate)
        {
            return Math.Max(0.0, defense * (1.0 - (penetrationRate / 100.0)));
        }

        public static double CalculateDamageMultiplier(double effectiveDefense)
        {
            return 200.0 / (200.0 + effectiveDefense);
        }

        public static DamageResult CalculateDamage(
            double rawDamage,
            string damageType,
            double attackerPen,
            double attackerAmp,
            double targetDef,
            double targetAbs,
            bool isCrit = false,
            double critDamageMultiplier = 150.0)
        {
            if (rawDamage <= 0)
            {
                return new DamageResult
                {
                    RawDamage = 0,
                    FinalDamage = 0,
                    IsHit = true,
                    IsDodged = false,
                    TargetTPGain = 0
                };
            }

            double dmg = rawDamage;

            if (isCrit && !string.Equals(damageType, "true", StringComparison.OrdinalIgnoreCase))
            {
                dmg *= (critDamageMultiplier / 100.0);
            }

            if (string.Equals(damageType, "true", StringComparison.OrdinalIgnoreCase))
            {
                dmg = dmg * (1.0 + (attackerAmp / 100.0)) * (1.0 - (Math.Max(0, Math.Min(100, targetAbs)) / 100.0));
                double finalTrueDmg = Math.Max(1.0, Math.Round(dmg));

                return new DamageResult
                {
                    RawDamage = rawDamage,
                    FinalDamage = finalTrueDmg,
                    IsHit = true,
                    IsDodged = false,
                    IsCrit = false,
                    DamageMultiplier = 1.0,
                    EffectiveDefense = 0.0,
                    PenetrationRate = 0.0,
                    TargetTPGain = 2
                };
            }

            double penRate = CalculatePenetrationRate(attackerPen, targetDef);
            double effDef = CalculateEffectiveDefense(targetDef, penRate);
            double multiplier = CalculateDamageMultiplier(effDef);

            double finalDmg = dmg * multiplier * (1.0 + (attackerAmp / 100.0)) * (1.0 - (Math.Max(0, Math.Min(100, targetAbs)) / 100.0));
            finalDmg = Math.Max(1.0, Math.Round(finalDmg));

            return new DamageResult
            {
                RawDamage = rawDamage,
                FinalDamage = finalDmg,
                IsHit = true,
                IsDodged = false,
                IsCrit = isCrit,
                DamageMultiplier = multiplier,
                EffectiveDefense = effDef,
                PenetrationRate = penRate,
                TargetTPGain = 2
            };
        }

        public static (bool IsHit, bool IsDodged, double HitRate, int TargetTPGain) CheckHit(
            double attackerAcc,
            double targetEva,
            bool isAoE = false,
            double? forcedRoll = null)
        {
            if (isAoE)
            {
                return (true, false, 100.0, 2);
            }

            if (attackerAcc <= 0 && targetEva <= 0)
            {
                return (true, false, 100.0, 2);
            }

            double rawHitRate = 20.0 + ((attackerAcc / (attackerAcc + targetEva)) * 100.0);
            double hitRate = Math.Min(95.0, Math.Max(5.0, rawHitRate));

            double roll = forcedRoll ?? (Rnd.NextDouble() * 100.0);
            bool isHit = roll <= hitRate;

            return (isHit, !isHit, hitRate, 2);
        }

        public static int CalculateFreezeBarDuration(int baseDurationTicks, double attackerImp, double targetTen)
        {
            if (baseDurationTicks <= 0) return 0;

            double deltaCC = attackerImp - targetTen;
            double ccMultiplier = 100.0;

            if (Math.Abs(deltaCC) <= 25.0)
            {
                ccMultiplier = 100.0;
            }
            else if (deltaCC > 25.0)
            {
                ccMultiplier = Math.Min(150.0, 100.0 + (deltaCC - 25.0));
            }
            else
            {
                ccMultiplier = Math.Max(50.0, 100.0 + (deltaCC + 25.0));
            }

            int finalTicks = (int)Math.Round(baseDurationTicks * (ccMultiplier / 100.0));
            return Math.Max(1, finalTicks);
        }

        public static bool CheckBehavioralCC(double attackerImp, double targetTen, double? forcedRoll = null)
        {
            double raw = 50.0 + ((attackerImp / (attackerImp + targetTen)) * 50.0);
            double successRate = Math.Min(95.0, Math.Max(5.0, raw));

            double roll = forcedRoll ?? (Rnd.NextDouble() * 100.0);
            return roll <= successRate;
        }

        public static DisplacementResult CalculateDisplacement(int baseDistance, double attackerFor, double targetMas)
        {
            double masEff = Math.Max(0.0, targetMas - attackerFor);
            int negated = (int)Math.Floor(masEff / 50.0);
            int maxAllowed = Math.Max(0, baseDistance - negated);

            return new DisplacementResult
            {
                RequestedDistance = baseDistance,
                MaxAllowedTiles = maxAllowed,
                NegatedTiles = negated,
                IsImmune = (maxAllowed == 0),
                TriggeredWallSlam = false,
                CollisionDamage = 0.0,
                ApplyRootUntilNextTurn = false
            };
        }

        public static double CalculateWallSlamDamage(
            double attackerFor,
            double targetMas,
            int remainingTiles,
            double targetPdef,
            double attackerAmp = 0.0,
            double targetAbs = 0.0)
        {
            if (remainingTiles <= 0) return 0.0;

            double baseCollision = attackerFor + (targetMas * 0.5);
            double rawCollisionDmg = baseCollision * remainingTiles;

            double penRate = CalculatePenetrationRate(0, targetPdef);
            double effDef = CalculateEffectiveDefense(targetPdef, penRate);
            double multiplier = CalculateDamageMultiplier(effDef);

            double finalDmg = rawCollisionDmg * multiplier * (1.0 + (attackerAmp / 100.0)) * (1.0 - (Math.Max(0, Math.Min(100, targetAbs)) / 100.0));
            return Math.Max(1.0, Math.Round(finalDmg));
        }
    }
}

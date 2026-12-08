using System;
using System.Collections.Generic;
using System.Linq;
using DreamStay.Eternity.Models.Combat;
using DreamStay.Eternity.Models.Grid;
using DreamStay.Eternity.Services.Combat;
using DreamStay.Eternity.Services.Grid;

namespace DreamStay.Eternity.Heroes
{
    public class SkillMetadata
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public int ApCost { get; set; }
        public double MpCost { get; set; }
        public double TpCost { get; set; }
        public int Range { get; set; }
        public int AoeRadius { get; set; }
        public string DamageType { get; set; } // physical, magical, true, heal
        public bool SelfTarget { get; set; }
        public string Description { get; set; }
    }

    public abstract class DawnseekerBaseHandler : IHeroHandler
    {
        protected static readonly Random Rnd = new Random();
        public abstract string HeroCode { get; }

        public virtual void InitializeState(CombatantState self) { }
        public virtual void OnTurnStart(CombatantState self, List<CombatantState> allCombatants) { }
        public virtual void OnTurnEnd(CombatantState self, List<CombatantState> allCombatants) { }

        public abstract SkillExecutionResult HandleSkillAction(
            SkillActionRequest request,
            CombatantState caster,
            List<CombatantState> allCombatants,
            Dictionary<HexCoordinates, TerrainTile> mapTiles);

        protected static SkillExecutionResult Fail(string msg)
        {
            return new SkillExecutionResult { Success = false, Handled = true, LogMessage = msg };
        }

        protected static bool TrySpendResources(CombatantState caster, int ap, double mp, double tp, out string err)
        {
            if (caster.IsStunned || caster.IsFrozen)
            {
                err = $"{caster.Name} đang bị khống chế, không thể dùng kỹ năng!";
                return false;
            }
            if (caster.CurrentAP < ap)
            {
                err = $"Không đủ AP (cần {ap} AP, hiện có {caster.CurrentAP} AP).";
                return false;
            }
            if (caster.CurrentMP < mp)
            {
                err = $"Không đủ MP (cần {mp:0} MP, hiện có {caster.CurrentMP:0} MP).";
                return false;
            }
            if (caster.CurrentTP < tp)
            {
                err = $"Chưa đủ Nộ TP (cần {tp:0} TP, hiện có {caster.CurrentTP:0} TP).";
                return false;
            }
            caster.CurrentAP -= ap;
            caster.CurrentMP -= mp;
            caster.CurrentTP -= tp;
            err = null;
            return true;
        }

        protected static double ApplyDamageToTarget(CombatantState target, double dmg)
        {
            double remaining = dmg;
            if (target.Shield > 0)
            {
                double absorbed = Math.Min(target.Shield, remaining);
                target.Shield -= absorbed;
                remaining -= absorbed;
            }
            target.CurrentHP = Math.Max(0, target.CurrentHP - remaining);
            return dmg;
        }

        protected static string ExecuteSingleStrike(
            CombatantState caster,
            CombatantState target,
            double rawDamage,
            string damageType,
            double bonusPen,
            double bonusCritPct,
            bool isAoE,
            Dictionary<HexCoordinates, TerrainTile> mapTiles,
            out double dealt)
        {
            dealt = 0;
            double targetEva = target.Stats.EVA;
            if (mapTiles != null && mapTiles.TryGetValue(target.Coordinates, out var tile) && tile.Type == TerrainType.Brush)
            {
                targetEva += 25.0; // Brush tactical evasion
            }

            var hitCheck = CombatEngine.CheckHit(caster.Stats.ACC, targetEva, isAoE);
            if (!hitCheck.IsHit)
            {
                target.CurrentTP = Math.Min(target.MaxTP, target.CurrentTP + hitCheck.TargetTPGain);
                return $"{target.Name} đã NÉ ĐÒN thành công (Tỉ lệ trúng {hitCheck.HitRate:0.#}%)!";
            }

            double critChance = Math.Min(100.0, Math.Max(0.0, caster.Stats.CRT + bonusCritPct));
            bool isCrit = !string.Equals(damageType, "true", StringComparison.OrdinalIgnoreCase) &&
                          (Rnd.NextDouble() * 100.0) <= critChance;

            double pen = (damageType == "magical" ? caster.Stats.MPEN : caster.Stats.PPEN) + bonusPen;
            double def = damageType == "magical" ? target.Stats.MDEF : target.Stats.PDEF;

            var dmgResult = CombatEngine.CalculateDamage(
                rawDamage,
                damageType,
                pen,
                caster.Stats.AMP,
                def,
                target.Stats.ABS,
                isCrit,
                caster.Stats.CDMG);

            dealt = ApplyDamageToTarget(target, dmgResult.FinalDamage);
            target.CurrentTP = Math.Min(target.MaxTP, target.CurrentTP + dmgResult.TargetTPGain);

            string critTag = dmgResult.IsCrit ? " 💥CHÍ MẠNG!" : "";
            string typeLabel = damageType == "true" ? "Chuẩn" : (damageType == "magical" ? "Phép" : "Vật lý");
            return $"{target.Name} nhận {dmgResult.FinalDamage:0} ST {typeLabel}{critTag} (Xuyên giáp {dmgResult.PenetrationRate:0.#}%)";
        }

        protected static string TryKnockback(
            CombatantState caster,
            CombatantState target,
            int baseDistance,
            List<CombatantState> allCombatants,
            Dictionary<HexCoordinates, TerrainTile> mapTiles,
            out double slamDamage)
        {
            slamDamage = 0;
            if (target.CurrentHP <= 0) return "";

            var disp = CombatEngine.CalculateDisplacement(baseDistance, caster.Stats.FOR, target.Stats.MAS);
            if (disp.IsImmune || disp.MaxAllowedTiles <= 0)
            {
                return $" | {target.Name} kháng đẩy lùi (MAS cao).";
            }

            int dq = target.Coordinates.Q - caster.Coordinates.Q;
            int dr = target.Coordinates.R - caster.Coordinates.R;
            int stepQ = dq == 0 ? 0 : Math.Sign(dq);
            int stepR = dr == 0 ? 0 : Math.Sign(dr);
            if (stepQ == 0 && stepR == 0) return "";

            // Pick closest hex neighbor direction along push vector
            HexCoordinates bestDir = HexGeometryService.GetNeighbors(new HexCoordinates(0, 0))
                .OrderByDescending(d => d.Q * dq + d.R * dr + d.S * (-dq - dr))
                .First();

            int moved = 0;
            bool slammed = false;
            for (int step = 0; step < disp.MaxAllowedTiles; step++)
            {
                var next = new HexCoordinates(target.Coordinates.Q + bestDir.Q, target.Coordinates.R + bestDir.R);
                bool occupied = allCombatants.Any(c => c.CurrentHP > 0 && c.UnitId != target.UnitId && c.Coordinates == next);
                if (!mapTiles.TryGetValue(next, out var tile) || !tile.IsPassable || occupied)
                {
                    int remaining = disp.MaxAllowedTiles - moved;
                    slamDamage = CombatEngine.CalculateWallSlamDamage(
                        caster.Stats.FOR,
                        target.Stats.MAS,
                        remaining,
                        target.Stats.PDEF,
                        caster.Stats.AMP,
                        target.Stats.ABS);
                    ApplyDamageToTarget(target, slamDamage);
                    target.IsRooted = true;
                    target.RootDurationTurns = Math.Max(target.RootDurationTurns, 1);
                    slammed = true;
                    break;
                }
                target.Coordinates = next;
                moved++;
            }

            if (slammed)
            {
                return $" | Đẩy lùi va vật cản: +{slamDamage:0} ST & Trói chân!";
            }
            if (moved > 0)
            {
                return $" | Bị đẩy lùi {moved} ô!";
            }
            return "";
        }
    }

    public class VergoHandler : DawnseekerBaseHandler
    {
        public override string HeroCode => "hero-vergo";

        public override SkillExecutionResult HandleSkillAction(SkillActionRequest req, CombatantState caster, List<CombatantState> all, Dictionary<HexCoordinates, TerrainTile> map)
        {
            int dist = HexGeometryService.GetDistance(caster.Coordinates, req.TargetCoordinates);
            var target = all.FirstOrDefault(u => u.CurrentHP > 0 && u.Side != caster.Side && u.Coordinates == req.TargetCoordinates);

            if (req.SkillCode == "BASIC")
            {
                if (dist > caster.Stats.RAN) return Fail($"Mục tiêu nằm ngoài tầm đánh ({caster.Stats.RAN} ô)!");
                if (target == null) return Fail("Cần chọn trúng kẻ địch trên ô đích!");
                if (!HexGeometryService.HasLineOfSight(caster.Coordinates, target.Coordinates, map)) return Fail("Bị tường cao chắn tầm nhìn!");
                if (!TrySpendResources(caster, 2, 0, 0, out string err)) return Fail(err);

                string msg = ExecuteSingleStrike(caster, target, caster.Stats.PATK * 1.0, "physical", 0, 0, false, map, out double dealt);
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 14);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 2, TpGain = 14, TotalDamageDealt = dealt, AffectedTiles = { target.Coordinates }, LogMessage = $"🗡️ Vergo [Đâm Chiến Thuật]: {msg}" };
            }

            if (req.SkillCode == "SKILL_1")
            {
                if (dist > 3) return Fail("Kỹ năng có tầm tối đa 3 ô!");
                if (target == null) return Fail("Cần chọn trúng kẻ địch!");
                if (!HexGeometryService.HasLineOfSight(caster.Coordinates, target.Coordinates, map)) return Fail("Bị tường cao chắn tầm nhìn!");
                if (!TrySpendResources(caster, 3, 35, 0, out string err)) return Fail(err);

                string msg = ExecuteSingleStrike(caster, target, caster.Stats.PATK * 1.25, "physical", 25, 10, false, map, out double dealt);
                string kbMsg = TryKnockback(caster, target, 2, all, map, out double slam);
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 18);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 3, MpCost = 35, TpGain = 18, TotalDamageDealt = dealt + slam, AffectedTiles = { target.Coordinates }, LogMessage = $"⚡ Vergo [Lệnh Đẩy Lùi]: {msg}{kbMsg}" };
            }

            if (req.SkillCode == "ULTIMATE")
            {
                if (dist > 3) return Fail("Tuyệt kỹ có tầm tối đa 3 ô!");
                var aoe = HexGeometryService.GetAreaOfEffect(req.TargetCoordinates, 1);
                var hits = all.Where(u => u.CurrentHP > 0 && u.Side != caster.Side && aoe.Contains(u.Coordinates)).ToList();
                if (hits.Count == 0) return Fail("Vùng AoE không trúng kẻ địch nào!");
                if (!TrySpendResources(caster, 4, 0, 100, out string err)) return Fail(err);

                double total = 0;
                var logs = new List<string>();
                foreach (var enemy in hits)
                {
                    string m = ExecuteSingleStrike(caster, enemy, (caster.Stats.PATK * 1.85) + (caster.Stats.MATK * 0.55), "physical", 50, 20, true, map, out double d);
                    total += d;
                    logs.Add(m);
                }
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 4, TpCost = 100, TotalDamageDealt = total, AffectedTiles = aoe, LogMessage = $"🌟 Vergo [Phán Quyết Bình Minh]: {string.Join("; ", logs)}" };
            }

            return Fail("Kỹ năng không hợp lệ.");
        }
    }

    public class IrisHandler : DawnseekerBaseHandler
    {
        public override string HeroCode => "hero-iris";

        public override SkillExecutionResult HandleSkillAction(SkillActionRequest req, CombatantState caster, List<CombatantState> all, Dictionary<HexCoordinates, TerrainTile> map)
        {
            int dist = HexGeometryService.GetDistance(caster.Coordinates, req.TargetCoordinates);
            var target = all.FirstOrDefault(u => u.CurrentHP > 0 && u.Side != caster.Side && u.Coordinates == req.TargetCoordinates);

            if (req.SkillCode == "BASIC")
            {
                if (dist > caster.Stats.RAN) return Fail("Iris cần áp sát (tầm 1 ô)!");
                if (target == null) return Fail("Cần chọn trúng kẻ địch!");
                if (!TrySpendResources(caster, 2, 0, 0, out string err)) return Fail(err);

                string msg = ExecuteSingleStrike(caster, target, caster.Stats.PATK * 1.15, "physical", 0, 0, false, map, out double dealt);
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 16);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 2, TpGain = 16, TotalDamageDealt = dealt, AffectedTiles = { target.Coordinates }, LogMessage = $"⚔️ Iris [Trảm Kích]: {msg}" };
            }

            if (req.SkillCode == "SKILL_1")
            {
                if (dist > 2) return Fail("Tầm kỹ năng tối đa 2 ô!");
                if (target == null) return Fail("Cần chọn trúng kẻ địch!");
                if (!TrySpendResources(caster, 3, 30, 0, out string err)) return Fail(err);

                string msg = ExecuteSingleStrike(caster, target, caster.Stats.PATK * 1.4, "physical", 60, 0, false, map, out double dealt);
                string kbMsg = TryKnockback(caster, target, 1, all, map, out double slam);
                double shieldGain = Math.Round(caster.MaxHP * 0.14);
                caster.Shield += shieldGain;
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 20);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 3, MpCost = 30, TpGain = 20, TotalDamageDealt = dealt + slam, AffectedTiles = { target.Coordinates }, LogMessage = $"🛡️ Iris [Xung Kích Phá Giáp]: +{shieldGain:0} Khiên | {msg}{kbMsg}" };
            }

            if (req.SkillCode == "ULTIMATE")
            {
                if (dist > 1) return Fail("Tuyệt kỹ đánh quanh vị trí sát 1 ô!");
                if (!TrySpendResources(caster, 4, 0, 100, out string err)) return Fail(err);

                var aoe = HexGeometryService.GetAreaOfEffect(req.TargetCoordinates, 1);
                var hits = all.Where(u => u.CurrentHP > 0 && u.Side != caster.Side && aoe.Contains(u.Coordinates)).ToList();
                double total = 0;
                var logs = new List<string>();
                foreach (var enemy in hits)
                {
                    string m = ExecuteSingleStrike(caster, enemy, caster.Stats.PATK * 2.25, "physical", 40, 15, true, map, out double d);
                    if (enemy.CurrentHP > 0 && CombatEngine.CheckBehavioralCC(caster.Stats.IMP, enemy.Stats.TEN))
                    {
                        enemy.IsStunned = true;
                        enemy.StunDurationTicks = 1;
                        m += " [CHOÁNG!]";
                    }
                    total += d;
                    logs.Add(m);
                }
                if (logs.Count == 0) logs.Add("Chấn động mặt đất nhưng không trúng mục tiêu nào.");
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 4, TpCost = 100, TotalDamageDealt = total, AffectedTiles = aoe, LogMessage = $"💥 Iris [Địa Chấn Hủy Diệt]: {string.Join("; ", logs)}" };
            }

            return Fail("Kỹ năng không hợp lệ.");
        }
    }

    public class KaelHandler : DawnseekerBaseHandler
    {
        public override string HeroCode => "hero-kael";

        public override SkillExecutionResult HandleSkillAction(SkillActionRequest req, CombatantState caster, List<CombatantState> all, Dictionary<HexCoordinates, TerrainTile> map)
        {
            int dist = HexGeometryService.GetDistance(caster.Coordinates, req.TargetCoordinates);
            var target = all.FirstOrDefault(u => u.CurrentHP > 0 && u.Side != caster.Side && u.Coordinates == req.TargetCoordinates);

            if (req.SkillCode == "BASIC")
            {
                if (dist > caster.Stats.RAN) return Fail($"Mục tiêu nằm ngoài tầm đánh ({caster.Stats.RAN} ô)!");
                if (target == null) return Fail("Cần chọn trúng kẻ địch!");
                if (!HexGeometryService.HasLineOfSight(caster.Coordinates, target.Coordinates, map)) return Fail("Bị tường cao chắn tầm nhìn!");
                if (!TrySpendResources(caster, 2, 0, 0, out string err)) return Fail(err);

                string msg = ExecuteSingleStrike(caster, target, caster.Stats.MATK * 1.05, "magical", 0, 0, false, map, out double dealt);
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 15);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 2, TpGain = 15, TotalDamageDealt = dealt, AffectedTiles = { target.Coordinates }, LogMessage = $"🧪 Kael [Cầu Quang Năng]: {msg}" };
            }

            if (req.SkillCode == "SKILL_1")
            {
                if (!TrySpendResources(caster, 2, 40, 0, out string err)) return Fail(err);
                double heal = Math.Round((caster.MaxHP * 0.20) + (caster.Stats.MATK * 0.75));
                caster.CurrentHP = Math.Min(caster.MaxHP, caster.CurrentHP + heal);
                caster.Shield += 120;
                caster.CurrentAP = Math.Min(caster.MaxAP, caster.CurrentAP + 2);
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 18);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 2, MpCost = 40, TpGain = 18, AffectedTiles = { caster.Coordinates }, LogMessage = $"💚 Kael [Hồi Phục Bình Minh]: Hồi +{heal:0} HP, +120 Khiên & +2 AP!" };
            }

            if (req.SkillCode == "ULTIMATE")
            {
                if (dist > 4) return Fail("Tuyệt kỹ có tầm tối đa 4 ô!");
                if (!TrySpendResources(caster, 4, 0, 100, out string err)) return Fail(err);

                var aoe = HexGeometryService.GetAreaOfEffect(req.TargetCoordinates, 1);
                var hits = all.Where(u => u.CurrentHP > 0 && u.Side != caster.Side && aoe.Contains(u.Coordinates)).ToList();
                double total = 0;
                var logs = new List<string>();
                foreach (var enemy in hits)
                {
                    string m = ExecuteSingleStrike(caster, enemy, caster.Stats.MATK * 2.1, "magical", 45, 10, true, map, out double d);
                    if (enemy.CurrentHP > 0)
                    {
                        enemy.IsRooted = true;
                        enemy.RootDurationTurns = Math.Max(enemy.RootDurationTurns, 1);
                        m += " [Trói chân!]";
                    }
                    total += d;
                    logs.Add(m);
                }
                if (logs.Count == 0) logs.Add("Bão tinh vân nổ tung nhưng không trúng kẻ địch nào.");
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 4, TpCost = 100, TotalDamageDealt = total, AffectedTiles = aoe, LogMessage = $"🌌 Kael [Bão Tinh Vân]: {string.Join("; ", logs)}" };
            }

            return Fail("Kỹ năng không hợp lệ.");
        }
    }

    public class ReyHandler : DawnseekerBaseHandler
    {
        public override string HeroCode => "hero-rey";

        public override SkillExecutionResult HandleSkillAction(SkillActionRequest req, CombatantState caster, List<CombatantState> all, Dictionary<HexCoordinates, TerrainTile> map)
        {
            int dist = HexGeometryService.GetDistance(caster.Coordinates, req.TargetCoordinates);
            var target = all.FirstOrDefault(u => u.CurrentHP > 0 && u.Side != caster.Side && u.Coordinates == req.TargetCoordinates);

            if (req.SkillCode == "BASIC")
            {
                if (dist > caster.Stats.RAN) return Fail($"Mục tiêu nằm ngoài tầm bắn ({caster.Stats.RAN} ô)!");
                if (target == null) return Fail("Cần chọn trúng kẻ địch!");
                if (!HexGeometryService.HasLineOfSight(caster.Coordinates, target.Coordinates, map)) return Fail("Bị tường cao chắn đường bắn!");
                if (!TrySpendResources(caster, 2, 0, 0, out string err)) return Fail(err);

                string msg = ExecuteSingleStrike(caster, target, caster.Stats.PATK * 1.05, "physical", 15, 20, false, map, out double dealt);
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 15);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 2, TpGain = 15, TotalDamageDealt = dealt, AffectedTiles = { target.Coordinates }, LogMessage = $"🏹 Rey [Tiễn Xuyên Tâm]: {msg}" };
            }

            if (req.SkillCode == "SKILL_1")
            {
                if (dist > 4) return Fail("Tầm bắn tối đa 4 ô!");
                if (!HexGeometryService.HasLineOfSight(caster.Coordinates, req.TargetCoordinates, map)) return Fail("Bị tường cao chắn đường bắn!");
                if (!TrySpendResources(caster, 3, 35, 0, out string err)) return Fail(err);

                var aoe = HexGeometryService.GetAreaOfEffect(req.TargetCoordinates, 1);
                var hits = all.Where(u => u.CurrentHP > 0 && u.Side != caster.Side && aoe.Contains(u.Coordinates)).ToList();
                double total = 0;
                var logs = new List<string>();
                foreach (var enemy in hits)
                {
                    string m = ExecuteSingleStrike(caster, enemy, caster.Stats.PATK * 1.2, "physical", 20, 15, true, map, out double d);
                    total += d;
                    logs.Add(m);
                }
                caster.CurrentTP = Math.Min(caster.MaxTP, caster.CurrentTP + 18);
                if (logs.Count == 0) logs.Add("Mưa tên rơi xuống vùng trống.");
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 3, MpCost = 35, TpGain = 18, TotalDamageDealt = total, AffectedTiles = aoe, LogMessage = $"🌧️ Rey [Mưa Tên Tầm Xa]: {string.Join("; ", logs)}" };
            }

            if (req.SkillCode == "ULTIMATE")
            {
                if (dist > 5) return Fail("Tuyệt kỹ có tầm bắn tối đa 5 ô!");
                if (target == null) return Fail("Cần chọn trúng 1 mục tiêu!");
                if (!HexGeometryService.HasLineOfSight(caster.Coordinates, target.Coordinates, map)) return Fail("Bị tường cao chắn đường bắn!");
                if (!TrySpendResources(caster, 4, 0, 100, out string err)) return Fail(err);

                double raw = (caster.Stats.PATK * 1.85) + (caster.Stats.MATK * 0.55);
                string msg = ExecuteSingleStrike(caster, target, raw, "true", 0, 0, true, map, out double dealt);
                return new SkillExecutionResult { Success = true, Handled = true, ApCost = 4, TpCost = 100, TotalDamageDealt = dealt, AffectedTiles = { target.Coordinates }, LogMessage = $"🎯 Rey [Xạ Kích Chân Lý]: {msg}" };
            }

            return Fail("Kỹ năng không hợp lệ.");
        }
    }
}

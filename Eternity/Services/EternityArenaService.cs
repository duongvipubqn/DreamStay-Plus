using System;
using System.Collections.Generic;
using System.Linq;
using DreamStay.Eternity.Heroes;
using DreamStay.Eternity.Models.Combat;
using DreamStay.Eternity.Models.Grid;
using DreamStay.Eternity.Models.Stats;
using DreamStay.Eternity.Services.Combat;
using DreamStay.Eternity.Services.Grid;
using DreamStay.Eternity.Services.Stats;
using DreamStay.Eternity.Services.Turn;

namespace DreamStay.Eternity.Services
{
    public class HeroPresetDto
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public string Avatar { get; set; }
        public int BaseRange { get; set; }
        public CoreStats CoreStats { get; set; }
        public BattleStats BattleStats { get; set; }
        public List<SkillMetadata> Skills { get; set; }
    }

    public class BootSpec
    {
        public string Category { get; set; } // standard, mobility, specialized
        public string Name { get; set; }
        public string Tier { get; set; }
        public string Icon { get; set; }
        public string Stat1 { get; set; } // PATK, MATK, PDEF, MDEF, SPD, CRT, HP
        public string Stat2 { get; set; }
    }

    public class EternityMatchState
    {
        public string HeroCode { get; set; }
        public string MapId { get; set; }
        public int TurnNumber { get; set; }
        public string Status { get; set; } // Playing, Victory, Defeat
        public BootSpec Boots { get; set; }
        public CoreStats CustomCore { get; set; }
        public List<CombatantState> Combatants { get; set; } = new List<CombatantState>();
        public List<TerrainTile> Tiles { get; set; } = new List<TerrainTile>();
        public List<string> Logs { get; set; } = new List<string>();
    }

    public static class EternityArenaService
    {
        private static readonly Random Rnd = new Random();
        private static bool _handlersRegistered;

        private static void EnsureHandlers()
        {
            if (_handlersRegistered) return;
            HeroRegistry.RegisterHandler(new VergoHandler());
            HeroRegistry.RegisterHandler(new IrisHandler());
            HeroRegistry.RegisterHandler(new KaelHandler());
            HeroRegistry.RegisterHandler(new ReyHandler());
            _handlersRegistered = true;
        }

        public static List<HeroPresetDto> GetHeroPresets()
        {
            var defs = new[]
            {
                new { Code = "hero-vergo", Name = "Vergo – Dawnseekers", Role = "Tactician • Đẩy lùi & Kiểm soát", Avatar = "🗡️", Range = 2, Core = new CoreStats { STR = 8, CON = 10, DEX = 14, INT = 12, WIS = 8, CHA = 8 } },
                new { Code = "hero-iris",  Name = "Iris – Dawnseekers",  Role = "Fighter • Khiên & Choáng", Avatar = "⚔️", Range = 1, Core = new CoreStats { STR = 15, CON = 12, DEX = 14, INT = 4, WIS = 10, CHA = 5 } },
                new { Code = "hero-kael",  Name = "Kael – Dawnseekers",  Role = "Support • Hồi phục & Bão phép", Avatar = "🧪", Range = 3, Core = new CoreStats { STR = 5, CON = 10, DEX = 8, INT = 18, WIS = 11, CHA = 8 } },
                new { Code = "hero-rey",   Name = "Rey – Dawnseekers",   Role = "Marksman • Tầm xa & Sát thương chuẩn", Avatar = "🏹", Range = 4, Core = new CoreStats { STR = 6, CON = 8, DEX = 16, INT = 14, WIS = 10, CHA = 6 } }
            };

            var list = new List<HeroPresetDto>();
            foreach (var d in defs)
            {
                var bs = StatEngine.CalculateBaseStats(d.Core);
                bs.RAN = d.Range;
                list.Add(new HeroPresetDto
                {
                    Code = d.Code,
                    Name = d.Name,
                    Role = d.Role,
                    Avatar = d.Avatar,
                    BaseRange = d.Range,
                    CoreStats = d.Core,
                    BattleStats = bs,
                    Skills = GetSkillsForHero(d.Code, d.Range)
                });
            }
            return list;
        }

        public static List<SkillMetadata> GetSkillsForHero(string heroCode, int baseRange)
        {
            switch (heroCode)
            {
                case "hero-iris":
                    return new List<SkillMetadata>
                    {
                        new SkillMetadata { Code = "BASIC", Name = "Trảm Kích", Icon = "⚔️", ApCost = 2, MpCost = 0, TpCost = 0, Range = baseRange, AoeRadius = 0, DamageType = "physical", Description = "1.15x PATK sát thương vật lý cận chiến (+16 TP)." },
                        new SkillMetadata { Code = "SKILL_1", Name = "Xung Kích Phá Giáp", Icon = "🛡️", ApCost = 3, MpCost = 30, TpCost = 0, Range = 2, AoeRadius = 0, DamageType = "physical", Description = "1.4x PATK (+60 PPEN), đẩy lùi 1 ô & tạo khiên 14% MaxHP." },
                        new SkillMetadata { Code = "ULTIMATE", Name = "Địa Chấn Hủy Diệt", Icon = "💥", ApCost = 4, MpCost = 0, TpCost = 100, Range = 1, AoeRadius = 1, DamageType = "physical", Description = "2.25x PATK AoE (bán kính 1) & có xác suất Choáng (IMP vs TEN)." }
                    };
                case "hero-kael":
                    return new List<SkillMetadata>
                    {
                        new SkillMetadata { Code = "BASIC", Name = "Cầu Quang Năng", Icon = "🧪", ApCost = 2, MpCost = 0, TpCost = 0, Range = baseRange, AoeRadius = 0, DamageType = "magical", Description = "1.05x MATK sát thương phép thuật tầm xa (+15 TP)." },
                        new SkillMetadata { Code = "SKILL_1", Name = "Hồi Phục Bình Minh", Icon = "💚", ApCost = 2, MpCost = 40, TpCost = 0, Range = 0, AoeRadius = 0, DamageType = "heal", SelfTarget = true, Description = "Hồi 20% MaxHP + 0.75x MATK, +120 Khiên & hồi 2 AP." },
                        new SkillMetadata { Code = "ULTIMATE", Name = "Bão Tinh Vân", Icon = "🌌", ApCost = 4, MpCost = 0, TpCost = 100, Range = 4, AoeRadius = 1, DamageType = "magical", Description = "2.1x MATK AoE (bán kính 1) & Trói chân kẻ địch 1 lượt." }
                    };
                case "hero-rey":
                    return new List<SkillMetadata>
                    {
                        new SkillMetadata { Code = "BASIC", Name = "Tiễn Xuyên Tâm", Icon = "🏹", ApCost = 2, MpCost = 0, TpCost = 0, Range = baseRange, AoeRadius = 0, DamageType = "physical", Description = "1.05x PATK (+20% Tỉ lệ chí mạng, +15 PPEN)." },
                        new SkillMetadata { Code = "SKILL_1", Name = "Mưa Tên Tầm Xa", Icon = "🌧️", ApCost = 3, MpCost = 35, TpCost = 0, Range = 4, AoeRadius = 1, DamageType = "physical", Description = "1.2x PATK AoE bán kính 1 (không thể né tránh)." },
                        new SkillMetadata { Code = "ULTIMATE", Name = "Xạ Kích Chân Lý", Icon = "🎯", ApCost = 4, MpCost = 0, TpCost = 100, Range = 5, AoeRadius = 0, DamageType = "true", Description = "1.85x PATK + 0.55x MATK Sát Thương Chuẩn (xuyên 100% giáp)." }
                    };
                default: // hero-vergo
                    return new List<SkillMetadata>
                    {
                        new SkillMetadata { Code = "BASIC", Name = "Đâm Chiến Thuật", Icon = "🗡️", ApCost = 2, MpCost = 0, TpCost = 0, Range = baseRange, AoeRadius = 0, DamageType = "physical", Description = "1.0x PATK sát thương vật lý (+14 TP)." },
                        new SkillMetadata { Code = "SKILL_1", Name = "Lệnh Đẩy Lùi", Icon = "⚡", ApCost = 3, MpCost = 35, TpCost = 0, Range = 3, AoeRadius = 0, DamageType = "physical", Description = "1.25x PATK + Đẩy lùi 2 ô (đập tường gây thêm ST & Trói chân)." },
                        new SkillMetadata { Code = "ULTIMATE", Name = "Phán Quyết Bình Minh", Icon = "🌟", ApCost = 4, MpCost = 0, TpCost = 100, Range = 3, AoeRadius = 1, DamageType = "physical", Description = "1.85x PATK + 0.55x MATK AoE (+50 PPEN, +20% Crit)." }
                    };
            }
        }

        public static BattleStats BuildEffectiveStats(string heroCode, CoreStats customCore, BootSpec boots)
        {
            var preset = GetHeroPresets().FirstOrDefault(h => h.Code == heroCode) ?? GetHeroPresets()[0];
            var core = customCore ?? preset.CoreStats;
            var stats = StatEngine.CalculateBaseStats(core);
            stats.RAN = preset.BaseRange;

            if (boots != null)
            {
                if (boots.Category == "standard")
                {
                    stats.MOV += 1;
                    ApplyBootBonus(stats, boots.Stat1);
                }
                else if (boots.Category == "mobility")
                {
                    stats.MOV += 2;
                }
                else if (boots.Category == "specialized")
                {
                    ApplyBootBonus(stats, boots.Stat1);
                    ApplyBootBonus(stats, boots.Stat2);
                }
            }
            return stats;
        }

        private static void ApplyBootBonus(BattleStats stats, string statKey)
        {
            switch (statKey)
            {
                case "PATK": stats.PATK += 28; break;
                case "MATK": stats.MATK += 28; break;
                case "PDEF": stats.PDEF += 32; break;
                case "MDEF": stats.MDEF += 32; break;
                case "SPD": stats.SPD += 15; break;
                case "CRT": stats.CRT += 12; break;
                case "HP": stats.HP += 180; break;
            }
        }

        public static Dictionary<HexCoordinates, TerrainTile> BuildMapDictionary(string mapId)
        {
            var dict = new Dictionary<HexCoordinates, TerrainTile>();
            int radius = 4;
            for (int q = -radius; q <= radius; q++)
            {
                int r1 = Math.Max(-radius, -q - radius);
                int r2 = Math.Min(radius, -q + radius);
                for (int r = r1; r <= r2; r++)
                {
                    var c = new HexCoordinates(q, r);
                    TerrainType t = ((Math.Abs(q) + Math.Abs(r)) % 2 == 0) ? TerrainType.FloorStone : TerrainType.FloorGrass;
                    dict[c] = TerrainTile.Create(c, t);
                }
            }

            if (mapId == "garden")
            {
                SetTile(dict, 0, -1, TerrainType.Brush);
                SetTile(dict, 0, 1, TerrainType.Brush);
                SetTile(dict, -1, 0, TerrainType.CoverLow);
                SetTile(dict, 1, 0, TerrainType.CoverLow);
                SetTile(dict, 1, -2, TerrainType.SpikeTrap);
                SetTile(dict, -1, 2, TerrainType.SpikeTrap);
                SetTile(dict, -2, 1, TerrainType.WallHigh);
                SetTile(dict, 2, -1, TerrainType.WallHigh);
            }
            else if (mapId == "abyss")
            {
                SetTile(dict, 0, 0, TerrainType.Void);
                SetTile(dict, -1, 1, TerrainType.WallHigh);
                SetTile(dict, 1, -1, TerrainType.WallHigh);
                SetTile(dict, 0, -2, TerrainType.SpikeTrap);
                SetTile(dict, 0, 2, TerrainType.SpikeTrap);
                SetTile(dict, -2, 0, TerrainType.CoverLow);
                SetTile(dict, 2, 0, TerrainType.CoverLow);
                SetTile(dict, 1, 1, TerrainType.Brush);
                SetTile(dict, -1, -1, TerrainType.Brush);
            }
            else // "sanctum" default
            {
                SetTile(dict, 0, 0, TerrainType.CoverLow);
                SetTile(dict, -1, -1, TerrainType.WallHigh);
                SetTile(dict, 1, 1, TerrainType.WallHigh);
                SetTile(dict, 2, -2, TerrainType.Brush);
                SetTile(dict, -2, 2, TerrainType.Brush);
                SetTile(dict, 1, -1, TerrainType.SpikeTrap);
                SetTile(dict, -1, 1, TerrainType.SpikeTrap);
            }

            return dict;
        }

        private static void SetTile(Dictionary<HexCoordinates, TerrainTile> dict, int q, int r, TerrainType type)
        {
            var c = new HexCoordinates(q, r);
            if (dict.ContainsKey(c)) dict[c] = TerrainTile.Create(c, type);
        }

        public static EternityMatchState CreateNewMatch(string heroCode, string mapId, CoreStats customCore = null, BootSpec boots = null)
        {
            EnsureHandlers();
            var preset = GetHeroPresets().FirstOrDefault(h => h.Code == heroCode) ?? GetHeroPresets()[0];
            var effectiveBoots = boots ?? new BootSpec { Category = "standard", Name = "Bốt Hành Quân DreamStay", Tier = "Rare", Icon = "🥾", Stat1 = "PATK" };
            var heroStats = BuildEffectiveStats(preset.Code, customCore, effectiveBoots);

            var mapDict = BuildMapDictionary(mapId);

            var player = new CombatantState
            {
                UnitId = "player-1",
                CharacterCode = preset.Code,
                Name = preset.Name,
                Avatar = preset.Avatar,
                Side = "Ally",
                Coordinates = new HexCoordinates(-3, 1),
                MaxHP = heroStats.HP,
                CurrentHP = heroStats.HP,
                MaxMP = heroStats.MP,
                CurrentMP = heroStats.MP,
                MaxTP = heroStats.TPC,
                CurrentTP = 30,
                MaxAP = heroStats.APC,
                CurrentAP = heroStats.AP,
                Stats = heroStats
            };

            var vanguardCore = new CoreStats { STR = 13, CON = 13, DEX = 10, INT = 6, WIS = 10, CHA = 8 };
            var vanguardStats = StatEngine.CalculateBaseStats(vanguardCore);
            vanguardStats.HP = 1350;
            vanguardStats.RAN = 1;
            var enemy1 = new CombatantState
            {
                UnitId = "enemy-vanguard",
                CharacterCode = "npc-vanguard",
                Name = "Thiết Giáp Hắc Ám",
                Avatar = "🛡️",
                Side = "Enemy",
                Coordinates = new HexCoordinates(2, -1),
                MaxHP = vanguardStats.HP,
                CurrentHP = vanguardStats.HP,
                MaxMP = vanguardStats.MP,
                CurrentMP = vanguardStats.MP,
                MaxTP = 100,
                CurrentTP = 0,
                MaxAP = 20,
                CurrentAP = 10,
                Stats = vanguardStats
            };

            var arcanistCore = new CoreStats { STR = 5, CON = 8, DEX = 12, INT = 16, WIS = 11, CHA = 8 };
            var arcanistStats = StatEngine.CalculateBaseStats(arcanistCore);
            arcanistStats.HP = 950;
            arcanistStats.RAN = 3;
            var enemy2 = new CombatantState
            {
                UnitId = "enemy-arcanist",
                CharacterCode = "npc-arcanist",
                Name = "Pháp Sư Bóng Đêm",
                Avatar = "🔮",
                Side = "Enemy",
                Coordinates = new HexCoordinates(3, -1),
                MaxHP = arcanistStats.HP,
                CurrentHP = arcanistStats.HP,
                MaxMP = arcanistStats.MP,
                CurrentMP = arcanistStats.MP,
                MaxTP = 100,
                CurrentTP = 0,
                MaxAP = 20,
                CurrentAP = 10,
                Stats = arcanistStats
            };

            var state = new EternityMatchState
            {
                HeroCode = preset.Code,
                MapId = string.IsNullOrEmpty(mapId) ? "sanctum" : mapId,
                TurnNumber = 1,
                Status = "Playing",
                Boots = effectiveBoots,
                CustomCore = customCore ?? preset.CoreStats,
                Combatants = new List<CombatantState> { player, enemy1, enemy2 },
                Tiles = mapDict.Values.ToList(),
                Logs = new List<string>
                {
                    $"⚡ Trận đấu bắt đầu! {player.Name} mang [{effectiveBoots.Name}] tiến vào đấu trường."
                }
            };

            return state;
        }

        public static Dictionary<string, int> GetReachableForPlayer(EternityMatchState match)
        {
            var player = match.Combatants.FirstOrDefault(c => c.Side == "Ally" && c.CurrentHP > 0);
            if (player == null || player.IsRooted || player.IsStunned || match.Status != "Playing")
            {
                return new Dictionary<string, int>();
            }

            var mapDict = match.Tiles.ToDictionary(t => t.Coordinates, t => t);
            var occupied = new HashSet<HexCoordinates>(match.Combatants.Where(c => c.CurrentHP > 0 && c.UnitId != player.UnitId).Select(c => c.Coordinates));

            int maxBudget = player.Stats.MOV * 3;
            var cells = HexGeometryService.GetReachableCells(player.Coordinates, maxBudget, mapDict, occupied);

            var result = new Dictionary<string, int>();
            foreach (var kv in cells)
            {
                var moveCost = TurnManager.CalculateMovementCost(kv.Value, player.Stats.MOV);
                if (moveCost.Tier <= 3 && moveCost.ApCost <= player.CurrentAP)
                {
                    result[$"{kv.Key.Q},{kv.Key.R}"] = moveCost.ApCost;
                }
            }
            return result;
        }

        public static object MovePlayer(EternityMatchState match, int targetQ, int targetR)
        {
            if (match.Status != "Playing") return new { success = false, message = "Trận đấu đã kết thúc!" };
            var player = match.Combatants.FirstOrDefault(c => c.Side == "Ally");
            if (player == null || player.CurrentHP <= 0) return new { success = false, message = "Nhân vật đã gục ngã!" };
            if (player.IsRooted || player.IsStunned) return new { success = false, message = "Đang bị trói chân hoặc choáng, không thể di chuyển!" };

            var mapDict = match.Tiles.ToDictionary(t => t.Coordinates, t => t);
            var occupied = new HashSet<HexCoordinates>(match.Combatants.Where(c => c.CurrentHP > 0 && c.UnitId != player.UnitId).Select(c => c.Coordinates));
            var target = new HexCoordinates(targetQ, targetR);

            var cells = HexGeometryService.GetReachableCells(player.Coordinates, player.Stats.MOV * 3, mapDict, occupied);
            if (!cells.TryGetValue(target, out int dist))
            {
                return new { success = false, message = "Ô đích không thể đi tới!" };
            }

            var moveCost = TurnManager.CalculateMovementCost(dist, player.Stats.MOV);
            if (moveCost.ApCost > player.CurrentAP)
            {
                return new { success = false, message = $"Không đủ AP để di chuyển ({moveCost.ApCost} AP)!" };
            }

            player.CurrentAP -= moveCost.ApCost;
            player.Coordinates = target;

            string extra = "";
            if (mapDict.TryGetValue(target, out var tile))
            {
                if (tile.Type == TerrainType.SpikeTrap)
                {
                    player.CurrentHP = Math.Max(1, player.CurrentHP - 70);
                    extra = " | ✴️ Dẫm phải Bẫy Gai (-70 HP)!";
                }
                else if (tile.Type == TerrainType.Brush)
                {
                    extra = " | 🌿 Ẩn mình trong bụi (+25 EVA)!";
                }
            }

            string log = $"🚶 {player.Name} di chuyển tới [{targetQ},{targetR}] (tốn {moveCost.ApCost} AP){extra}";
            match.Logs.Insert(0, log);
            return new { success = true, message = log };
        }

        public static object CastPlayerSkill(EternityMatchState match, string skillCode, int targetQ, int targetR)
        {
            EnsureHandlers();
            if (match.Status != "Playing") return new { success = false, message = "Trận đấu đã kết thúc!" };

            var player = match.Combatants.FirstOrDefault(c => c.Side == "Ally");
            if (player == null || player.CurrentHP <= 0) return new { success = false, message = "Nhân vật đã gục ngã!" };

            var mapDict = match.Tiles.ToDictionary(t => t.Coordinates, t => t);
            var req = new SkillActionRequest
            {
                CasterUnitId = player.UnitId,
                SkillCode = skillCode,
                TargetCoordinates = new HexCoordinates(targetQ, targetR)
            };

            var res = HeroRegistry.ExecuteSkill(req, player, match.Combatants, mapDict);
            if (!res.Success)
            {
                return new { success = false, message = res.LogMessage };
            }

            match.Logs.Insert(0, res.LogMessage);
            CheckMatchStatus(match);
            return new { success = true, message = res.LogMessage, result = res };
        }

        public static object PreviewDamage(EternityMatchState match, string skillCode, int targetQ, int targetR)
        {
            var player = match.Combatants.FirstOrDefault(c => c.Side == "Ally");
            var enemy = match.Combatants.FirstOrDefault(c => c.CurrentHP > 0 && c.Side == "Enemy" && c.Coordinates == new HexCoordinates(targetQ, targetR));
            if (player == null || enemy == null) return null;

            var skill = GetSkillsForHero(player.CharacterCode, player.Stats.RAN).FirstOrDefault(s => s.Code == skillCode);
            if (skill == null || skill.DamageType == "heal") return null;

            double scale = skillCode == "ULTIMATE" ? 2.0 : (skillCode == "SKILL_1" ? 1.3 : 1.05);
            double raw = (skill.DamageType == "magical" ? player.Stats.MATK : player.Stats.PATK) * scale;
            double pen = skill.DamageType == "magical" ? player.Stats.MPEN : player.Stats.PPEN;
            double def = skill.DamageType == "magical" ? enemy.Stats.MDEF : enemy.Stats.PDEF;

            var dmg = CombatEngine.CalculateDamage(raw, skill.DamageType, pen, player.Stats.AMP, def, enemy.Stats.ABS, false, player.Stats.CDMG);
            var hit = CombatEngine.CheckHit(player.Stats.ACC, enemy.Stats.EVA, skill.AoeRadius > 0, 0);

            return new
            {
                skillName = skill.Name,
                targetName = enemy.Name,
                damageType = skill.DamageType,
                estimatedDamage = dmg.FinalDamage,
                penetrationRate = Math.Round(dmg.PenetrationRate, 1),
                effectiveDefense = Math.Round(dmg.EffectiveDefense, 1),
                hitRate = Math.Round(hit.HitRate, 1),
                critChance = Math.Round(player.Stats.CRT, 1)
            };
        }

        public static void EndPlayerTurn(EternityMatchState match)
        {
            if (match.Status != "Playing") return;
            var mapDict = match.Tiles.ToDictionary(t => t.Coordinates, t => t);
            var player = match.Combatants.FirstOrDefault(c => c.Side == "Ally");
            if (player == null || player.CurrentHP <= 0) return;

            // Enemy turns
            foreach (var enemy in match.Combatants.Where(c => c.Side == "Enemy" && c.CurrentHP > 0))
            {
                if (enemy.IsStunned)
                {
                    enemy.IsStunned = false;
                    enemy.StunDurationTicks = 0;
                    match.Logs.Insert(0, $"💫 {enemy.Name} bị Choáng nên mất lượt!");
                    continue;
                }

                int dist = HexGeometryService.GetDistance(enemy.Coordinates, player.Coordinates);
                int desiredRange = enemy.Stats.RAN;

                if (!enemy.IsRooted && (dist > desiredRange || !HexGeometryService.HasLineOfSight(enemy.Coordinates, player.Coordinates, mapDict)))
                {
                    var occupied = new HashSet<HexCoordinates>(match.Combatants.Where(c => c.CurrentHP > 0 && c.UnitId != enemy.UnitId).Select(c => c.Coordinates));
                    var reachable = HexGeometryService.GetReachableCells(enemy.Coordinates, enemy.Stats.MOV, mapDict, occupied);
                    if (reachable.Count > 0)
                    {
                        var bestStep = reachable.Keys
                            .OrderBy(c => Math.Abs(HexGeometryService.GetDistance(c, player.Coordinates) - desiredRange))
                            .ThenBy(c => HexGeometryService.GetDistance(c, player.Coordinates))
                            .First();
                        enemy.Coordinates = bestStep;
                        if (mapDict.TryGetValue(bestStep, out var t) && t.Type == TerrainType.SpikeTrap)
                        {
                            enemy.CurrentHP = Math.Max(0, enemy.CurrentHP - 70);
                            match.Logs.Insert(0, $"✴️ {enemy.Name} dẫm Bẫy Gai (-70 HP)!");
                        }
                    }
                }
                if (enemy.IsRooted)
                {
                    enemy.IsRooted = false;
                    enemy.RootDurationTurns = 0;
                }

                if (enemy.CurrentHP <= 0) continue;

                dist = HexGeometryService.GetDistance(enemy.Coordinates, player.Coordinates);
                if (dist <= desiredRange && HexGeometryService.HasLineOfSight(enemy.Coordinates, player.Coordinates, mapDict))
                {
                    bool isMage = enemy.CharacterCode == "npc-arcanist";
                    string dType = isMage ? "magical" : "physical";
                    double raw = isMage ? enemy.Stats.MATK * 1.15 : enemy.Stats.PATK * 1.1;

                    double pEva = player.Stats.EVA;
                    if (mapDict.TryGetValue(player.Coordinates, out var pt) && pt.Type == TerrainType.Brush) pEva += 25;

                    var hit = CombatEngine.CheckHit(enemy.Stats.ACC, pEva, false);
                    if (!hit.IsHit)
                    {
                        match.Logs.Insert(0, $"💨 {enemy.Name} tấn công nhưng {player.Name} đã NÉ ĐÒN!");
                    }
                    else
                    {
                        var dmg = CombatEngine.CalculateDamage(
                            raw,
                            dType,
                            isMage ? enemy.Stats.MPEN : enemy.Stats.PPEN,
                            enemy.Stats.AMP,
                            isMage ? player.Stats.MDEF : player.Stats.PDEF,
                            player.Stats.ABS,
                            false,
                            enemy.Stats.CDMG);

                        double rem = dmg.FinalDamage;
                        if (player.Shield > 0)
                        {
                            double ab = Math.Min(player.Shield, rem);
                            player.Shield -= ab;
                            rem -= ab;
                        }
                        player.CurrentHP = Math.Max(0, player.CurrentHP - rem);
                        player.CurrentTP = Math.Min(player.MaxTP, player.CurrentTP + dmg.TargetTPGain);
                        match.Logs.Insert(0, $"💢 {enemy.Name} gây {dmg.FinalDamage:0} ST {(isMage ? "Phép" : "Vật lý")} lên {player.Name}!");
                    }
                }
                else
                {
                    match.Logs.Insert(0, $"👣 {enemy.Name} tiến lên vị trí [{enemy.Coordinates.Q},{enemy.Coordinates.R}].");
                }
            }

            // Next turn regen for player
            match.TurnNumber++;
            if (player.CurrentHP > 0)
            {
                player.CurrentAP = TurnManager.RegenTurnAP(player.CurrentAP, player.MaxAP, 10);
                player.CurrentTP = TurnManager.RegenTurnTP(player.CurrentTP, player.Stats.TPG, player.MaxTP);
                player.CurrentHP = Math.Min(player.MaxHP, player.CurrentHP + player.Stats.HPG);
                player.CurrentMP = Math.Min(player.MaxMP, player.CurrentMP + player.Stats.MPG);
                player.IsRooted = false;
                player.IsStunned = false;
            }

            CheckMatchStatus(match);
            if (match.Logs.Count > 45) match.Logs = match.Logs.Take(45).ToList();
        }

        private static void CheckMatchStatus(EternityMatchState match)
        {
            var player = match.Combatants.FirstOrDefault(c => c.Side == "Ally");
            bool anyEnemyAlive = match.Combatants.Any(c => c.Side == "Enemy" && c.CurrentHP > 0);

            if (player == null || player.CurrentHP <= 0)
            {
                match.Status = "Defeat";
                match.Logs.Insert(0, "💀 THẤT BẠI — Đội hình Bình Minh đã gục ngã. Nhấn Reset Ván Đấu để thử lại!");
            }
            else if (!anyEnemyAlive)
            {
                match.Status = "Victory";
                match.Logs.Insert(0, "🏆 CHIẾN THẮNG! Bạn đã quét sạch toàn bộ kẻ địch trên đấu trường ETERNITY!");
            }
        }
    }
}

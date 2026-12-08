using System.Collections.Generic;
using DreamStay.Eternity.Models.Grid;
using DreamStay.Eternity.Models.Stats;

namespace DreamStay.Eternity.Models.Combat
{
    public class CombatantState
    {
        public string UnitId { get; set; }
        public string CharacterCode { get; set; }
        public string Name { get; set; }
        public string Avatar { get; set; }
        public string Side { get; set; }

        public HexCoordinates Coordinates { get; set; }
        public int Facing { get; set; }

        public double CurrentHP { get; set; }
        public double MaxHP { get; set; }

        public double CurrentMP { get; set; }
        public double MaxMP { get; set; }

        public double CurrentTP { get; set; }
        public double MaxTP { get; set; }

        public int CurrentAP { get; set; }
        public int MaxAP { get; set; }

        public double Shield { get; set; }

        public BattleStats Stats { get; set; }

        public bool IsStunned { get; set; }
        public int StunDurationTicks { get; set; }

        public bool IsFrozen { get; set; }
        public int FreezeDurationTicks { get; set; }

        public bool IsRooted { get; set; }
        public int RootDurationTurns { get; set; }

        public bool IsSilenced { get; set; }
        public int SilenceDurationTurns { get; set; }

        public bool IsBlind { get; set; }
        public int BlindDurationTurns { get; set; }

        public Dictionary<string, object> CustomHeroState { get; set; } = new Dictionary<string, object>();
    }
}

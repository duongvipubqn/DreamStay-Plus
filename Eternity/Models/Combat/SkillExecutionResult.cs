using System.Collections.Generic;
using DreamStay.Eternity.Models.Grid;

namespace DreamStay.Eternity.Models.Combat
{
    public class SkillExecutionResult
    {
        public bool Success { get; set; }
        public bool Handled { get; set; }
        public int ApCost { get; set; }
        public double MpCost { get; set; }
        public double TpCost { get; set; }
        public double TpGain { get; set; }
        public double TotalDamageDealt { get; set; }
        public List<HexCoordinates> AffectedTiles { get; set; } = new List<HexCoordinates>();
        public string LogMessage { get; set; }
    }
}

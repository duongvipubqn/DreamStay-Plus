using DreamStay.Eternity.Models.Grid;

namespace DreamStay.Eternity.Models.Combat
{
    public class SkillActionRequest
    {
        public string CasterUnitId { get; set; }
        public string SkillCode { get; set; }
        public HexCoordinates TargetCoordinates { get; set; }
        public string TargetUnitId { get; set; }
    }
}

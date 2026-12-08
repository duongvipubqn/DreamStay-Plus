namespace DreamStay.Eternity.Models.Combat
{
    public class DisplacementResult
    {
        public int RequestedDistance { get; set; }
        public int MaxAllowedTiles { get; set; }
        public int NegatedTiles { get; set; }
        public bool IsImmune { get; set; }
        public bool TriggeredWallSlam { get; set; }
        public double CollisionDamage { get; set; }
        public bool ApplyRootUntilNextTurn { get; set; }
    }
}

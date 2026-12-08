namespace DreamStay.Eternity.Models.Combat
{
    public class DamageResult
    {
        public double RawDamage { get; set; }
        public double FinalDamage { get; set; }
        public bool IsHit { get; set; }
        public bool IsDodged { get; set; }
        public bool IsCrit { get; set; }
        public double HitRate { get; set; }
        public double DamageMultiplier { get; set; }
        public double EffectiveDefense { get; set; }
        public double PenetrationRate { get; set; }
        public int TargetTPGain { get; set; }
    }
}

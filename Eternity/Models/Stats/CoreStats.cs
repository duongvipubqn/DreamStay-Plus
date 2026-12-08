namespace DreamStay.Eternity.Models.Stats
{
    public class CoreStats
    {
        public int STR { get; set; }
        public int CON { get; set; }
        public int DEX { get; set; }
        public int INT { get; set; }
        public int WIS { get; set; }
        public int CHA { get; set; }

        public int TotalPoints => STR + CON + DEX + INT + WIS + CHA;

        public bool IsValidStartingBudget()
        {
            return TotalPoints == 60;
        }
    }
}

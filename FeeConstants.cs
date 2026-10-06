namespace KickBlastJudo
{
    public static class FeeConstants
    {
        // NOTE: Please update these values to exactly match your assignment specifications
        // since the assignment document was not found in the project directory.

        public const decimal BeginnerFee = 250.00m;
        public const decimal IntermediateFee = 300.00m;
        public const decimal EliteFee = 350.00m;
        
        public const decimal CompetitionFee = 220.00m;
        public const decimal PrivateCoachingRate = 90.50m;
        public const decimal MaxPrivateCoachingHoursPerWeek = 5m;
        public const int WeeksInMonth = 4;
        
        public static decimal GetTrainingFee(string plan)
        {
            switch(plan)
            {
                case "Beginner": return BeginnerFee;
                case "Intermediate": return IntermediateFee;
                case "Elite": return EliteFee;
                default: return 0m;
            }
        }
    }
}

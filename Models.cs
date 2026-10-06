using System;

namespace KickBlastJudo
{
    public class Athlete
    {
        public int AthleteID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string TrainingPlan { get; set; } = string.Empty;
        public decimal CurrentWeight { get; set; }
        public decimal CompetitionWeightCategory { get; set; }
    }

    public class FeeRecord
    {
        public int FeeID { get; set; }
        public int AthleteID { get; set; }
        public int CompetitionsEntered { get; set; }
        public decimal PrivateCoachingHours { get; set; }
        public decimal MonthlyTrainingFee { get; set; }
        public decimal CompetitionFee { get; set; }
        public decimal PrivateCoachingFee { get; set; }
        public decimal TotalFee { get; set; }
        public DateTime Month { get; set; }

        // Extra details for display
        public string AthleteName { get; set; } = string.Empty;
        public string TrainingPlan { get; set; } = string.Empty;
        public string WeightStatus { get; set; } = string.Empty;
    }
}

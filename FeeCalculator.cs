using System;

namespace KickBlastJudo
{
    public class FeeCalculator
    {
        public static decimal CalculateTrainingFee(string plan)
        {
            return FeeConstants.GetTrainingFee(plan) * FeeConstants.WeeksInMonth;
        }

        public static decimal CalculateCompetitionFee(int competitions)
        {
            return competitions * FeeConstants.CompetitionFee;
        }

        public static decimal CalculatePrivateCoachingFee(decimal hoursPerWeek)
        {
            return hoursPerWeek * FeeConstants.PrivateCoachingRate * FeeConstants.WeeksInMonth;
        }

        public static decimal CalculateTotalFee(decimal trainingFee, decimal competitionFee, decimal coachingFee)
        {
            return trainingFee + competitionFee + coachingFee;
        }

        public static string CompareWeight(decimal currentWeight, decimal competitionWeight)
        {
            if (currentWeight > competitionWeight)
                return "Above competition weight category";
            if (currentWeight < competitionWeight)
                return "Below competition weight category";
            
            return "At competition weight category";
        }
    }
}

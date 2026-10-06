using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;
using System.IO;

namespace KickBlastJudo
{
    public static class DatabaseHelper
    {
        private static readonly string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "KickBlast.db");
        private static readonly string connectionString = $"Data Source={dbPath}";

        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string createAthletesTable = @"
                    CREATE TABLE IF NOT EXISTS Athletes (
                        AthleteID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        TrainingPlan TEXT NOT NULL,
                        CurrentWeight REAL NOT NULL,
                        CompetitionWeightCategory REAL NOT NULL
                    );";

                string createFeeRecordsTable = @"
                    CREATE TABLE IF NOT EXISTS MonthlyFees (
                        FeeID INTEGER PRIMARY KEY AUTOINCREMENT,
                        AthleteID INTEGER NOT NULL,
                        CompetitionsEntered INTEGER NOT NULL,
                        PrivateCoachingHours REAL NOT NULL,
                        MonthlyTrainingFee REAL NOT NULL,
                        CompetitionFee REAL NOT NULL,
                        PrivateCoachingFee REAL NOT NULL,
                        TotalFee REAL NOT NULL,
                        Month TEXT NOT NULL,
                        FOREIGN KEY(AthleteID) REFERENCES Athletes(AthleteID)
                    );";

                using (var command = new SqliteCommand(createAthletesTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                using (var command = new SqliteCommand(createFeeRecordsTable, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static int GetTotalAthletesCount()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Athletes", conn))
                {
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public static int GetEligibleAthletesCount()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Athletes WHERE TrainingPlan IN ('Intermediate', 'Elite')", conn))
                {
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public static int GetFeeRecordsCount()
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM MonthlyFees", conn))
                {
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        public static List<Athlete> GetAllAthletes()
        {
            var athletes = new List<Athlete>();
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("SELECT * FROM Athletes ORDER BY Name ASC", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        athletes.Add(new Athlete
                        {
                            AthleteID = Convert.ToInt32(reader["AthleteID"]),
                            Name = reader["Name"].ToString() ?? "",
                            TrainingPlan = reader["TrainingPlan"].ToString() ?? "",
                            CurrentWeight = Convert.ToDecimal(reader["CurrentWeight"]),
                            CompetitionWeightCategory = Convert.ToDecimal(reader["CompetitionWeightCategory"])
                        });
                    }
                }
            }
            return athletes;
        }

        public static void SaveAthlete(Athlete athlete)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO Athletes (Name, TrainingPlan, CurrentWeight, CompetitionWeightCategory) VALUES (@Name, @Plan, @CW, @CC)";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", athlete.Name);
                    cmd.Parameters.AddWithValue("@Plan", athlete.TrainingPlan);
                    cmd.Parameters.AddWithValue("@CW", athlete.CurrentWeight);
                    cmd.Parameters.AddWithValue("@CC", athlete.CompetitionWeightCategory);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void SaveFeeRecord(FeeRecord record)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO MonthlyFees 
                                 (AthleteID, CompetitionsEntered, PrivateCoachingHours, MonthlyTrainingFee, CompetitionFee, PrivateCoachingFee, TotalFee, Month) 
                                 VALUES (@AID, @Comp, @Hours, @MTF, @CF, @PCF, @Total, @Month)";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AID", record.AthleteID);
                    cmd.Parameters.AddWithValue("@Comp", record.CompetitionsEntered);
                    cmd.Parameters.AddWithValue("@Hours", record.PrivateCoachingHours);
                    cmd.Parameters.AddWithValue("@MTF", record.MonthlyTrainingFee);
                    cmd.Parameters.AddWithValue("@CF", record.CompetitionFee);
                    cmd.Parameters.AddWithValue("@PCF", record.PrivateCoachingFee);
                    cmd.Parameters.AddWithValue("@Total", record.TotalFee);
                    cmd.Parameters.AddWithValue("@Month", record.Month.ToString("yyyy-MM"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<FeeRecord> GetAllFeeRecords()
        {
            var records = new List<FeeRecord>();
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT m.*, a.Name, a.TrainingPlan, a.CurrentWeight, a.CompetitionWeightCategory
                    FROM MonthlyFees m
                    JOIN Athletes a ON m.AthleteID = a.AthleteID
                    ORDER BY m.Month DESC, m.FeeID DESC";
                
                using (var cmd = new SqliteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var rec = new FeeRecord
                        {
                            FeeID = Convert.ToInt32(reader["FeeID"]),
                            AthleteID = Convert.ToInt32(reader["AthleteID"]),
                            CompetitionsEntered = Convert.ToInt32(reader["CompetitionsEntered"]),
                            PrivateCoachingHours = Convert.ToDecimal(reader["PrivateCoachingHours"]),
                            MonthlyTrainingFee = Convert.ToDecimal(reader["MonthlyTrainingFee"]),
                            CompetitionFee = Convert.ToDecimal(reader["CompetitionFee"]),
                            PrivateCoachingFee = Convert.ToDecimal(reader["PrivateCoachingFee"]),
                            TotalFee = Convert.ToDecimal(reader["TotalFee"]),
                            Month = DateTime.Parse(reader["Month"].ToString() + "-01"),
                            AthleteName = reader["Name"].ToString() ?? "",
                            TrainingPlan = reader["TrainingPlan"].ToString() ?? ""
                        };
                        
                        decimal cw = Convert.ToDecimal(reader["CurrentWeight"]);
                        decimal cc = Convert.ToDecimal(reader["CompetitionWeightCategory"]);
                        
                        if (cw > cc)
                            rec.WeightStatus = "Above competition weight category";
                        else if (cw < cc)
                            rec.WeightStatus = "Below competition weight category";
                        else
                            rec.WeightStatus = "At competition weight category";
                            
                        records.Add(rec);
                    }
                }
            }
            return records;
        }

        public static void DeleteFeeRecord(int feeId)
        {
            using (var conn = new SqliteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqliteCommand("DELETE FROM MonthlyFees WHERE FeeID = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", feeId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}

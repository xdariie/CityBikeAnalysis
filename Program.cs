//for January 2019

using System;
using System.Collections.Generic;


namespace CityBikeAnalysis
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("CityBike analysis");
            Console.WriteLine("=================");

            string path = "data/201901-citibike-tripdata_1.csv";

            List<Ride> rides;

            try
            {
                rides = CsvLoader.LoadRides(path);
            }
            catch (Exception ex)
            {
                Console.WriteLine("error while loading CVS file:");
                Console.WriteLine(ex.Message);
                return;
            }

            Console.WriteLine($"Loaded {rides.Count} rides.\n");

            //Queries:
            //1: Which stations have the most unpredictable usage throughout the day?
            AnalysisQueries.PrintStationUsageEntropy(rides);

            //2: Which start–end station pairs form the strongest travel corridors?
            AnalysisQueries.PrintStrongestTravelCorridors(rides);

            //3:Which days had abnormally high or low ride counts compared to the weekday average?
            AnalysisQueries.PrintAbnormalDays(rides);

            //4: Are long trips geographically concentrated around specific stations?
            AnalysisQueries.PrintLongTripGeographicBias(rides);

            //5: Which user group shows more consistent trip durations?
            AnalysisQueries.PrintUserGroupConsistency(rides);


            Console.WriteLine("\nProgram finished successfully.");
        }
    }
}


//Which stations experience the largest imbalance between departures and arrivals?
//How does trip behavior differ between weekdays and weekends?
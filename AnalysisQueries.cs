using System;
using System.Collections.Generic;
using System.Linq;

namespace CityBikeAnalysis
{
    internal class AnalysisQueries
    {

        //Query 1: Station usage entropy (how unpredictable usage is)

        public static void PrintStationUsageEntropy(List<Ride> rides)
        {
            Console.WriteLine("\nMost unpredictable stations (usage entropy):\n");
            var results = rides.GroupBy(r => r.StartStationId).Select(stationGroup =>
            {
                int totalRides = stationGroup.Count();
                var hourlyCounts = stationGroup.GroupBy(r => r.StartTime.Hour)
                                               .Select(h => h.Count());
                double entropy = 0.0;
                foreach (var count in hourlyCounts)
                {
                    double p = (double)count / totalRides;
                    entropy -= p * Math.Log(p);
                }

                return new
                {
                    StationId = stationGroup.Key,
                    Entropy = entropy,
                    TotalRides = totalRides
                };
            }).Where(x => x.TotalRides > 100).OrderByDescending(x => x.Entropy).Take(10).ToList();

            foreach (var s in results)
            {
                Console.WriteLine($"Station {s.StationId} | Entropy: {s.Entropy:F3} | Rides: {s.TotalRides}");
            }
        }


        //Query 2: Which start–end station pairs form the strongest travel corridors?
        public static void PrintStrongestTravelCorridors(List<Ride> rides)
        {
            Console.WriteLine("\nStrongest travel corridors (start-end station pairs):\n");
            var corridors = rides.Where(r => r.StartStationId != null && r.EndStationId != null)
                .GroupBy(r => new { r.StartStationId, r.EndStationId }).Select(g => new
                {
                    StartStationId = g.Key.StartStationId,
                    EndStationId = g.Key.EndStationId,
                    TripCount = g.Count()
                }).Where(x => x.TripCount > 50).OrderByDescending(x => x.TripCount).Take(10).ToList();

            foreach (var c in corridors)
            {
                Console.WriteLine($"From Station {c.StartStationId} to Station {c.EndStationId} | Trips: {c.TripCount}");
            }
        }


        //Query 3: Which days had abnormally high or low ride counts compared to the weekday average?
        public static void PrintAbnormalDays(List<Ride> rides)
        {
            Console.WriteLine("\nAbnormal days compare to weekdays averages:\n");
            //here we are counting all rides per day
            var dailyCounts = rides.GroupBy(r => r.StartTime.Date).Select(g => new
            {
                Date = g.Key,
                DayOfWeek = g.Key.DayOfWeek,
                RideCount = g.Count()
            }).ToList();
            //average per day
            var weekdayAverages = dailyCounts.GroupBy(d => d.DayOfWeek).Select(g => new
            {
                DayOfWeek = g.Key,
                AverageCount = g.Average(x => x.RideCount)
            }).ToList();

            var abnormalDays = dailyCounts.Join(weekdayAverages, d => d.DayOfWeek, w => w.DayOfWeek, (d, w) => new
            {
                d.Date,
                d.DayOfWeek,
                d.RideCount,
                WeekdayAverage = w.AverageCount,
                Deviation = d.RideCount - w.AverageCount
            }).Where(x => Math.Abs(x.Deviation) > 0.3 * x.WeekdayAverage)
            .OrderByDescending(x => Math.Abs(x.Deviation)).ToList();

            foreach (var d in abnormalDays)
            {
                Console.WriteLine($"{d.Date:yyyy-MM-dd} ({d.DayOfWeek}) | Rides: {d.RideCount}, Avg: {d.WeekdayAverage:F0}, Deviation: {d.Deviation:F0}");
            }
        }

        //Query 4: Are long trips geographically concentrated around specific stations?

        public static void PrintLongTripGeographicBias(List<Ride> rides)
        {
            Console.WriteLine("\nGeographic concentration of long trips:\n");
            //determine threshold for long trips (top 10%)
            var orderedDurations = rides.Select(r=> r.TripDuration).OrderBy(d => d).ToList();
            int index = (int)(0.9 * orderedDurations.Count);
            int longTripThreshold = orderedDurations[index];

            var longTrips = rides.Where(r => r.TripDuration >= longTripThreshold && r.StartStationId != null && r.StartStationName != null);

            var stationConcentration = longTrips.GroupBy(r => new
            {
                r.StartStationId,
                r.StartStationName
            }).Select(g => new
            {
                StationId = g.Key.StartStationId,
                StationName = g.Key.StartStationName,
                LongTripCount = g.Count()
            }).OrderByDescending(x => x.LongTripCount).Take(10).ToList();

            foreach (var s in stationConcentration) {
                Console.WriteLine($"{s.StationName} ({s.StationId}) | Long trips: {s.LongTripCount}");
                    }
        }

        //Query 5: Which user group shows more consistent trip durations?
        public static void PrintUserGroupConsistency(List<Ride> rides)
        {
            Console.WriteLine("\nTrip duration consistency by user graoup:\n");

            var consistency = rides.Where(r => r.UserType != null).GroupBy(r => r.UserType).Select(g =>
            {
                double average = g.Average(r => r.TripDuration);

                double variance = g.Average(r => Math.Pow(r.TripDuration - average, 2));

                double standardDeviation = Math.Sqrt(variance);

                return new
                {
                    UserType = g.Key,
                    AverageDuration = average,
                    standardDeviation = standardDeviation,
                    RideCount = g.Count()
                };
            }).OrderBy(x => x.standardDeviation).ToList();

            foreach (var u in consistency)
            {
                Console.WriteLine($"{u.UserType} | Avg: {u.AverageDuration:F0} | StdDev: {u.standardDeviation:F0}s | Rides: {u.RideCount}");
            }
        }
    }
}

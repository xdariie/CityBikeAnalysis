using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CityBikeAnalysis
{
    internal class CsvLoader
    {
        public static List<Ride> LoadRides(string path)
        {
            var rides = new List<Ride>();

            using (var reader = new StreamReader(path))
            {
                string? line;
                bool isHeader = true;

                while ((line = reader.ReadLine()) != null)
                {
                    if (isHeader)
                    {
                        isHeader = false;
                        continue;
                    }
                    var parts = line.Split(',');
                    if (parts.Length < 15)
                        continue;

                    var ride = new Ride
                    {
                        TripDuration = int.Parse(parts[0]),
                        StartTime = DateTime.Parse(parts[1], CultureInfo.InvariantCulture),
                        StopTime = DateTime.Parse(parts[2], CultureInfo.InvariantCulture),

                        StartStationId = parts[3],
                        StartStationName = parts[4],
                        StartStationLatitude = double.Parse(parts[5], CultureInfo.InvariantCulture),
                        StartStationLongitude = double.Parse(parts[6], CultureInfo.InvariantCulture),

                        EndStationId = parts[7],
                        EndStationName = parts[8],
                        EndStationLatitude = double.Parse(parts[9], CultureInfo.InvariantCulture),
                        EndStationLongitude = double.Parse(parts[10], CultureInfo.InvariantCulture),

                        BikeId = parts[11],
                        UserType = parts[12],

                        BirthYear = string.IsNullOrWhiteSpace(parts[13]) ? null : int.Parse(parts[13]),

                        Gender = int.Parse(parts[14])
                    };

                    rides.Add(ride);
                }
            }
            return rides;
        }
    }
}

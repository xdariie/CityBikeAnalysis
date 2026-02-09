using System;
using System.Collections.Generic;

namespace CityBikeAnalysis
{
    public class Ride
    {
        public int TripDuration { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime StopTime { get; set; }

        public string? StartStationId { get; set; }
        public string? StartStationName { get; set; }
        public double StartStationLatitude { get; set; }
        public double StartStationLongitude { get; set; }

        public string? EndStationId { get; set; }
        public string? EndStationName { get; set; }
        public double EndStationLatitude { get; set; }
        public double EndStationLongitude { get; set; }

        public string? BikeId { get; set; }
        public string? UserType { get; set; }
        public int? BirthYear { get; set; }
        public int Gender { get; set; }
    }
}

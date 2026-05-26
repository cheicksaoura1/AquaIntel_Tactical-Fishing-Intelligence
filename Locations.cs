using System;
using System.Collections.Generic;
using System.Text;

namespace AquaIntel_Tactical_Fishing_Intelligence
{

    public class Location
    {
        public string State { get; set; }
        public string WaterName { get; set; }
        public string WaterType { get; set; }
        public string PollutionLevel { get; set; }
        public string SafetyStatus { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public Location(string state, string waterName, string waterType,
                        string pollutionLevel, string safetyStatus,
                        double latitude, double longitude)
        {
            State = state;
            WaterName = waterName;
            WaterType = waterType;
            PollutionLevel = pollutionLevel;
            SafetyStatus = safetyStatus;
            Latitude = latitude;
            Longitude = longitude;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AquaIntel_Tactical_Fishing_Intelligence
{
    public class Fish
    {
        public string Name { get; set; }
        public string Family { get; set; }
        public double Weight { get; set; }
        public string Rarity { get; set; }
        public int Points { get; set; }

        public Fish(string name, string family, double weight, string rarity, int points)
        {
            Name = name;
            Family = family;
            Weight = weight;
            Rarity = rarity;
            Points = points;
        }
    }
}

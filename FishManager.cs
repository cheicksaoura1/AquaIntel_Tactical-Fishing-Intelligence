using System;
using System.Collections.Generic;
using System.Text;

namespace AquaIntel_Tactical_Fishing_Intelligence
{
    public class FishManager
    {
        public List<Fish> FishList = new List<Fish>();
        public List<Location> LocationList = new List<Location>();

        public Stack<Fish> UndoStack = new Stack<Fish>();
        public Dictionary<string, int> FamilyCounter = new Dictionary<string, int>();
        public LinkedList<Fish> CatchHistory = new LinkedList<Fish>();

        public int TotalPoints = 0;

        public FishManager()
        {
            AddDefaultFish();
            AddDefaultLocations();
        }

        private void AddDefaultFish()
        {
            FishList.Add(new Fish("Largemouth Bass", "Bass", 5.2, "Common", 10));
            FishList.Add(new Fish("Rainbow Trout", "Trout", 3.1, "Common", 10));
            FishList.Add(new Fish("Chinook Salmon", "Salmon", 22.5, "Rare", 25));
            FishList.Add(new Fish("Bluefin Tuna", "Tuna", 450, "Legendary", 100));
            FishList.Add(new Fish("Channel Catfish", "Catfish", 12.4, "Common", 10));
            FishList.Add(new Fish("Red Snapper", "Snapper", 15.8, "Rare", 25));
            FishList.Add(new Fish("Goliath Grouper", "Grouper", 300, "Legendary", 100));
            FishList.Add(new Fish("King Mackerel", "Mackerel", 35.5, "Rare", 25));
            FishList.Add(new Fish("Hammerhead Shark", "Shark", 500, "Legendary", 100));
            FishList.Add(new Fish("Atlantic Swordfish", "Swordfish", 250, "Epic", 50));
            FishList.Add(new Fish("Blue Marlin", "Marlin", 700, "Legendary", 100));
            FishList.Add(new Fish("Atlantic Tarpon", "Tarpon", 120, "Epic", 50));
            FishList.Add(new Fish("Walleye", "Walleye", 8.5, "Common", 10));
            FishList.Add(new Fish("Northern Pike", "Pike", 18.3, "Rare", 25));
            FishList.Add(new Fish("Yellow Perch", "Perch", 1.5, "Common", 10));
            FishList.Add(new Fish("Black Crappie", "Crappie", 2.2, "Common", 10));
            FishList.Add(new Fish("White Sturgeon", "Sturgeon", 600, "Legendary", 100));
            FishList.Add(new Fish("Southern Flounder", "Flounder", 6.4, "Common", 10));
            FishList.Add(new Fish("Pacific Halibut", "Halibut", 180, "Epic", 50));
            FishList.Add(new Fish("Great Barracuda", "Barracuda", 60, "Epic", 50));
        }

        private void AddDefaultLocations()
        {
            LocationList.Add(new Location("Texas", "Gulf of Mexico", "Sea", "Medium", "Caution", 29.3013, -94.7977));

            LocationList.Add(new Location("Florida", "Atlantic Ocean", "Ocean", "Low", "Safe", 27.6648, -81.5158));

            LocationList.Add(new Location("California", "Pacific Ocean", "Ocean", "Medium", "Caution", 36.7783, -119.4179));

            LocationList.Add(new Location("Alaska", "Bering Sea", "Sea", "Low", "Safe", 58.3019, -134.4197));

            LocationList.Add(new Location("Louisiana", "Gulf Coast", "Coastal", "High", "Avoid", 30.9843, -91.9623));

            LocationList.Add(new Location("Hawaii", "Pacific Deep Sea", "Ocean", "Low", "Safe", 19.8968, -155.5828));

            LocationList.Add(new Location("Maine", "North Atlantic", "Ocean", "Low", "Safe", 45.2538, -69.4455));

            LocationList.Add(new Location("Washington", "Puget Sound", "Sound", "Medium", "Caution", 47.7511, -120.7401));

            LocationList.Add(new Location("Michigan", "Lake Michigan", "Great Lake", "Medium", "Caution", 44.3148, -85.6024));

            LocationList.Add(new Location("Virginia", "Chesapeake Bay", "Bay", "High", "Avoid", 37.4316, -78.6569));
        }

        public List<Fish> SearchFish(string search)
        {
            List<Fish> results = new List<Fish>();

            foreach (Fish fish in FishList)
            {
                if (fish.Name.ToLower().Contains(search.ToLower()) ||
                    fish.Family.ToLower().Contains(search.ToLower()))
                {
                    results.Add(fish);
                }
            }

            return results;
        }

        public string AddCatch(string fishName)
        {
            Fish selectedFish = null;

            foreach (Fish fish in FishList)
            {
                if (fish.Name.ToLower().Contains(fishName.ToLower()))
                {
                    selectedFish = fish;
                    break;
                }
            }

            if (selectedFish == null)
            {
                return "Fish was not found.";
            }

            UndoStack.Push(selectedFish);
            CatchHistory.AddLast(selectedFish);
            TotalPoints = TotalPoints + selectedFish.Points;

            if (FamilyCounter.ContainsKey(selectedFish.Family))
            {
                FamilyCounter[selectedFish.Family] =
                    FamilyCounter[selectedFish.Family] + 1;
            }
            else
            {
                FamilyCounter[selectedFish.Family] = 1;
            }

            return selectedFish.Name + " was added to catch history.";
        }

        public string GetStats()
        {
            if (FamilyCounter.Count == 0)
            {
                return "No catches have been added yet.";
            }

            string message = "Fish Family Stats:\n\n";

            foreach (var item in FamilyCounter)
            {
                message = message + item.Key + ": " + item.Value + "\n";
            }

            message = message + "\nTotal Points: " + TotalPoints;
            message = message + "\nCaptain Rank: " + GetCaptainRank();

            return message;
        }

        public string GetCaptainRank()
        {
            if (TotalPoints >= 500)
            {
                return "Legendary Captain";
            }
            else if (TotalPoints >= 250)
            {
                return "Ocean Predator";
            }
            else if (TotalPoints >= 100)
            {
                return "Deep Sea Hunter";
            }
            else if (TotalPoints >= 50)
            {
                return "Skilled Fisher";
            }
            else
            {
                return "Rookie Fisher";
            }
        }

        public List<Location> GetHotZones()
        {
            List<Location> hotZones = new List<Location>();

            foreach (Location location in LocationList)
            {
                if (location.PollutionLevel == "Low" &&
                    location.SafetyStatus == "Safe")
                {
                    hotZones.Add(location);
                }
            }

            return hotZones;
        }

        public string GetPollutionThreats()
        {
            string message = "Pollution Threat Levels:\n\n";

            foreach (Location location in LocationList)
            {
                message = message + location.WaterName + ", " + location.State + "\n";
                message = message + "Pollution Level: " + location.PollutionLevel + "\n";
                message = message + "Safety Status: " + location.SafetyStatus + "\n";

                if (location.PollutionLevel == "High")
                {
                    message = message + "WARNING: High pollution detected.\n";
                    message = message + "Fishing risk level: HIGH\n";
                }
                else if (location.PollutionLevel == "Medium")
                {
                    message = message + "CAUTION: Medium pollution detected.\n";
                    message = message + "Fishing risk level: MODERATE\n";
                }
                else
                {
                    message = message + "Status: Low pollution.\n";
                    message = message + "Fishing risk level: LOW\n";
                }

                message = message + "\n";
            }

            return message;
        }
    }
}

// Evan Bay
// 011894105
// <copyright file="DataCatalog.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Contains catalog of data for bookable children objects and methods for randomization.
    /// </summary>
    internal static class DataCatalog
    {
        private static Random random = new Random();

        /// <summary>
        /// Gets the possible locations for a bookable.
        /// </summary>
        public static List<string> Locations { get; } = new List<string>()
        {
            "Birmingham, Alabama",
            "Anchorage, Alaska",
            "Phoenix, Arizona",
            "Little Rock, Arkansas",
            "Los Angeles, California",
            "Denver, Colorado",
            "Hartford, Connecticut",
            "Wilmington, Delaware",
            "Miami, Florida",
            "Atlanta, Georgia",
            "Honolulu, Hawaii",
            "Boise, Idaho",
            "Chicago, Illinois",
            "Indianapolis, Indiana",
            "Des Moines, Iowa",
            "Wichita, Kansas",
            "Louisville, Kentucky",
            "New Orleans, Louisiana",
            "Portland, Maine",
            "Baltimore, Maryland",
            "Boston, Massachusetts",
            "Detroit, Michigan",
            "Minneapolis, Minnesota",
            "Jackson, Mississippi",
            "St. Louis, Missouri",
            "Billings, Montana",
            "Omaha, Nebraska",
            "Las Vegas, Nevada",
            "Manchester, New Hampshire",
            "Newark, New Jersey",
            "Albuquerque, New Mexico",
            "New York City, New York",
            "Charlotte, North Carolina",
            "Fargo, North Dakota",
            "Cleveland, Ohio",
            "Oklahoma City, Oklahoma",
            "Portland, Oregon",
            "Philadelphia, Pennsylvania",
            "Providence, Rhode Island",
            "Charleston, South Carolina",
            "Sioux Falls, South Dakota",
            "Nashville, Tennessee",
            "Dallas, Texas",
            "Salt Lake City, Utah",
            "Burlington, Vermont",
            "Richmond, Virginia",
            "Seattle, Washington",
            "Charleston, West Virginia",
            "Milwaukee, Wisconsin",
            "Jackson, Wyoming",
        };

        /// <summary>
        /// Gets the catalog of hotels.
        /// </summary>
        public static List<string> Hotels { get; } = new List<string>()
        {
            "Marriott",
            "Hilton",
            "Hyatt",
            "Holiday Inn",
            "Best Western",
            "Four Seasons",
            "Fairmont",
            "Radisson",
            "InterContinental",
            "Westin",
        };

        /// <summary>
        /// Gets the catalog of airlines.
        /// </summary>
        public static List<string> Airlines { get; } = new List<string>()
        {
            "American Airlines",
            "Delta Air Lines",
            "United Airlines",
            "Southwest Airlines",
            "Alaska Airlines",
            "JetBlue Airways",
            "Spirit Airlines",
            "Frontier Airlines",
            "Allegiant Air",
            "Hawaiian Airlines",
        };

        /// <summary>
        /// Gets the catalog of restarants and cuisines.
        /// </summary>
        public static Dictionary<string, string> Restaurants { get; } = new Dictionary<string, string>()
        {
            { "Olive Garden", "Italian" },
            { "Applebee's", "American" },
            { "Chili's", "Tex-Mex" },
            { "Outback Steakhouse", "Australian-American" },
            { "Texas Roadhouse", "Steakhouse" },
            { "Red Lobster", "Seafood" },
            { "Cheesecake Factory", "American" },
            { "LongHorn Steakhouse", "Steakhouse" },
            { "Cracker Barrel", "Southern" },
            { "Buffalo Wild Wings", "American/Sports Bar" },
        };

        /// <summary>
        /// Gets a random location.
        /// </summary>
        /// <returns>String containing a location.</returns>
        public static string GetRandomLocation()
        {
            return Locations[random.Next(0, Locations.Count)];
        }

        /// <summary>
        /// Gets a random hotel.
        /// </summary>
        /// <returns>String containing a hotel.</returns>
        public static string GetRandomHotel()
        {
            return Hotels[random.Next(0, Hotels.Count)];
        }

        /// <summary>
        /// Gets a random airline.
        /// </summary>
        /// <returns>String containing an airline.</returns>
        public static string GetRandomAirline()
        {
            return Airlines[random.Next(0, Airlines.Count)];
        }

        /// <summary>
        /// Gets a random restaurant and cuisine.
        /// </summary>
        /// <returns>Returns a string tuple containing a restaurant and cuisine.</returns>
        public static (string, string) GetRandomRestaurantAndCuisine()
        {
            var randomIndex = random.Next(0, Restaurants.Count);
            var pair = Restaurants.ElementAt(randomIndex);
            return (pair.Key, pair.Value);
        }

        /// <summary>
        /// Gets a random day after the provided date, limited by minimum and maximum days after.
        /// </summary>
        /// <param name="date">Date to get date after of.</param>
        /// <param name="minDaysAfter">Minimum number of days after date.</param>
        /// <param name="maxDaysAfter">Maximum number of days after date.</param>
        /// <returns>Random date after date provided.</returns>
        public static DateOnly GetRandomDayAfter(DateOnly date, int minDaysAfter = 0, int maxDaysAfter = 366)
        {
            return date.AddDays(random.Next(0, maxDaysAfter));
        }

        /// <summary>
        /// Gets a random price in the range of min, max.
        /// </summary>
        /// <param name="min">Minimum price that can be returned.</param>
        /// <param name="max">Maximum price that can be returned.</param>
        /// <returns>Double containing generated price.</returns>
        public static double GetRandomPriceInRange(double min, double max)
        {
            return min + (random.NextDouble() * (max - min));
        }
    }
}

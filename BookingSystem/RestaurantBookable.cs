// Evan Bay
// 011894105
// <copyright file="RestaurantBookable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Contains bookable information for a restaurant reservation.
    /// </summary>
    public class RestaurantBookable : Bookable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RestaurantBookable"/> class.
        /// </summary>
        public RestaurantBookable()
        {
            this.PopulateRandomData();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RestaurantBookable"/> class.
        /// </summary>
        /// <param name="restaurantName">Name of restaurant providing reservation.</param>
        /// <param name="location">Location of restaurant.</param>
        /// <param name="starRating">Star rating of restaurant.</param>
        /// <param name="publicRating">Public rating of restaurant.</param>
        /// <param name="cuisineType">Cuising type of restaurant.</param>
        /// <param name="reservationDate">Date of reservation at restaurant.</param>
        /// <param name="price">Price of booking reservation at restaurant.</param>
        /// <param name="isCancellable">Whether reservation is cancellable.</param>
        /// <param name="maxCapacity">Max capacity of restaurant.</param>
        /// <param name="currentCapacity">Current capacity of reservations.</param>
        public RestaurantBookable(string restaurantName, string location, int starRating, double publicRating, string cuisineType, DateOnly reservationDate, double price, bool isCancellable, int maxCapacity, int currentCapacity)
        {
            this.RestaurantName = restaurantName;
            this.Location = location;
            this.StarRating = starRating;
            this.PublicRating = publicRating;
            this.CuisineType = cuisineType;
            this.Date = reservationDate;
            this.Price = price;
            this.IsCancellable = isCancellable;
            this.MaxCapacity = maxCapacity;
            this.CurrentCapacity = currentCapacity;
        }

        /// <summary>
        /// Gets name of restaurant.
        /// </summary>
        public string RestaurantName { get; private set; } = string.Empty;

        /// <summary>
        /// Gets location of restaurant.
        /// </summary>
        public string Location { get; private set; } = string.Empty;

        /// <summary>
        /// Gets star rating of restaurant.
        /// </summary>
        public int StarRating { get; private set; }

        /// <summary>
        /// Gets public rating of restaurant.
        /// </summary>
        public double PublicRating { get; private set; }

        /// <summary>
        /// Gets cuisine type of restaurant.
        /// </summary>
        public string CuisineType { get; private set; } = string.Empty;

        /// <summary>
        /// Populates reservation with random data.
        /// </summary>
        public override void PopulateRandomData()
        {
            Random random = new Random();

            // randomly generate restaurant data
            (this.RestaurantName, this.CuisineType) = DataCatalog.GetRandomRestaurantAndCuisine();
            this.Location = DataCatalog.GetRandomLocation();
            this.StarRating = random.Next(1, 6);
            this.PublicRating = (random.NextDouble() * 5.0) - 0.1;

            // randomly generate bookable data
            this.Date = DataCatalog.GetRandomDayAfter(DateOnly.FromDateTime(DateTime.Today));
            this.Price = DataCatalog.GetRandomPriceInRange(0.0, 200.0);
            this.DiscountPrice = DataCatalog.GetRandomPriceInRange(0.0, this.Price);
            this.IsDiscounted = random.Next(0, 2) == 0;
            this.IsCancellable = random.Next(0,2) == 0;
            this.MaxCapacity = random.Next(10, 31);
            this.CurrentCapacity = random.Next(0, this.MaxCapacity + 1);
        }

        /// <summary>
        /// Gets name of restaurant.
        /// </summary>
        /// <returns>Name of restaurant string.</returns>
        public override string GetTitle()
        {
            return this.RestaurantName + " " + CuisineType;
        }

        /// <summary>
        /// Gets location of restaurant.
        /// </summary>
        /// <returns>Location of restaurant string.</returns>
        public override string GetLocation()
        {
            return this.Location;
        }
    }
}

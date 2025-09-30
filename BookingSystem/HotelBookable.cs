// Evan Bay
// 011894105
// <copyright file="HotelBookable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Contains bookable information for a hotel.
    /// </summary>
    public class HotelBookable : Bookable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HotelBookable"/> class.
        /// </summary>
        public HotelBookable()
        {
            this.PopulateRandomData();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HotelBookable"/> class.
        /// </summary>
        /// <param name="hotel">Name of hotel providing stay.</param>
        /// <param name="location">Location of hotel.</param>
        /// <param name="starRating">Star rating of hotel.</param>
        /// <param name="publicRating">Public rating of hotel.</param>
        /// <param name="start">Check-in date for hotel stay.</param>
        /// <param name="end">Check-out date for hotel stay.</param>
        /// <param name="price">Price of hotel stay.</param>
        /// <param name="isCancellable">Whether hotel booking is cancellable.</param>
        /// <param name="maxCapacity">Max capacity of hotel.</param>
        /// <param name="currentCapacity">Current capacity of hotel.</param>
        public HotelBookable(string hotel, string location, int starRating, double publicRating, DateOnly start, DateOnly end, double price, bool isCancellable, int maxCapacity, int currentCapacity)
        {
            this.Hotel = hotel;
            this.Location = location;
            this.StarRating = starRating;
            this.PublicRating = publicRating;
            this.Date = start;
            this.EndDate = end;
            this.Price = price;
            this.IsCancellable = isCancellable;
            this.MaxCapacity = maxCapacity;
            this.CurrentCapacity = currentCapacity;
        }

        /// <summary>
        /// Gets hotel providing reservation.
        /// </summary>
        public string Hotel { get; private set; } = string.Empty;

        /// <summary>
        /// Gets location of hotel.
        /// </summary>
        public string Location { get; private set; } = string.Empty;

        /// <summary>
        /// Gets star rating of hotel.
        /// </summary>
        public int StarRating { get; private set; }

        /// <summary>
        /// Gets public rating of hotel.
        /// </summary>
        public double PublicRating { get; private set; }

        /// <summary>
        /// Gets check-out date of hotel stay.
        /// </summary>
        public DateOnly EndDate { get; private set; }

        /// <summary>
        /// Populates hotel bookable with random data.
        /// </summary>
        public override void PopulateRandomData()
        {
            Random random = new Random();

            // randomly generate hotel data
            this.Hotel = DataCatalog.GetRandomHotel();
            this.Location = DataCatalog.GetRandomLocation();
            this.StarRating = random.Next(1, 6);
            this.PublicRating = (random.NextDouble() * 5.0) - 0.1;

            // randomly generate bookable data
            this.Date = DataCatalog.GetRandomDayAfter(DateOnly.FromDateTime(DateTime.Today));
            this.Price = DataCatalog.GetRandomPriceInRange(100.0, 400.0);
            this.DiscountPrice = DataCatalog.GetRandomPriceInRange(100.0, this.Price);
            this.IsDiscounted = random.Next(0, 2) == 0;
            this.IsCancellable = random.Next(0, 2) == 0;
            this.MaxCapacity = random.Next(50, 401);
            this.CurrentCapacity = random.Next(0, this.MaxCapacity + 1);

            this.EndDate = DataCatalog.GetRandomDayAfter(this.Date, 1, 6);
        }

        /// <summary>
        /// Gets name of hotel providing stay.
        /// </summary>
        /// <returns>Name of hotel string.</returns>
        public override string GetTitle()
        {
            return this.Hotel;
        }

        /// <summary>
        /// Gets location of hotel.
        /// </summary>
        /// <returns>Location of hotel string.</returns>
        public override string GetLocation()
        {
            return this.Location;
        }
    }
}

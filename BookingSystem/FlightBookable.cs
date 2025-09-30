// Evan Bay
// 011894105
// <copyright file="FlightBookable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Contains bookable information for a flight.
    /// </summary>
    public class FlightBookable : Bookable
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FlightBookable"/> class.
        /// </summary>
        public FlightBookable()
        {
            this.PopulateRandomData();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FlightBookable"/> class.
        /// </summary>
        /// <param name="airline">Airline providing flight.</param>
        /// <param name="destination">Destination for flight.</param>
        /// <param name="departureLocation">Departure location of flight.</param>
        /// <param name="departureDate">Departure date of flight.</param>
        /// <param name="price">Price of flight.</param>
        /// <param name="isCancellable">Whether flight is cancellable.</param>
        /// <param name="maxCapacity">Max capacity of flight.</param>
        /// <param name="currentCapacity">Current capacity of flight.</param>
        public FlightBookable(string airline, string destination, string departureLocation, DateOnly departureDate, double price, bool isCancellable, int maxCapacity, int currentCapacity)
        {
            this.Airline = airline;
            this.Destination = destination;
            this.DepartureLocation = departureLocation;
            this.Date = departureDate;
            this.Price = price;
            this.IsCancellable = isCancellable;
            this.MaxCapacity = maxCapacity;
            this.CurrentCapacity = currentCapacity;
        }

        /// <summary>
        /// Gets airline providing flight.
        /// </summary>
        public string Airline { get; private set; } = string.Empty;

        /// <summary>
        /// Gets destination of flight.
        /// </summary>
        public string Destination { get; private set; } = string.Empty;

        /// <summary>
        /// Gets departure location of flight.
        /// </summary>
        public string DepartureLocation { get; private set; } = string.Empty;

        /// <summary>
        /// Populates flight with random data.
        /// </summary>
        public override void PopulateRandomData()
        {
            Random random = new Random();

            // randomly generate flight data
            this.Airline = DataCatalog.GetRandomAirline();
            this.Destination = DataCatalog.GetRandomLocation();
            this.DepartureLocation = DataCatalog.GetRandomLocation();
            while (this.Destination == this.DepartureLocation)
            {
                this.Destination = DataCatalog.GetRandomLocation();
            }

            // randomly generate bookable data
            this.Date = DataCatalog.GetRandomDayAfter(DateOnly.FromDateTime(DateTime.Today));
            this.Price = DataCatalog.GetRandomPriceInRange(200.0, 600.0);
            this.DiscountPrice = DataCatalog.GetRandomPriceInRange(200.0, this.Price);
            this.IsDiscounted = random.Next(0, 2) == 0;
            this.IsCancellable = random.Next(0, 2) == 0;
            this.MaxCapacity = random.Next(50, 301);
            this.CurrentCapacity = random.Next(0, this.MaxCapacity + 1);
        }

        /// <summary>
        /// Gets name of airline providing flight.
        /// </summary>
        /// <returns>Name of airline string.</returns>
        public override string GetTitle()
        {
            return this.Airline;
        }

        /// <summary>
        /// Gets departure location and destination for flight.
        /// </summary>
        /// <returns>Departure location and destination string.</returns>
        public override string GetLocation()
        {
            return this.DepartureLocation + " " + this.Destination;
        }
    }
}

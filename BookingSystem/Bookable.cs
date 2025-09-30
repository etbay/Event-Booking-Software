// Evan Bay
// 011894105
// <copyright file="Bookable.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Defines a base bookable class that defines base behavior and attributes.
    /// </summary>
    public abstract class Bookable
    {
        /// <summary>
        /// Gets or sets price of bookable.
        /// </summary>
        public double Price { get; protected set; }

        /// <summary>
        /// Gets or sets discounted price of bookable.
        /// </summary>
        public double DiscountPrice { get; protected set; } = 0.0;

        /// <summary>
        /// Gets or sets a value indicating whether bookable is discounted.
        /// </summary>
        public bool IsDiscounted { get; protected set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether bookable is cancellable.
        /// </summary>
        public bool IsCancellable { get; protected set; } = true;

        /// <summary>
        /// Gets or sets max capacity of bookable.
        /// </summary>
        public int MaxCapacity { get; protected set; }

        /// <summary>
        /// Gets or sets current capacity of bookable.
        /// </summary>
        public int CurrentCapacity { get; protected set; }

        /// <summary>
        /// Gets or sets date of bookable.
        /// </summary>
        public DateOnly Date { get; protected set; }

        /// <summary>
        /// Attempts to add numGuests to bookable.
        /// </summary>
        /// <param name="numGuests">Number of guests to be added to bookable.</param>
        /// <returns>Whether guest addition was successful.</returns>
        public bool AddGuests(int numGuests)
        {
            if (this.CurrentCapacity + numGuests <= this.MaxCapacity)
            {
                this.CurrentCapacity += numGuests;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Populates bookable with random data.
        /// </summary>
        public abstract void PopulateRandomData();

        /// <summary>
        /// Returns title of child class for display and verification.
        /// </summary>
        /// <returns>Title of bookable (airline, hotel, etc.)</returns>
        public abstract string GetTitle();

        /// <summary>
        /// Returns location of child class for display and verification.
        /// </summary>
        /// <returns>Location(s) associated as a string.</returns>
        public abstract string GetLocation();
    }
}

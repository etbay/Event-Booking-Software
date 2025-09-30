// Evan Bay
// 011894105
// <copyright file="Booking.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Determines status of booking.
    /// </summary>
    public enum BookingStatus
    {
        /// <summary>
        /// Booking is pending confirmation.
        /// </summary>
        PENDING,

        /// <summary>
        /// Booking is confirmed.
        /// </summary>
        CONFIRMED,

        /// <summary>
        /// Booking has been cancelled.
        /// </summary>
        CANCELLED,
    }

    /// <summary>
    /// Defines behavior for bookings attached to customer accounts.
    /// </summary>
    internal class Booking : IBookingCommand
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Booking"/> class.
        /// </summary>
        /// <param name="bookable">Bookable to populate booking with.</param>
        /// <param name="numGuests">Number of guests in booking.</param>
        public Booking(Bookable bookable, int numGuests)
        {
            this.Bookable = bookable;
            this.Status = BookingStatus.PENDING;
            this.NumGuests = numGuests;
        }

        /// <summary>
        /// Gets or sets the status of the booking.
        /// </summary>
        public BookingStatus Status { get; set; }

        /// <summary>
        /// Gets the booking's bookable.
        /// </summary>
        public Bookable? Bookable { get; private set; } = null;

        /// <summary>
        /// Gets or sets the number of guests in booking.
        /// </summary>
        public int NumGuests { get; set; }

        /// <summary>
        /// Attempts to change booking status to confirmed.
        /// </summary>
        /// <returns>If numGuests can be added to bookable.</returns>
        public bool Book()
        {
            if (this.Bookable != null && this.Bookable.AddGuests(this.NumGuests))
            {
                this.Status = BookingStatus.CONFIRMED;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Attempts to change booking status to cancelled.
        /// </summary>
        /// <returns>If booking can be cancelled.</returns>
        public bool Cancel()
        {
            if (this.Bookable != null && this.Bookable.IsCancellable)
            {
                this.Status = BookingStatus.CANCELLED;
                return true;
            }

            return false;
        }
    }
}

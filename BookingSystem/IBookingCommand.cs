// Evan Bay
// 011894105
// <copyright file="IBookingCommand.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Determines behavior for bookings.
    /// </summary>
    internal interface IBookingCommand
    {
        /// <summary>
        /// Attempts to change booking status to confirmed.
        /// </summary>
        /// <returns>Whether booking was successful.</returns>
        public bool Book();

        /// <summary>
        /// Attempts to cancel booking.
        /// </summary>
        /// <returns>Whether cancellation was successful.</returns>
        public bool Cancel();
    }
}

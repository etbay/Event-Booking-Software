// Evan Bay
// 011894105
// <copyright file="CustomerAccount.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Contains bookings created by customer account.
    /// </summary>
    internal class CustomerAccount : Account
    {
        private List<Booking> bookings = new List<Booking>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerAccount"/> class.
        /// </summary>
        /// <param name="username">Username of account.</param>
        /// <param name="password">Password of account.</param>
        public CustomerAccount(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        /// <summary>
        /// Creates booking of bookable.
        /// </summary>
        /// <param name="bookable">Bookable to create booking for.</param>
        /// <returns>Whether booking succeeded.</returns>
        public bool Book(Bookable bookable)
        {
            Booking booking = new (bookable, 0);
            this.bookings.Add(booking);
            return booking.Book();
        }

        /// <summary>
        /// Cancels selected booking.
        /// </summary>
        /// <param name="booking">Booking to be cancelled.</param>
        /// <returns>Whether booking cancel is successful.</returns>
        public bool CancelBooking(Booking booking)
        {
            return booking.Cancel();
        }
    }
}

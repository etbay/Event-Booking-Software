// Evan Bay
// 011894105
// <copyright file="BookableViewFactory.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSoftware
{
    using BookingSystem;

    /// <summary>
    /// Creates IBookableViews based on input bookables.
    /// </summary>
    internal static class BookableViewFactory
    {
        /// <summary>
        /// Returns created IBookableView based on bookable type.
        /// </summary>
        /// <param name="bookable">Bookable to create view from.</param>
        /// <returns>IBookableView matching bookable type.</returns>
        /// <exception cref="ArgumentException">Bookable is an unsupported type.</exception>
        public static IBookableView CreateView(Bookable bookable)
        {
            switch (bookable)
            {
                case HotelBookable hb:
                    return new HotelBookableView(hb);
                case FlightBookable fb:
                    return new FlightBookableView(fb);
                case RestaurantBookable rb:
                    return new RestaurantBookableView(rb);
                default:
                    throw new ArgumentException("Type not supported");
            }
        }
    }
}

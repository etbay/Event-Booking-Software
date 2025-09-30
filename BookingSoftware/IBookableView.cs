// Evan Bay
// 011894105
// <copyright file="IBookableView.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSoftware
{
    using BookingSystem;

    /// <summary>
    /// Defines implementation for bookable views that display bookable information.
    /// </summary>
    internal interface IBookableView
    {
        /// <summary>
        /// Emits signal when book button is clicked in UserControl.
        /// </summary>
        public event EventHandler<Bookable>? BookButtonClicked;

        /// <summary>
        /// Gets bookable displayed in UI.
        /// </summary>
        public Bookable Bookable { get; }

        /// <summary>
        /// Gets UserControl displaying bookable information.
        /// </summary>
        public UserControl UserControl { get; }
    }
}

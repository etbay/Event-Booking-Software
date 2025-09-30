// Evan Bay
// 011894105
// <copyright file="HotelBookableView.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSoftware
{
    using BookingSystem;

    /// <summary>
    /// Displays data for a hotel reservation bookable object.
    /// </summary>
    internal partial class HotelBookableView : UserControl, IBookableView
    {
        private HotelBookable hotelBookable;

        /// <summary>
        /// Initializes a new instance of the <see cref="HotelBookableView"/> class.
        /// </summary>
        /// <param name="bookable">Bookable to be displayed in view.</param>
        public HotelBookableView(HotelBookable bookable)
        {
            this.InitializeComponent();
            this.UserControl = this;
            this.hotelBookable = bookable;
            this.UpdateView();
        }

        /// <summary>
        /// Emits a signal when the book button is clicked, sending the bookable displayed.
        /// </summary>
        public event EventHandler<Bookable>? BookButtonClicked;

        /// <summary>
        /// Gets UserControl displaying bookable info.
        /// </summary>
        public UserControl UserControl { get; }

        /// <summary>
        /// Gets bookable attached to BookableView.
        /// </summary>
        public Bookable Bookable => this.hotelBookable;

        /// <summary>
        /// Displays bookable information in UserControl labels.
        /// </summary>
        private void UpdateView()
        {
            // display hotel info
            this.HotalLabel.Text = this.hotelBookable.Hotel;
            this.StarRatingLabel.Text = "Star Rating: " + this.hotelBookable.StarRating;
            this.PublicRatingLabel.Text = "Public Rating: " + this.hotelBookable.PublicRating.ToString("F1");
            this.LocationLabel.Text = this.hotelBookable.Location;

            // display bookable info
            this.DateRangeLabel.Text = this.hotelBookable.Date.ToString() + " - " + this.hotelBookable.EndDate.ToString();
            this.PriceLabel.Text = "$" + this.hotelBookable.Price.ToString("F2");
            this.DiscountPriceLabel.Text = "$" + this.hotelBookable.DiscountPrice.ToString("F2");
            this.CancellableLabel.Text = this.hotelBookable.IsCancellable ? "Cancellable" : "Not Cancellable";
            this.BookedNumLabel.Text = "Booked: " + this.Bookable.CurrentCapacity.ToString() + "/" + this.Bookable.MaxCapacity.ToString();
            if (this.hotelBookable.IsDiscounted)
            {
                this.PriceLabel.Font = new Font(this.PriceLabel.Font, this.PriceLabel.Font.Style | FontStyle.Strikeout);
                this.DiscountPriceLabel.Visible = true;
            }

            ControlUtil.CenterElementHorizontally(this.LocationLabel);
            ControlUtil.CenterElementHorizontally(this.DateRangeLabel);
            ControlUtil.CenterElementHorizontally(this.CancellableLabel);
        }

        /// <summary>
        /// Emits signal when book button is clicked.
        /// </summary>
        /// <param name="sender">Book button.</param>
        /// <param name="e">Event arguments.</param>
        private void BookButton_Click(object sender, EventArgs e)
        {
            this.BookButtonClicked?.Invoke(this, this.hotelBookable);
        }
    }
}

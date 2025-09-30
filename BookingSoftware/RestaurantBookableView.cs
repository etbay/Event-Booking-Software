// Evan Bay
// 011894105
// <copyright file="RestaurantBookableView.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSoftware
{
    using BookingSystem;

    /// <summary>
    /// Displays data for a restaurant reservation bookable object.
    /// </summary>
    internal partial class RestaurantBookableView : UserControl, IBookableView
    {
        private RestaurantBookable restaurantBookable;

        /// <summary>
        /// Initializes a new instance of the <see cref="RestaurantBookableView"/> class.
        /// </summary>
        /// <param name="bookable">Bookable to be displayed in view.</param>
        public RestaurantBookableView(RestaurantBookable bookable)
        {
            this.InitializeComponent();
            this.UserControl = this;
            this.restaurantBookable = bookable;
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
        public Bookable Bookable => this.restaurantBookable;

        /// <summary>
        /// Displays bookable information in UserControl labels.
        /// </summary>
        private void UpdateView()
        {
            // display restaurant info
            this.RestaurantLabel.Text = this.restaurantBookable.RestaurantName;
            this.CuisineLabel.Text = this.restaurantBookable.CuisineType;
            this.LocationLabel.Text = this.restaurantBookable.Location;
            this.StarRatingLabel.Text = "Star Rating: " + this.restaurantBookable.StarRating.ToString();
            this.PublicRatingLabel.Text = "Public Rating: " + this.restaurantBookable.PublicRating.ToString("F1");

            // display bookable info
            this.DateLabel.Text = this.restaurantBookable.Date.ToString();
            this.PriceLabel.Text = "$" + this.restaurantBookable.Price.ToString("F2");
            this.DiscountPriceLabel.Text = "$" + this.restaurantBookable.DiscountPrice.ToString("F2");
            this.CancellableLabel.Text = this.restaurantBookable.IsCancellable ? "Cancellable" : "Not Cancellable";
            this.BookedNumLabel.Text = "Booked: " + this.restaurantBookable.CurrentCapacity.ToString() + "/" + this.Bookable.MaxCapacity.ToString();
            if (this.restaurantBookable.IsDiscounted)
            {
                this.PriceLabel.Font = new Font(this.PriceLabel.Font, this.PriceLabel.Font.Style | FontStyle.Strikeout);
                this.DiscountPriceLabel.Visible = true;
            }

            ControlUtil.CenterElementHorizontally(this.LocationLabel);
            ControlUtil.CenterElementHorizontally(this.DateLabel);
            ControlUtil.CenterElementHorizontally(this.CancellableLabel);
        }

        /// <summary>
        /// Emits signal when book button is clicked.
        /// </summary>
        /// <param name="sender">Book button.</param>
        /// <param name="e">Event arguments.</param>
        private void BookButton_Click(object sender, EventArgs e)
        {
            this.BookButtonClicked?.Invoke(this, this.restaurantBookable);
        }
    }
}

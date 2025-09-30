// Evan Bay
// 011894105
// <copyright file="FlightBookableView.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSoftware
{
    using BookingSystem;

    /// <summary>
    /// Displays data for a flight bookable object.
    /// </summary>
    internal partial class FlightBookableView : UserControl, IBookableView
    {
        private FlightBookable flightBookable;

        /// <summary>
        /// Initializes a new instance of the <see cref="FlightBookableView"/> class.
        /// </summary>
        /// <param name="bookable">Bookable to be displayed in view.</param>
        public FlightBookableView(FlightBookable bookable)
        {
            this.InitializeComponent();
            this.UserControl = this;
            this.flightBookable = bookable;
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
        public Bookable Bookable => this.flightBookable;

        /// <summary>
        /// Displays bookable information in UserControl labels.
        /// </summary>
        private void UpdateView()
        {
            // display flight info
            this.AirlineLabel.Text = this.flightBookable.Airline;
            this.LocationLabel.Text = this.flightBookable.DepartureLocation + " -> " + this.flightBookable.Destination;

            // display bookable info
            this.DateLabel.Text = this.flightBookable.Date.ToString();
            this.PriceLabel.Text = "$" + this.flightBookable.Price.ToString("F2");
            this.DiscountPriceLabel.Text = "$" + this.flightBookable.DiscountPrice.ToString("F2");
            this.CancellableLabel.Text = this.flightBookable.IsCancellable ? "Cancellable" : "Not Cancellable";
            this.BookedNumLabel.Text = "Booked: " + this.flightBookable.CurrentCapacity.ToString() + "/" + this.Bookable.MaxCapacity.ToString();
            if (this.flightBookable.IsDiscounted)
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
            this.BookButtonClicked?.Invoke(this, this.flightBookable);
        }
    }
}

// Evan Bay
// 011894105
// <copyright file="BookingSoftware.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSoftware
{
    using System.Diagnostics;
    using System.Windows.Forms;
    using BookingSystem;

    /// <summary>
    /// Contains functionality for main program UI behavior.
    /// </summary>
    public partial class BookingSystemView : Form
    {
        private AppManager appManager;
        private Panel previousPanel;
        private List<IBookableView> bookableViews = new ();
        private Dictionary<Bookable, IBookableView> bookableDict = new ();
        private Dictionary<Type, FlowLayoutPanel> panelMap;

        /// <summary>
        /// Initializes a new instance of the <see cref="BookingSystemView"/> class.
        /// </summary>
        public BookingSystemView()
        {
            this.InitializeComponent();

            this.Calendar.DateSelected += this.Calendar_DateSelected;
            this.SortComboBox.SelectedValueChanged += this.SortComboBox_SelectedValueChanged;
            this.SearchTextBox.TextChanged += this.SearchTextBox_TextChanged;
            SearchEngine.BookableSearchMatched += this.EnableBookableView;

            this.panelMap = new ()
            {
                { typeof(HotelBookable), this.HotelBookingsFlowLayoutPanel },
                { typeof(FlightBookable), this.FlightBookingsFlowLayoutPanel },
                { typeof(RestaurantBookable), this.RestaurantBookingsFlowLayoutPanel },
            };


            this.panels = new ()
            {
                this.HomeScreenPanel,
                this.LoginPanel,
                this.MainScreenPanel,
            };

            int numBookings = 100;
            // creates 100 bookables of each type
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();
            this.appManager = new AppManager(numBookings);
            stopwatch.Stop();

            Debug.WriteLine("Processed " + numBookings + " bookings in " + stopwatch.ElapsedMilliseconds + " ms");

            // creates user controls to populate bookable tabs
            this.CreateBookableViews();

            this.previousPanel = this.HomeScreenPanel;
            this.SwitchToPanel(this.HomeScreenPanel);
        }

        private void CreateBookableViews()
        {
            Stopwatch stopwatch = new Stopwatch();

            stopwatch.Start();
            foreach (Bookable bookable in this.appManager.Bookables)
            {
                IBookableView bookableView = BookableViewFactory.CreateView(bookable);
                bookableView.BookButtonClicked += this.BookableView_BookButtonClicked;
                this.bookableViews.Add(bookableView);
                this.bookableDict[bookable] = bookableView;
                this.LoadBookableView(bookableView);
            }
            stopwatch.Stop();
            Debug.WriteLine("Loaded in " + stopwatch.ElapsedMilliseconds + " ms");
        }

        private Bookable bookableBooking;

        private void BookableView_BookButtonClicked(object? sender, Bookable bookable)
        {
            // verify non-guest account
            if (this.appManager.ActiveAccount != null)
            {
                NumericUpDown counter = this.GuestCountNumericUpDown;

                // reset number value
                counter.Maximum = bookable.MaxCapacity - bookable.CurrentCapacity;
                if (bookable.CurrentCapacity != bookable.MaxCapacity)
                {
                    counter.Minimum = 1;
                    counter.Value = 1;
                }
                else
                {
                    counter.Minimum = 0;
                    counter.Value = 0;
                }

                // bring up pop-up asking for num guests
                this.GuestCountBox.Visible = true;
                this.bookableBooking = bookable;
            }
            else
            {
                this.GuestBookError.Visible = true;
            }
        }

        private void AttemptBookButton_Click(object sender, EventArgs e)
        {
            // add guest count to bookable
            this.bookableBooking.AddGuests((int)this.GuestCountNumericUpDown.Value);

            // create booking at guest count containing guest number

            // add booking to user's bookings
            IBookableView bookableView = BookableViewFactory.CreateView(this.bookableBooking);
            this.CustomerBookingsFlowLayoutPanel.Controls.Add(bookableView.UserControl);
            this.GuestCountBox.Visible = false;
        }

        private void OkayButton_Click(object sender, EventArgs e)
        {
            this.GuestBookError.Visible = false;
        }

        private void BookCancelButton_Click(object sender, EventArgs e)
        {
            this.GuestCountBox.Visible = false;
        }

        private void LoadBookableView(IBookableView bookableView)
        {
            Type type = bookableView.Bookable.GetType();

            if (this.panelMap.TryGetValue(type, out var panel))
            {
                panel.Controls.Add(bookableView.UserControl);
            }
            else
            {
                throw new ArgumentException("No panel registered for this bookable type");
            }
        }

        private void SwitchToPanel(Panel panel)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            // make all panels invisible
            // set previous panel to be last visible panel
            foreach (Panel p in this.panels)
            {
                if (p.Visible == true)
                {
                    this.previousPanel = p;
                }

                p.Visible = false;
            }

            panel.Visible = true;

            sw.Stop();
            Debug.WriteLine("Panel loaded in " + sw.ElapsedMilliseconds + " ms");
        }

        /// <summary>
        /// Switches view or displays error after login attempt.
        /// </summary>
        /// <param name="sender">Login button.</param>
        /// <param name="e">Event data.</param>
        private void LoginAttemptButton_Click(object sender, EventArgs e)
        {
            string username = this.LoginUsernameTextBox.Text;
            string password = this.LoginPasswordTextBox.Text;

            try
            {
                // hide previous error before new attempt
                this.LoginErrorLabel.Visible = false;
                if (this.appManager.AttemptLogin(username, password))
                {
                    this.SwitchToPanel(this.MainScreenPanel);

                    // show correct account panel (customer view)
                    this.AccountPanel.Visible = true;
                    this.GuestAccountPanel.Visible = false;
                }
            }
            catch (ArgumentNullException ex)
            {
                if (ex.ParamName == "username")
                {
                    this.ShowLoginError(this.LoginErrorLabel, "username cannot be empty");
                }

                if (ex.ParamName == "password")
                {
                    this.ShowLoginError(this.LoginErrorLabel, "password cannot be empty");
                }
            }
            catch (KeyNotFoundException)
            {
                this.ShowLoginError(this.LoginErrorLabel, "account not found");
            }
            catch (ArgumentException)
            {
                this.ShowLoginError(this.LoginErrorLabel, "password is incorrect");
            }
        }

        /// <summary>
        /// Displays error depending on account creation attempt.
        /// </summary>
        /// <param name="sender">Create account button.</param>
        /// <param name="e">Event data.</param>
        private void CreateAccountAttemptButton_Click(object sender, EventArgs e)
        {
            string username = this.LoginUsernameTextBox.Text;
            string password = this.LoginPasswordTextBox.Text;

            try
            {
                // hide previous error before new attempt
                this.LoginErrorLabel.Visible = false;
                this.appManager.AttemptAccountCreation(username, password);
            }
            catch (ArgumentNullException ex)
            {
                if (ex.ParamName == "username")
                {
                    this.ShowLoginError(this.LoginErrorLabel, "username cannot be empty");
                }

                if (ex.ParamName == "password")
                {
                    this.ShowLoginError(this.LoginErrorLabel, "password cannot be empty");
                }
            }
            catch (ArgumentException)
            {
                this.ShowLoginError(this.LoginErrorLabel, "username is taken");
            }
        }

        /// <summary>
        /// Sets label to string, turn label visible, and center label.
        /// </summary>
        /// <param name="label">Label to be modified.</param>
        /// <param name="str">String to be displayed in label.</param>
        private void ShowLoginError(Label label, string str)
        {
            label.Visible = true;
            label.Text = str;
            ControlUtil.CenterElementHorizontally(label);
        }

        private void GuestButton_Click(object sender, EventArgs e)
        {
            this.SwitchToPanel(this.MainScreenPanel);

            // show correct account panel (guest view)
            this.GuestAccountPanel.Visible = true;
            this.AccountPanel.Visible = false;
        }

        private void Calendar_DateSelected(object? sender, DateRangeEventArgs e)
        {
            if (this.SelectedDateCheckBox.Checked)
            {
                // pause layout for performance
                this.SuspendPanels();

                // hide all views
                foreach (IBookableView bookableView in this.bookableViews)
                {
                    bookableView.UserControl.Visible = false;
                }

                // call search engine method
                SearchEngine.SearchDate(this.appManager.Bookables, DateOnly.FromDateTime(this.Calendar.SelectionStart));

                // resume layout
                this.ResumePanels();
            }
        }

        private void SearchTextBox_TextChanged(object? sender, EventArgs e)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            // pause layout for performance
            this.SuspendPanels();

            // hide all views
            foreach (IBookableView bookableView in this.bookableViews)
            {
                bookableView.UserControl.Visible = false;
            }

            // call search engine method
            SearchEngine.SearchNameAndLocation(this.appManager.Bookables, this.SearchTextBox.Text);

            // resume layout
            this.ResumePanels();
            sw.Stop();
            Debug.WriteLine("Searched in " + sw.ElapsedMilliseconds + " ms");
        }

        private void EnableBookableView(Bookable bookable)
        {
            this.bookableDict[bookable].UserControl.Visible = true;
        }

        private void SortComboBox_SelectedValueChanged(object? sender, EventArgs e)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            if (!this.AscendingCheckBox.Checked && !this.DescendingCheckBox.Checked)
            {
                this.AscendingCheckBox.Checked = true;
            }

            string? selectedVal = this.SortComboBox.Text;
            if (selectedVal != null)
            {
                List<Bookable> sorted = new ();
                this.SuspendAndClearPanels();

                if (selectedVal == "Price")
                {
                    sorted = this.AscendingCheckBox.Checked
                        ? SearchEngine.SortByPriceAscending(this.appManager.Bookables)
                        : SearchEngine.SortByPriceDescending(this.appManager.Bookables);
                }
                else if (selectedVal == "Date")
                {
                    sorted = this.AscendingCheckBox.Checked
                        ? SearchEngine.SortByDateAscending(this.appManager.Bookables)
                        : SearchEngine.SortByDateDescending(this.appManager.Bookables);
                }
                else if (selectedVal == "Remaining Capacity")
                {
                    sorted = this.AscendingCheckBox.Checked 
                        ? SearchEngine.SortByRemainingCapacityAscending(this.appManager.Bookables)
                        : SearchEngine.SortByRemainingCapacityDescending(this.appManager.Bookables);
                }
                else if (selectedVal == "Discount")
                {
                    sorted = this.AscendingCheckBox.Checked
                        ? SearchEngine.SortByDiscountAscending(this.appManager.Bookables)
                        : SearchEngine.SortByDiscountDescending(this.appManager.Bookables);
                }

                if (sorted.Count > 0)
                {
                    foreach (Bookable bookable in sorted)
                    {
                        this.LoadBookableView(this.bookableDict[bookable]);
                    }
                }
                else
                {
                    foreach (IBookableView bookableView in this.bookableViews)
                    {
                        this.LoadBookableView(bookableView);
                    }
                }

                this.ResumePanels();

                sw.Stop();
                Debug.WriteLine("Sorted in " + sw.ElapsedMilliseconds + " ms");
            }
        }

        private void SuspendAndClearPanels()
        {
            foreach (FlowLayoutPanel panel in this.panelMap.Values)
            {
                panel.SuspendLayout();
                panel.Controls.Clear();
            }
        }

        private void SuspendPanels()
        {
            foreach (FlowLayoutPanel panel in this.panelMap.Values)
            {
                panel.SuspendLayout();
            }
        }

        private void ResumePanels()
        {
            foreach (FlowLayoutPanel panel in this.panelMap.Values)
            {
                panel.ResumeLayout();
            }
        }

        private void AscendingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (this.AscendingCheckBox.Checked)
            {
                this.DescendingCheckBox.Checked = false;
                if (!string.IsNullOrEmpty(this.SortComboBox.Text))
                {
                    this.SortComboBox_SelectedValueChanged(sender, e);
                }
            }
        }

        private void DescendingCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (this.DescendingCheckBox.Checked)
            {
                this.AscendingCheckBox.Checked = false;
                if (!string.IsNullOrEmpty(this.SortComboBox.Text))
                {
                    this.SortComboBox_SelectedValueChanged(sender, e);
                }
            }
        }

        private void SelectedDateCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.SelectedDateCheckBox.Checked)
            {
                foreach (IBookableView bookableView in this.bookableViews)
                {
                    bookableView.UserControl.Visible = true;
                }
            }
        }

        private void LogoutButton_Click(object sender, EventArgs e)
        {
            this.appManager.LogoutOfAccount();
            this.SwitchToPanel(this.HomeScreenPanel);
        }

        private void GuestLoginButton_Click(object sender, EventArgs e)
        {
            this.SwitchToPanel(this.LoginPanel);
        }

        private void GuestCreateAccountButton_Click(object sender, EventArgs e)
        {
            this.SwitchToPanel(this.LoginPanel);
        }

        private void LoginBackButton_Click(object sender, EventArgs e)
        {
            this.SwitchToPanel(this.previousPanel);
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            this.SwitchToPanel(this.LoginPanel);
        }

        private void CreateAccountButton_Click(object sender, EventArgs e)
        {
            this.SwitchToPanel(this.LoginPanel);
        }

        private void ViewBookingsButton_Click(object sender, EventArgs e)
        {
            this.CustomerBookingsFlowLayoutPanel.Visible = !this.CustomerBookingsFlowLayoutPanel.Visible;
        }
    }
}

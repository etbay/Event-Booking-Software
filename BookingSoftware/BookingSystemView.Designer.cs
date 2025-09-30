namespace BookingSoftware
{
    partial class BookingSystemView
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            HomeScreenPanel = new Panel();
            LoginButton = new Button();
            CreateAccountButton = new Button();
            GuestButton = new Button();
            LoginPanel = new Panel();
            LoginErrorLabel = new Label();
            CreateAccountAttemptButton = new Button();
            LoginOrLabel = new Label();
            LoginPasswordLabel = new Label();
            LoginUsernameLabel = new Label();
            LoginBackButton = new Button();
            LoginAttemptButton = new Button();
            LoginPasswordTextBox = new TextBox();
            LoginUsernameTextBox = new TextBox();
            MainScreenPanel = new Panel();
            CustomerBookingsFlowLayoutPanel = new FlowLayoutPanel();
            GuestBookError = new GroupBox();
            OkayButton = new Button();
            MustBeLoggedInLabel = new Label();
            GuestCountBox = new GroupBox();
            BookCancelButton = new Button();
            AttemptBookButton = new Button();
            label3 = new Label();
            GuestCountNumericUpDown = new NumericUpDown();
            GuestAccountPanel = new Panel();
            GuestAccountButtonsFlowLayoutPanel = new FlowLayoutPanel();
            GuestLoginButton = new Button();
            GuestCreateAccountButton = new Button();
            AccountPanel = new Panel();
            AccountButtonsFlowLayoutPanel = new FlowLayoutPanel();
            LogoutButton = new Button();
            ViewBookingsButton = new Button();
            CalendarPanel = new Panel();
            SelectedDateCheckBox = new CheckBox();
            SearchTextBox = new TextBox();
            label2 = new Label();
            DescendingCheckBox = new CheckBox();
            AscendingCheckBox = new CheckBox();
            label1 = new Label();
            SortComboBox = new ComboBox();
            Calendar = new MonthCalendar();
            BookingsTabControl = new TabControl();
            HotelTabPage = new TabPage();
            HotelBookingsFlowLayoutPanel = new FlowLayoutPanel();
            FlightTabPage = new TabPage();
            FlightBookingsFlowLayoutPanel = new FlowLayoutPanel();
            RestaurantTabPage = new TabPage();
            RestaurantBookingsFlowLayoutPanel = new FlowLayoutPanel();
            HomeScreenPanel.SuspendLayout();
            LoginPanel.SuspendLayout();
            MainScreenPanel.SuspendLayout();
            GuestBookError.SuspendLayout();
            GuestCountBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GuestCountNumericUpDown).BeginInit();
            GuestAccountPanel.SuspendLayout();
            GuestAccountButtonsFlowLayoutPanel.SuspendLayout();
            AccountPanel.SuspendLayout();
            AccountButtonsFlowLayoutPanel.SuspendLayout();
            CalendarPanel.SuspendLayout();
            BookingsTabControl.SuspendLayout();
            HotelTabPage.SuspendLayout();
            FlightTabPage.SuspendLayout();
            RestaurantTabPage.SuspendLayout();
            SuspendLayout();
            // 
            // HomeScreenPanel
            // 
            HomeScreenPanel.Controls.Add(LoginButton);
            HomeScreenPanel.Controls.Add(CreateAccountButton);
            HomeScreenPanel.Controls.Add(GuestButton);
            HomeScreenPanel.Location = new Point(0, 0);
            HomeScreenPanel.Name = "HomeScreenPanel";
            HomeScreenPanel.Size = new Size(1006, 529);
            HomeScreenPanel.TabIndex = 0;
            // 
            // LoginButton
            // 
            LoginButton.Location = new Point(456, 168);
            LoginButton.Name = "LoginButton";
            LoginButton.Size = new Size(94, 29);
            LoginButton.TabIndex = 0;
            LoginButton.Text = "Login";
            LoginButton.UseVisualStyleBackColor = true;
            LoginButton.Click += LoginButton_Click;
            // 
            // CreateAccountButton
            // 
            CreateAccountButton.Location = new Point(439, 240);
            CreateAccountButton.Name = "CreateAccountButton";
            CreateAccountButton.Size = new Size(128, 29);
            CreateAccountButton.TabIndex = 0;
            CreateAccountButton.Text = "Create Account";
            CreateAccountButton.UseVisualStyleBackColor = true;
            CreateAccountButton.Click += CreateAccountButton_Click;
            // 
            // GuestButton
            // 
            GuestButton.Location = new Point(431, 312);
            GuestButton.Name = "GuestButton";
            GuestButton.Size = new Size(144, 29);
            GuestButton.TabIndex = 0;
            GuestButton.Text = "Continue as Guest";
            GuestButton.UseVisualStyleBackColor = true;
            GuestButton.Click += GuestButton_Click;
            // 
            // LoginPanel
            // 
            LoginPanel.Controls.Add(LoginErrorLabel);
            LoginPanel.Controls.Add(CreateAccountAttemptButton);
            LoginPanel.Controls.Add(LoginOrLabel);
            LoginPanel.Controls.Add(LoginPasswordLabel);
            LoginPanel.Controls.Add(LoginUsernameLabel);
            LoginPanel.Controls.Add(LoginBackButton);
            LoginPanel.Controls.Add(LoginAttemptButton);
            LoginPanel.Controls.Add(LoginPasswordTextBox);
            LoginPanel.Controls.Add(LoginUsernameTextBox);
            LoginPanel.Location = new Point(0, 0);
            LoginPanel.Name = "LoginPanel";
            LoginPanel.Size = new Size(1006, 529);
            LoginPanel.TabIndex = 1;
            LoginPanel.Visible = false;
            // 
            // LoginErrorLabel
            // 
            LoginErrorLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            LoginErrorLabel.AutoSize = true;
            LoginErrorLabel.BackColor = SystemColors.Control;
            LoginErrorLabel.ForeColor = Color.Red;
            LoginErrorLabel.Location = new Point(483, 416);
            LoginErrorLabel.Name = "LoginErrorLabel";
            LoginErrorLabel.Size = new Size(41, 20);
            LoginErrorLabel.TabIndex = 5;
            LoginErrorLabel.Text = "Error";
            LoginErrorLabel.TextAlign = ContentAlignment.MiddleCenter;
            LoginErrorLabel.Visible = false;
            // 
            // CreateAccountAttemptButton
            // 
            CreateAccountAttemptButton.Location = new Point(435, 343);
            CreateAccountAttemptButton.Name = "CreateAccountAttemptButton";
            CreateAccountAttemptButton.Size = new Size(136, 29);
            CreateAccountAttemptButton.TabIndex = 4;
            CreateAccountAttemptButton.Text = "Create Account";
            CreateAccountAttemptButton.UseVisualStyleBackColor = true;
            CreateAccountAttemptButton.Click += CreateAccountAttemptButton_Click;
            // 
            // LoginOrLabel
            // 
            LoginOrLabel.AutoSize = true;
            LoginOrLabel.Location = new Point(492, 308);
            LoginOrLabel.Name = "LoginOrLabel";
            LoginOrLabel.Size = new Size(23, 20);
            LoginOrLabel.TabIndex = 3;
            LoginOrLabel.Text = "or";
            // 
            // LoginPasswordLabel
            // 
            LoginPasswordLabel.AutoSize = true;
            LoginPasswordLabel.Location = new Point(312, 208);
            LoginPasswordLabel.Name = "LoginPasswordLabel";
            LoginPasswordLabel.Size = new Size(73, 20);
            LoginPasswordLabel.TabIndex = 2;
            LoginPasswordLabel.Text = "Password:";
            // 
            // LoginUsernameLabel
            // 
            LoginUsernameLabel.AutoSize = true;
            LoginUsernameLabel.Location = new Point(312, 160);
            LoginUsernameLabel.Name = "LoginUsernameLabel";
            LoginUsernameLabel.Size = new Size(78, 20);
            LoginUsernameLabel.TabIndex = 2;
            LoginUsernameLabel.Text = "Username:";
            // 
            // LoginBackButton
            // 
            LoginBackButton.Location = new Point(8, 488);
            LoginBackButton.Name = "LoginBackButton";
            LoginBackButton.Size = new Size(94, 29);
            LoginBackButton.TabIndex = 1;
            LoginBackButton.Text = "Back";
            LoginBackButton.UseVisualStyleBackColor = true;
            LoginBackButton.Click += LoginBackButton_Click;
            // 
            // LoginAttemptButton
            // 
            LoginAttemptButton.Location = new Point(456, 264);
            LoginAttemptButton.Name = "LoginAttemptButton";
            LoginAttemptButton.Size = new Size(94, 29);
            LoginAttemptButton.TabIndex = 1;
            LoginAttemptButton.Text = "Login";
            LoginAttemptButton.UseVisualStyleBackColor = true;
            LoginAttemptButton.Click += LoginAttemptButton_Click;
            // 
            // LoginPasswordTextBox
            // 
            LoginPasswordTextBox.Location = new Point(397, 208);
            LoginPasswordTextBox.Name = "LoginPasswordTextBox";
            LoginPasswordTextBox.Size = new Size(213, 27);
            LoginPasswordTextBox.TabIndex = 0;
            // 
            // LoginUsernameTextBox
            // 
            LoginUsernameTextBox.Location = new Point(397, 160);
            LoginUsernameTextBox.Name = "LoginUsernameTextBox";
            LoginUsernameTextBox.Size = new Size(213, 27);
            LoginUsernameTextBox.TabIndex = 0;
            // 
            // MainScreenPanel
            // 
            MainScreenPanel.Controls.Add(CustomerBookingsFlowLayoutPanel);
            MainScreenPanel.Controls.Add(GuestBookError);
            MainScreenPanel.Controls.Add(GuestCountBox);
            MainScreenPanel.Controls.Add(GuestAccountPanel);
            MainScreenPanel.Controls.Add(AccountPanel);
            MainScreenPanel.Controls.Add(CalendarPanel);
            MainScreenPanel.Controls.Add(BookingsTabControl);
            MainScreenPanel.Location = new Point(0, 0);
            MainScreenPanel.Name = "MainScreenPanel";
            MainScreenPanel.Size = new Size(1006, 529);
            MainScreenPanel.TabIndex = 2;
            // 
            // CustomerBookingsFlowLayoutPanel
            // 
            CustomerBookingsFlowLayoutPanel.AutoScroll = true;
            CustomerBookingsFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            CustomerBookingsFlowLayoutPanel.Location = new Point(0, 0);
            CustomerBookingsFlowLayoutPanel.Name = "CustomerBookingsFlowLayoutPanel";
            CustomerBookingsFlowLayoutPanel.Padding = new Padding(160, 0, 0, 0);
            CustomerBookingsFlowLayoutPanel.Size = new Size(1008, 496);
            CustomerBookingsFlowLayoutPanel.TabIndex = 0;
            CustomerBookingsFlowLayoutPanel.Visible = false;
            CustomerBookingsFlowLayoutPanel.WrapContents = false;
            // 
            // GuestBookError
            // 
            GuestBookError.Controls.Add(OkayButton);
            GuestBookError.Controls.Add(MustBeLoggedInLabel);
            GuestBookError.Location = new Point(220, 180);
            GuestBookError.Name = "GuestBookError";
            GuestBookError.Size = new Size(250, 101);
            GuestBookError.TabIndex = 0;
            GuestBookError.TabStop = false;
            GuestBookError.Text = "Error";
            GuestBookError.Visible = false;
            // 
            // OkayButton
            // 
            OkayButton.Location = new Point(81, 64);
            OkayButton.Name = "OkayButton";
            OkayButton.Size = new Size(94, 29);
            OkayButton.TabIndex = 1;
            OkayButton.Text = "Okay";
            OkayButton.UseVisualStyleBackColor = true;
            OkayButton.Click += OkayButton_Click;
            // 
            // MustBeLoggedInLabel
            // 
            MustBeLoggedInLabel.AutoSize = true;
            MustBeLoggedInLabel.Location = new Point(21, 32);
            MustBeLoggedInLabel.Name = "MustBeLoggedInLabel";
            MustBeLoggedInLabel.Size = new Size(214, 20);
            MustBeLoggedInLabel.TabIndex = 0;
            MustBeLoggedInLabel.Text = "You must be logged in to book";
            // 
            // GuestCountBox
            // 
            GuestCountBox.Controls.Add(BookCancelButton);
            GuestCountBox.Controls.Add(AttemptBookButton);
            GuestCountBox.Controls.Add(label3);
            GuestCountBox.Controls.Add(GuestCountNumericUpDown);
            GuestCountBox.Location = new Point(200, 180);
            GuestCountBox.Name = "GuestCountBox";
            GuestCountBox.Size = new Size(288, 98);
            GuestCountBox.TabIndex = 0;
            GuestCountBox.TabStop = false;
            GuestCountBox.Text = "Guest Count";
            GuestCountBox.Visible = false;
            // 
            // BookCancelButton
            // 
            BookCancelButton.Location = new Point(8, 64);
            BookCancelButton.Name = "BookCancelButton";
            BookCancelButton.Size = new Size(80, 29);
            BookCancelButton.TabIndex = 3;
            BookCancelButton.Text = "Cancel";
            BookCancelButton.UseVisualStyleBackColor = true;
            BookCancelButton.Click += BookCancelButton_Click;
            // 
            // AttemptBookButton
            // 
            AttemptBookButton.Location = new Point(208, 64);
            AttemptBookButton.Name = "AttemptBookButton";
            AttemptBookButton.Size = new Size(70, 29);
            AttemptBookButton.TabIndex = 2;
            AttemptBookButton.Text = "Book";
            AttemptBookButton.UseVisualStyleBackColor = true;
            AttemptBookButton.Click += AttemptBookButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 35);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.TabIndex = 1;
            label3.Text = "Guests:";
            // 
            // GuestCountNumericUpDown
            // 
            GuestCountNumericUpDown.Location = new Point(96, 32);
            GuestCountNumericUpDown.Name = "GuestCountNumericUpDown";
            GuestCountNumericUpDown.Size = new Size(150, 27);
            GuestCountNumericUpDown.TabIndex = 0;
            // 
            // GuestAccountPanel
            // 
            GuestAccountPanel.Controls.Add(GuestAccountButtonsFlowLayoutPanel);
            GuestAccountPanel.Dock = DockStyle.Bottom;
            GuestAccountPanel.Location = new Point(0, 463);
            GuestAccountPanel.Name = "GuestAccountPanel";
            GuestAccountPanel.Size = new Size(728, 33);
            GuestAccountPanel.TabIndex = 1;
            GuestAccountPanel.Visible = false;
            // 
            // GuestAccountButtonsFlowLayoutPanel
            // 
            GuestAccountButtonsFlowLayoutPanel.Controls.Add(GuestLoginButton);
            GuestAccountButtonsFlowLayoutPanel.Controls.Add(GuestCreateAccountButton);
            GuestAccountButtonsFlowLayoutPanel.Dock = DockStyle.Fill;
            GuestAccountButtonsFlowLayoutPanel.Location = new Point(0, 0);
            GuestAccountButtonsFlowLayoutPanel.Name = "GuestAccountButtonsFlowLayoutPanel";
            GuestAccountButtonsFlowLayoutPanel.Size = new Size(728, 33);
            GuestAccountButtonsFlowLayoutPanel.TabIndex = 0;
            // 
            // GuestLoginButton
            // 
            GuestLoginButton.Location = new Point(3, 3);
            GuestLoginButton.Name = "GuestLoginButton";
            GuestLoginButton.Size = new Size(93, 29);
            GuestLoginButton.TabIndex = 1;
            GuestLoginButton.Text = "Login";
            GuestLoginButton.UseVisualStyleBackColor = true;
            GuestLoginButton.Click += GuestLoginButton_Click;
            // 
            // GuestCreateAccountButton
            // 
            GuestCreateAccountButton.Location = new Point(102, 3);
            GuestCreateAccountButton.Name = "GuestCreateAccountButton";
            GuestCreateAccountButton.Size = new Size(133, 29);
            GuestCreateAccountButton.TabIndex = 0;
            GuestCreateAccountButton.Text = "Create Account";
            GuestCreateAccountButton.UseVisualStyleBackColor = true;
            GuestCreateAccountButton.Click += GuestCreateAccountButton_Click;
            // 
            // AccountPanel
            // 
            AccountPanel.Controls.Add(AccountButtonsFlowLayoutPanel);
            AccountPanel.Dock = DockStyle.Bottom;
            AccountPanel.Location = new Point(0, 496);
            AccountPanel.Name = "AccountPanel";
            AccountPanel.Size = new Size(728, 33);
            AccountPanel.TabIndex = 0;
            AccountPanel.Visible = false;
            // 
            // AccountButtonsFlowLayoutPanel
            // 
            AccountButtonsFlowLayoutPanel.Controls.Add(LogoutButton);
            AccountButtonsFlowLayoutPanel.Controls.Add(ViewBookingsButton);
            AccountButtonsFlowLayoutPanel.Dock = DockStyle.Fill;
            AccountButtonsFlowLayoutPanel.Location = new Point(0, 0);
            AccountButtonsFlowLayoutPanel.Name = "AccountButtonsFlowLayoutPanel";
            AccountButtonsFlowLayoutPanel.Size = new Size(728, 33);
            AccountButtonsFlowLayoutPanel.TabIndex = 0;
            // 
            // LogoutButton
            // 
            LogoutButton.Location = new Point(3, 3);
            LogoutButton.Name = "LogoutButton";
            LogoutButton.Size = new Size(94, 29);
            LogoutButton.TabIndex = 0;
            LogoutButton.Text = "Logout";
            LogoutButton.UseVisualStyleBackColor = true;
            LogoutButton.Click += LogoutButton_Click;
            // 
            // ViewBookingsButton
            // 
            ViewBookingsButton.Location = new Point(103, 3);
            ViewBookingsButton.Name = "ViewBookingsButton";
            ViewBookingsButton.Size = new Size(137, 29);
            ViewBookingsButton.TabIndex = 1;
            ViewBookingsButton.Text = "View Bookings";
            ViewBookingsButton.UseVisualStyleBackColor = true;
            ViewBookingsButton.Click += ViewBookingsButton_Click;
            // 
            // CalendarPanel
            // 
            CalendarPanel.Controls.Add(SelectedDateCheckBox);
            CalendarPanel.Controls.Add(SearchTextBox);
            CalendarPanel.Controls.Add(label2);
            CalendarPanel.Controls.Add(DescendingCheckBox);
            CalendarPanel.Controls.Add(AscendingCheckBox);
            CalendarPanel.Controls.Add(label1);
            CalendarPanel.Controls.Add(SortComboBox);
            CalendarPanel.Controls.Add(Calendar);
            CalendarPanel.Dock = DockStyle.Right;
            CalendarPanel.Location = new Point(728, 0);
            CalendarPanel.Name = "CalendarPanel";
            CalendarPanel.Size = new Size(278, 529);
            CalendarPanel.TabIndex = 0;
            // 
            // SelectedDateCheckBox
            // 
            SelectedDateCheckBox.AutoSize = true;
            SelectedDateCheckBox.Checked = true;
            SelectedDateCheckBox.CheckState = CheckState.Checked;
            SelectedDateCheckBox.Location = new Point(72, 248);
            SelectedDateCheckBox.Name = "SelectedDateCheckBox";
            SelectedDateCheckBox.Size = new Size(152, 24);
            SelectedDateCheckBox.TabIndex = 7;
            SelectedDateCheckBox.Text = "Use Selected Date";
            SelectedDateCheckBox.UseVisualStyleBackColor = true;
            SelectedDateCheckBox.CheckedChanged += SelectedDateCheckBox_CheckedChanged;
            // 
            // SearchTextBox
            // 
            SearchTextBox.Location = new Point(16, 320);
            SearchTextBox.Name = "SearchTextBox";
            SearchTextBox.Size = new Size(248, 27);
            SearchTextBox.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 296);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 5;
            label2.Text = "Search:";
            // 
            // DescendingCheckBox
            // 
            DescendingCheckBox.AutoSize = true;
            DescendingCheckBox.Location = new Point(168, 438);
            DescendingCheckBox.Name = "DescendingCheckBox";
            DescendingCheckBox.Size = new Size(109, 24);
            DescendingCheckBox.TabIndex = 4;
            DescendingCheckBox.Text = "Descending";
            DescendingCheckBox.UseVisualStyleBackColor = true;
            DescendingCheckBox.CheckedChanged += DescendingCheckBox_CheckedChanged;
            // 
            // AscendingCheckBox
            // 
            AscendingCheckBox.AutoSize = true;
            AscendingCheckBox.Checked = true;
            AscendingCheckBox.CheckState = CheckState.Checked;
            AscendingCheckBox.Location = new Point(168, 408);
            AscendingCheckBox.Name = "AscendingCheckBox";
            AscendingCheckBox.Size = new Size(100, 24);
            AscendingCheckBox.TabIndex = 3;
            AscendingCheckBox.Text = "Ascending";
            AscendingCheckBox.UseVisualStyleBackColor = true;
            AscendingCheckBox.CheckedChanged += AscendingCheckBox_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 382);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 2;
            label1.Text = "Sort by:";
            // 
            // SortComboBox
            // 
            SortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SortComboBox.FormattingEnabled = true;
            SortComboBox.Items.AddRange(new object[] { "", "Price", "Discount", "Date", "Remaining Capacity" });
            SortComboBox.Location = new Point(16, 406);
            SortComboBox.Name = "SortComboBox";
            SortComboBox.Size = new Size(136, 28);
            SortComboBox.TabIndex = 1;
            // 
            // Calendar
            // 
            Calendar.Location = new Point(8, 32);
            Calendar.MaxSelectionCount = 1;
            Calendar.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            Calendar.Name = "Calendar";
            Calendar.TabIndex = 0;
            // 
            // BookingsTabControl
            // 
            BookingsTabControl.Controls.Add(HotelTabPage);
            BookingsTabControl.Controls.Add(FlightTabPage);
            BookingsTabControl.Controls.Add(RestaurantTabPage);
            BookingsTabControl.Dock = DockStyle.Fill;
            BookingsTabControl.Location = new Point(0, 0);
            BookingsTabControl.Name = "BookingsTabControl";
            BookingsTabControl.SelectedIndex = 0;
            BookingsTabControl.Size = new Size(1006, 529);
            BookingsTabControl.TabIndex = 0;
            // 
            // HotelTabPage
            // 
            HotelTabPage.Controls.Add(HotelBookingsFlowLayoutPanel);
            HotelTabPage.Location = new Point(4, 29);
            HotelTabPage.Name = "HotelTabPage";
            HotelTabPage.Padding = new Padding(3);
            HotelTabPage.Size = new Size(998, 496);
            HotelTabPage.TabIndex = 0;
            HotelTabPage.Text = "Hotels";
            HotelTabPage.UseVisualStyleBackColor = true;
            // 
            // HotelBookingsFlowLayoutPanel
            // 
            HotelBookingsFlowLayoutPanel.AutoScroll = true;
            HotelBookingsFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            HotelBookingsFlowLayoutPanel.Location = new Point(3, 3);
            HotelBookingsFlowLayoutPanel.Name = "HotelBookingsFlowLayoutPanel";
            HotelBookingsFlowLayoutPanel.Size = new Size(717, 461);
            HotelBookingsFlowLayoutPanel.TabIndex = 0;
            HotelBookingsFlowLayoutPanel.WrapContents = false;
            // 
            // FlightTabPage
            // 
            FlightTabPage.Controls.Add(FlightBookingsFlowLayoutPanel);
            FlightTabPage.Location = new Point(4, 29);
            FlightTabPage.Name = "FlightTabPage";
            FlightTabPage.Padding = new Padding(3);
            FlightTabPage.Size = new Size(998, 496);
            FlightTabPage.TabIndex = 1;
            FlightTabPage.Text = "Flights";
            FlightTabPage.UseVisualStyleBackColor = true;
            // 
            // FlightBookingsFlowLayoutPanel
            // 
            FlightBookingsFlowLayoutPanel.AutoScroll = true;
            FlightBookingsFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            FlightBookingsFlowLayoutPanel.Location = new Point(0, 0);
            FlightBookingsFlowLayoutPanel.Name = "FlightBookingsFlowLayoutPanel";
            FlightBookingsFlowLayoutPanel.Size = new Size(717, 461);
            FlightBookingsFlowLayoutPanel.TabIndex = 1;
            FlightBookingsFlowLayoutPanel.WrapContents = false;
            // 
            // RestaurantTabPage
            // 
            RestaurantTabPage.Controls.Add(RestaurantBookingsFlowLayoutPanel);
            RestaurantTabPage.Location = new Point(4, 29);
            RestaurantTabPage.Name = "RestaurantTabPage";
            RestaurantTabPage.Size = new Size(998, 496);
            RestaurantTabPage.TabIndex = 2;
            RestaurantTabPage.Text = "Restaurants";
            RestaurantTabPage.UseVisualStyleBackColor = true;
            // 
            // RestaurantBookingsFlowLayoutPanel
            // 
            RestaurantBookingsFlowLayoutPanel.AutoScroll = true;
            RestaurantBookingsFlowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            RestaurantBookingsFlowLayoutPanel.Location = new Point(0, 0);
            RestaurantBookingsFlowLayoutPanel.Name = "RestaurantBookingsFlowLayoutPanel";
            RestaurantBookingsFlowLayoutPanel.Size = new Size(717, 461);
            RestaurantBookingsFlowLayoutPanel.TabIndex = 2;
            RestaurantBookingsFlowLayoutPanel.WrapContents = false;
            // 
            // BookingSystemView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 529);
            Controls.Add(MainScreenPanel);
            Controls.Add(LoginPanel);
            Controls.Add(HomeScreenPanel);
            Name = "BookingSystemView";
            Text = "Booking Software";
            HomeScreenPanel.ResumeLayout(false);
            LoginPanel.ResumeLayout(false);
            LoginPanel.PerformLayout();
            MainScreenPanel.ResumeLayout(false);
            GuestBookError.ResumeLayout(false);
            GuestBookError.PerformLayout();
            GuestCountBox.ResumeLayout(false);
            GuestCountBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)GuestCountNumericUpDown).EndInit();
            GuestAccountPanel.ResumeLayout(false);
            GuestAccountButtonsFlowLayoutPanel.ResumeLayout(false);
            AccountPanel.ResumeLayout(false);
            AccountButtonsFlowLayoutPanel.ResumeLayout(false);
            CalendarPanel.ResumeLayout(false);
            CalendarPanel.PerformLayout();
            BookingsTabControl.ResumeLayout(false);
            HotelTabPage.ResumeLayout(false);
            FlightTabPage.ResumeLayout(false);
            RestaurantTabPage.ResumeLayout(false);
            ResumeLayout(false);
        }



        #endregion

        private Panel HomeScreenPanel;
            private Button LoginButton;
            private Button GuestButton;
            private Button CreateAccountButton;
        private Panel LoginPanel;
            private TextBox LoginPasswordTextBox;
            private TextBox LoginUsernameTextBox;
            private Button LoginBackButton;
            private Button LoginAttemptButton;
            private Label LoginPasswordLabel;
            private Label LoginUsernameLabel;
            private Label LoginErrorLabel;
            private Button CreateAccountAttemptButton;
            private Label LoginOrLabel;
        private Panel MainScreenPanel;
            private TabControl BookingsTabControl;
            private TabPage HotelTabPage;
            private TabPage FlightTabPage;
            private TabPage RestaurantTabPage;
            private Panel CalendarPanel;
                private MonthCalendar Calendar;
            private Panel AccountPanel;
                private FlowLayoutPanel AccountButtonsFlowLayoutPanel;
                private Button LogoutButton;
                private Button ViewBookingsButton;
            private Panel GuestAccountPanel;
                private FlowLayoutPanel GuestAccountButtonsFlowLayoutPanel;
                private Button GuestLoginButton;
                private Button GuestCreateAccountButton;

        private List<Panel> panels;
        private FlowLayoutPanel HotelBookingsFlowLayoutPanel;
        private FlowLayoutPanel FlightBookingsFlowLayoutPanel;
        private FlowLayoutPanel RestaurantBookingsFlowLayoutPanel;
        private ComboBox SortComboBox;
        private CheckBox DescendingCheckBox;
        private CheckBox AscendingCheckBox;
        private Label label1;
        private Label label2;
        private TextBox SearchTextBox;
        private CheckBox SelectedDateCheckBox;
        private GroupBox GuestCountBox;
        private Button AttemptBookButton;
        private Label label3;
        private NumericUpDown GuestCountNumericUpDown;
        private GroupBox GuestBookError;
        private Button OkayButton;
        private Label MustBeLoggedInLabel;
        private Button BookCancelButton;
        private FlowLayoutPanel CustomerBookingsFlowLayoutPanel;
    }
}

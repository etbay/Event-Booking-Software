// Evan Bay
// 011894105
// <copyright file="AppManager.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Manages bookables populated by service providers.
    /// </summary>
    public class AppManager
    {
        private AccountController accountController = new ();

        /// <summary>
        /// Initializes a new instance of the <see cref="AppManager"/> class.
        /// </summary>
        /// <param name="numBookables">Number of random bookables of each type to be created randomly.</param>
        public AppManager(int numBookables)
        {
            this.PopulateWithRandomBookables(numBookables);
        }

        /// <summary>
        /// Gets current active account.
        /// </summary>
        public Account? ActiveAccount => this.accountController.CurrentUser;

        /// <summary>
        /// Gets bookables contained in program.
        /// </summary>
        public List<Bookable> Bookables { get; private set; } = new ();

        /// <summary>
        /// Populates bookables with numBookables number of each type of bookable.
        /// </summary>
        /// <param name="numBookables">Number of bookables of each type to create.</param>
        public void PopulateWithRandomBookables(int numBookables)
        {
            for (int i = 0; i < numBookables; i++)
            {
                this.Bookables.Add(new HotelBookable());
                this.Bookables.Add(new RestaurantBookable());
                this.Bookables.Add(new FlightBookable());
            }
        }

        /// <summary>
        /// Attempts to login to specified account using username and password.
        /// </summary>
        /// <param name="username">Username used in login.</param>
        /// <param name="password">Password used in login.</param>
        /// <returns>Whether login was successful.</returns>
        public bool AttemptLogin(string username, string password)
        {
            return this.accountController.Login(username, password);
        }

        /// <summary>
        /// Logs user out of active account.
        /// </summary>
        public void LogoutOfAccount()
        {
            this.accountController.Logout();
        }

        /// <summary>
        /// Attempts to book a bookable for the active account.
        /// </summary>
        /// <param name="bookable">Bookable to be booked.</param>
        /// <returns>Whether booking succeeded.</returns>
        public bool BookForActiveAccount(Bookable bookable)
        {
            CustomerAccount? customer = this.ActiveAccount as CustomerAccount;
            if (customer != null)
            {
                return customer.Book(bookable);
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Attempts to create an account using username and password.
        /// </summary>
        /// <param name="username">Username to create account with.</param>
        /// <param name="password">Password to use for account.</param>
        /// <returns>Whether account creation was successful.</returns>
        public bool AttemptAccountCreation(string username, string password)
        {
            return AccountController.CreateAccount(username, password);
        }
    }
}

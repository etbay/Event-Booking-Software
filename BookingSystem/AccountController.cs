// Evan Bay
// 011894105
// <copyright file="AccountController.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Controls addition, storage, and login/logout functionality for accounts.
    /// </summary>
    public class AccountController
    {
        /// <summary>
        /// Dictionary of username-Account pairs that persists until program termination.
        /// </summary>
        private static Dictionary<string, Account> accounts = new Dictionary<string, Account>();
        private Account? currentUser;

        /// <summary>
        /// Gets or sets current user logged in.
        /// </summary>
        public Account? CurrentUser
        {
            get => this.currentUser;
            set => this.currentUser = value;
        }

        /// <summary>
        /// Creates new account and adds to account dictionary if account does not already exist.
        /// </summary>
        /// <param name="username">Username for account.</param>
        /// <param name="password">Password of account.</param>
        /// <returns>If account creation was successful.</returns>
        public static bool CreateAccount(string username, string password)
        {
            // check validity of entries
            if (string.IsNullOrEmpty(username))
            {
                throw new ArgumentNullException(nameof(username));
            }

            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            // check pre-existance of account
            if (accounts.ContainsKey(username))
            {
                throw new ArgumentException(nameof(username));
            }

            // May replace CreateAccount method with AddAccount for AccountFactory use later on
            accounts.Add(username, new CustomerAccount(username, password));
            return true;
        }

        /// <summary>
        /// Sets current user to specified account.
        /// </summary>
        /// <param name="username">Username for account.</param>
        /// <param name="password">Password for account.</param>
        /// <returns>If login was successful.</returns>
        public bool Login(string username, string password)
        {
            // checks validity of entries
            if (string.IsNullOrEmpty(username))
            {
                throw new ArgumentNullException(nameof(username));
            }

            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException(nameof(password));
            }

            // checks account existance
            if (!accounts.ContainsKey(username))
            {
                throw new KeyNotFoundException(nameof(username));
            }

            // checks password match
            Account accountToLogin = accounts[username];
            if (accountToLogin.Password != password)
            {
                throw new ArgumentException(nameof(password));
            }

            this.currentUser = accountToLogin;
            return true;
        }

        /// <summary>
        /// Sets current user to null.
        /// </summary>
        public void Logout()
        {
            this.currentUser = null;
        }

        /// <summary>
        /// Clears system of all accounts and logs current user out.
        /// </summary>
        public void ResetController()
        {
            accounts.Clear();
            this.currentUser = null;
        }
    }
}

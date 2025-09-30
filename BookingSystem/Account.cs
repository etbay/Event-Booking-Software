// Evan Bay
// 011894105
// <copyright file="Account.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Defines a base class for account login functionality.
    /// </summary>
    public abstract class Account
    {
        protected string? username;
        protected string? password;

        /// <summary>
        /// Gets account username.
        /// </summary>
        public string? Username
        {
            get => this.username;
        }

        /// <summary>
        /// Gets account password.
        /// </summary>
        public string? Password
        {
            get => this.password;
        }
    }
}

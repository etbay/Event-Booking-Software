// Evan Bay
// 011894105
// <copyright file="SearchEngine.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSystem
{
    /// <summary>
    /// Provides functionality for filtering and searching bookables in system.
    /// </summary>
    public static class SearchEngine
    {
        /// <summary>
        /// Emits bookable matching search parameters.
        /// </summary>
        public static event Action<Bookable>? BookableSearchMatched;

        /// <summary>
        /// Searches bookable list for matching dates.
        /// </summary>
        /// <param name="bookables">List of bookables to search.</param>
        /// <param name="date">Date to match.</param>
        public static void SearchDate(List<Bookable> bookables, DateOnly date)
        {
            foreach (Bookable bookable in bookables)
            {
                if (bookable.Date == date)
                {
                    BookableSearchMatched?.Invoke(bookable);
                }
            }
        }

        /// <summary>
        /// Searches bookable list's title and location for containing search.
        /// </summary>
        /// <param name="bookables">List of bookables to search.</param>
        /// <param name="search">Search parameter.</param>
        public static void SearchNameAndLocation(List<Bookable> bookables, string search)
        {
            // split based on spaces
            List<string> searchTerms = search.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

            // find bookables that contain all search terms
            foreach (Bookable bookable in bookables)
            {
                string title = bookable.GetTitle().ToLower();
                string location = bookable.GetLocation().ToLower();

                if (searchTerms.All(term => title.Contains(term) || location.Contains(term)))
                {
                    BookableSearchMatched?.Invoke(bookable);
                }
            }
        }

        /// <summary>
        /// Orders bookable list by price in ascending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by price in ascending order.</returns>
        public static List<Bookable> SortByPriceAscending(List<Bookable> bookables)
        {
            return bookables.OrderBy(b => b.IsDiscounted ? b.DiscountPrice : b.Price).ToList();
        }

        /// <summary>
        /// Orders bookable list by price in descending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by price in descending order.</returns>
        public static List<Bookable> SortByPriceDescending(List<Bookable> bookables)
        {
            return bookables.OrderByDescending(b => b.IsDiscounted ? b.DiscountPrice : b.Price).ToList();
        }

        /// <summary>
        /// Orders bookable list by discount in ascending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by discount in ascending order.</returns>
        public static List<Bookable> SortByDiscountAscending(List<Bookable> bookables)
        {
            return bookables.OrderByDescending(b => b.IsDiscounted).ThenBy(b => b.DiscountPrice).ToList();
        }

        /// <summary>
        /// Orders bookable list by discount in descending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by discount in descending order.</returns>
        public static List<Bookable> SortByDiscountDescending(List<Bookable> bookables)
        {
            return bookables.OrderByDescending(b => b.IsDiscounted).ThenByDescending(b => b.DiscountPrice).ToList();
        }

        /// <summary>
        /// Orders bookable list by date in ascending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by date in ascending order.</returns>
        public static List<Bookable> SortByDateAscending(List<Bookable> bookables)
        {
            return bookables.OrderBy(b => b.Date).ToList();
        }

        /// <summary>
        /// Orders bookable list by date in descending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by date in descending order.</returns>
        public static List<Bookable> SortByDateDescending(List<Bookable> bookables)
        {
            return bookables.OrderByDescending(b => b.Date).ToList();
        }

        /// <summary>
        /// Orders bookable list by remaining capacity in ascending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by remaining capacity in ascending order.</returns>
        public static List<Bookable> SortByRemainingCapacityAscending(List<Bookable> bookables)
        {
            return bookables.OrderBy(b => b.MaxCapacity - b.CurrentCapacity).ToList();
        }

        /// <summary>
        /// Orders bookable list by remaining capacity in descending order.
        /// </summary>
        /// <param name="bookables">Bookable list to sort.</param>
        /// <returns>Bookable list sorted by remaining capacity in descending order.</returns>
        public static List<Bookable> SortByRemainingCapacityDescending(List<Bookable> bookables)
        {
            return bookables.OrderByDescending(b => b.MaxCapacity - b.CurrentCapacity).ToList();
        }
    }
}

using BookingSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingSystemTests
{
    internal class SearchEngineTests
    {
        private List<Bookable> bookables;

        [SetUp]
        public void SetUp()
        {
            this.bookables = new List<Bookable>
        {
            new HotelBookable("Marriott", "Portland, Oregon", 5, 3.5, DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(3)), 50.0, false, 50, 10),
            new HotelBookable("Radisson", "Dallas, Texas", 3, 4.5, DateOnly.FromDateTime(DateTime.Today.AddDays(2)), DateOnly.FromDateTime(DateTime.Today.AddDays(3)), 50.0, true, 50, 10),
            new HotelBookable("Best Western", "Portland, Oregon", 4, 3.9, DateOnly.FromDateTime(DateTime.Today.AddDays(1)), DateOnly.FromDateTime(DateTime.Today.AddDays(3)), 50.0, true, 50, 10),

            new FlightBookable("Alaska Airlines", "Portland, Maine", "New Orleans, Louisiana", DateOnly.FromDateTime(DateTime.Today.AddDays(5)), 200, true, 200, 40),
            new FlightBookable("American Airlines", "Nashville, Tennessee", "Charleston, West Virginia", DateOnly.FromDateTime(DateTime.Today.AddDays(4)), 600, true, 100, 10),
            new FlightBookable("Delta Air Lines", "Charleston, West Virginia", "Jackson, Wyoming", DateOnly.FromDateTime(DateTime.Today.AddDays(1)), 400, false, 250, 100),

            new RestaurantBookable("Red Lobster", "Jackson, Wyoming", 3, 4.5, "Seafood", DateOnly.FromDateTime(DateTime.Today.AddDays(6)), 10, true, 30, 5),
            new RestaurantBookable("Cracker Barrel", "Denver, Colorado", 4, 3.5, "Southern", DateOnly.FromDateTime(DateTime.Today.AddDays(8)), 5, true, 30, 25),
            new RestaurantBookable("Cheesecake Factory", "Los Angeles, California", 5, 5, "American", DateOnly.FromDateTime(DateTime.Today.AddDays(2)), 50, true, 30, 29),
        };
        }

        private List<Bookable> CaptureMatches(Action searchAction)
        {
            List<Bookable> matches = new ();
            Action<Bookable> handler = b => matches.Add(b);
            SearchEngine.BookableSearchMatched += handler;
            searchAction();
            SearchEngine.BookableSearchMatched -= handler;
            return matches;
        }

        [Test]
        public void TestLocationSearch()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "Portland"));
            Assert.That(matches.Count, Is.EqualTo(3));
        }

        [Test]
        public void TestLocationSearchEdge()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "Z"));
            Assert.That(matches.Count, Is.EqualTo(0));
        }

        [Test]
        public void TestAirlineSearch()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "American Airlines"));
            Assert.That(matches.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestHotelSearch()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "Marriott"));
            Assert.That(matches.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestRestaurantSearch()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "Cheesecake Factory"));
            Assert.That(matches.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestAirlineSearchEdge()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "Spirit Airlines"));
            Assert.That(matches.Count, Is.EqualTo(0));
        }

        [Test]
        public void TestHotelSearchEdge()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "Pacific Hotel"));
            Assert.That(matches.Count, Is.EqualTo(0));
        }

        [Test]
        public void TestRestaurantSearchEdge()
        {
            List<Bookable> matches = CaptureMatches(() => SearchEngine.SearchNameAndLocation(bookables, "McDonalds"));
            Assert.That(matches.Count, Is.EqualTo(0));
        }

        [Test]
        public void TestPriceSortAscending()
        {
            List<Bookable> list = SearchEngine.SortByPriceAscending(bookables);
            Assert.That(list[0].GetTitle(), Is.EqualTo("Cracker Barrel Southern"));
        }

        [Test]
        public void TestPriceSortDescending()
        {
            List<Bookable> list = SearchEngine.SortByPriceDescending(bookables);
            Assert.That(list[0].GetTitle(), Is.EqualTo("American Airlines"));
        }

        [Test]
        public void TestDateSortAscending()
        {
            List<Bookable> list = SearchEngine.SortByDateAscending(bookables);
            Assert.That(list[0].GetTitle(), Is.EqualTo("Marriott"));
        }

        [Test]
        public void TestDateSortDescending()
        {
            List<Bookable> list = SearchEngine.SortByDateDescending(bookables);
            Assert.That(list[0].GetTitle(), Is.EqualTo("Cracker Barrel Southern"));
        }

        [Test]
        public void TestRemainingCapacitySortAscending()
        {
            List<Bookable> list = SearchEngine.SortByRemainingCapacityAscending(bookables);
            Assert.That(list[0].GetTitle(), Is.EqualTo("Cheesecake Factory American"));
        }

        [Test]
        public void TestRemainingCapacitySortDescending()
        {
            List<Bookable> list = SearchEngine.SortByRemainingCapacityDescending(bookables);
            Assert.That(list[0].GetTitle(), Is.EqualTo("Alaska Airlines"));
        }
    }
}

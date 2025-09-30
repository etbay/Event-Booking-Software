namespace BookingTests
{
    using BookingSystem;

    public class AccountTests
    {
        private AccountController accountController;

        [SetUp]
        public void Setup()
        {
            accountController = new AccountController();
            accountController.ResetController();
        }

        [Test]
        public void TestGuestAccount()
        {
            Assert.That(accountController.CurrentUser, Is.EqualTo(null));
        }

        [Test]
        public void TestCreatingAccount()
        {
            Assert.That(AccountController.CreateAccount("username", "password"), Is.EqualTo(true));
        }

        [Test]
        public void TestCreateAndLoginToAccount()
        {
            Assert.That(AccountController.CreateAccount("username", "password"), Is.EqualTo(true));
            Assert.That(accountController.Login("username", "password"), Is.EqualTo(true));
            Assert.That(accountController.CurrentUser.Username, Is.EqualTo("username"));
        }

        [Test]
        public void TestLoginWrongPassword()
        {
            Assert.That(AccountController.CreateAccount("username", "password"), Is.EqualTo(true));
            Assert.Throws<ArgumentException>(() => accountController.Login("username", "passworD"));
        }

        [Test]
        public void TestCreatingDuplicateAccount()
        {
            Assert.That(AccountController.CreateAccount("username", "password"), Is.EqualTo(true));
            Assert.Throws<ArgumentException>(() => AccountController.CreateAccount("username", "password"));
        }

        [Test]
        public void TestLoginToNonExistantAccount()
        {
            Assert.Throws<KeyNotFoundException>(() => accountController.Login("username", "password"));
            Assert.That(accountController.CurrentUser, Is.EqualTo(null));
        }

        [Test]
        public void TestLogout()
        {
            AccountController.CreateAccount("username", "password");
            accountController.Login("username", "password");
            accountController.Logout();
            Assert.That(accountController.CurrentUser, Is.EqualTo(null));
        }

        [Test]
        public void TestLoginToOtherAccount()
        {
            AccountController.CreateAccount("user1", "pass1");
            AccountController.CreateAccount("user2", "pass2");

            Assert.That(accountController.Login("user2", "pass2"), Is.EqualTo(true));
            Assert.That(accountController.CurrentUser.Username, Is.EqualTo("user2"));

            Assert.That(accountController.Login("user1", "pass1"), Is.EqualTo(true));
            Assert.That(accountController.CurrentUser.Username, Is.EqualTo("user1"));
        }
    }
}
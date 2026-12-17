namespace WalletChecks;

[TestClass]
[DoNotParallelize]
public class AccountChecks
{
    private BankAccount _wallet = null!;

    [TestInitialize]
    public void OpenWallet()
    {
        _wallet = new global::BankAccount(2400, 640f);
    }

    [TestCleanup]
    public void CloseWallet()
    {
        _wallet = null!;
    }

    [TestMethod]
    public void Credit_AddsIncomingSumToBalance()
    {
        _wallet.Deposit(85f);

        Assert.AreEqual(725f, _wallet.Balance);
    }

    [DataTestMethod]
    [DataRow(15f, 655f)]
    [DataRow(90f, 730f)]
    [DataRow(5f, 645f)]
    public void Credit_SeveralIncomingSums_LandOnExpectedBalance(float incoming, float expected)
    {
        _wallet.Deposit(incoming);

        Assert.AreEqual(expected, _wallet.Balance);
    }

    [TestMethod]
    public void Debit_TakesSumOffBalance()
    {
        _wallet.Withdraw(140f);

        Assert.AreEqual(500f, _wallet.Balance);
    }

    [TestMethod]
    public void Debit_WhenSumExceedsBalance_RaisesInvalidOperation()
    {
        Assert.ThrowsException<InvalidOperationException>(() => _wallet.Withdraw(900f));
    }

    [TestMethod]
    public void FreshWallet_IsMarkedActive()
    {
        Assert.IsTrue(_wallet.IsActive);
    }

    [TestMethod]
    public void Search_MissingNumber_ReturnsNull()
    {
        var found = BankAccount.FindAccount(66000);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void Search_KnownNumber_ReturnsThatSameObject()
    {
        var opened = new BankAccount(9021, 210f);

        var found = BankAccount.FindAccount(9021);

        Assert.AreSame(opened, found);
    }

    [TestMethod]
    public void Search_KnownNumber_YieldsBankAccount()
    {
        _ = new BankAccount(9022, 48f);

        var found = BankAccount.FindAccount(9022);

        Assert.IsInstanceOfType(found, typeof(BankAccount));
    }
}

namespace Bank.Repos
{
    public class AccountRepository : IAccountRepository
    {
        public AccountRepository() { }

        public string GetBalance(string AccountNumber)
        {
            if (AccountNumber == "HDFCBank12345")
            {
                return "User is having 10000 rupees balance";
            }
            else
            {
                return "User don't have an account";
            }
        }


        public string Deposit(string amount) {
            return $"User Deposit the {amount}. Success.....";
        }
    }
}

namespace Bank.Repos
{
    public class AccountRepository
    {
        public string GetBalance(string AccountNumber)
        {
            if (AccountNumber == "HDFCBank12345")
            {
                return "You are having 10000 rupees balance";
            }
            else
            {
                return "You don't have an account";
            }
        }
    }
}

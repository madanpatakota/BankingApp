using Bank.Services;

namespace Bank.Controllers
{
    public class AccountController
    {

        IAccountService accountService;
        public AccountController()
        {
            accountService = new AccountService(); // Agaain problem here as Tightly couple system. 
        }

        public string GetBalance(string AccoutNum)
        {
            //AccountService accountService = new AccountService();
            string msg = accountService.GetBalance(AccoutNum);
            return msg;
        }

    }
}

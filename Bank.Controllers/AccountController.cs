using Bank.Services;

namespace Bank.Controllers
{
    public class AccountController
    {

        IAccountService _accountService;
        public AccountController(IAccountService accservice)
        {
            _accountService = accservice; // Agaain problem here as Tightly couple system. 
        }

        public string GetBalance(string AccoutNum)
        {
            //AccountService accountService = new AccountService();
            string msg = _accountService.GetBalance(AccoutNum);
            return msg;
        }

    }
}

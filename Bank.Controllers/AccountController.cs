using Bank.Services;

namespace Bank.Controllers
{
    public class AccountController
    {

        IAccountService _accountService;
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }
 
        public string GetBalance(string AccoutNum)
        {
            //AccountService accountService = new AccountService();
            string msg =  this._accountService.GetBalance(AccoutNum);
            return msg;
        }

    }
}

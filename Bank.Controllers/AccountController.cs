using Bank.Services;

namespace Bank.Controllers
{
    public class AccountController
    {
 
        public string GetBalance(string AccoutNum)
        {
            AccountService accountService = new AccountService();
            string msg =  accountService.GetBalance(AccoutNum);
            return msg;
        }

    }
}

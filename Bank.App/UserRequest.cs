using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank.Controllers;
using Bank.Repos;
using Bank.Services;

namespace Bank.App
{
    internal class UserRequest
    {
        static void Main(string[] args)
        {

          

            IAccountRepository accountRepository = new AccountRepository();

            IAccountService accountService = new AccountService(accountRepository);

            AccountController accountController = new AccountController(accountService);




            //string msg = accountController.GetBalance("HDFCBank12345");
            Console.WriteLine("");

        }
    }
}

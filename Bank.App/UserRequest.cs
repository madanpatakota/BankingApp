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


            //Here this is the manual DI version,
            // Step 1: Manually creating Repository object
            // Here we are creating the object directly using concrete class
            IAccountRepository accountRepository = new AccountRepository();

            // Step 2: Passing repository into service (manual dependency injection)
            // Service depends on repository, so we are injecting it manually
            IAccountService accountService = new AccountService(accountRepository);


            // Step 3: Passing service into controller (manual dependency injection)
            // Controller depends on service, so we are injecting it manually
            AccountController accountController = new AccountController(accountService);



            // Step 4: Calling controller method (user request simulation)
            string msg = accountController.GetBalance("HDFCBank12345");
            Console.WriteLine(msg);

        }
    }
}

using System;
using Bank.Controllers;
using Bank.Services;

namespace Bank.App
{
    internal class UserRequest
    {
        static void Main(string[] args)
        {


            IAccountService accountService = new AccountService();
           
            AccountController accountController = new AccountController(accountService);
            string balance = accountController.GetBalance("HDFCBank12345");
            Console.WriteLine(balance);

        }
    }
}

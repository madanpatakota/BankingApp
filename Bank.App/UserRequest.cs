using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank.Controllers;
using Bank.Services;

namespace Bank.App
{
    internal class UserRequest
    {
        static void Main(string[] args)
        {

           
            AccountController accountController = new AccountController();
            string balance = accountController.GetBalance("HDFCBank12345");
            Console.WriteLine(balance);

        }
    }
}

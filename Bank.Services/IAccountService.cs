using Bank.Repos;
using System;

namespace Bank.Services
{
    // //Write the some business 
    public interface IAccountService
    {

        string GetBalance(string AccountNum);
        
    }
}

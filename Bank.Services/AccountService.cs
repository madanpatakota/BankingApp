using Bank.Repos;
using System;

namespace Bank.Services
{
    // //Write the some business 
    public class AccountService
    {
        public string GetBalance(string AccountNum)
        {
            AccountRepository accountRepository = new AccountRepository();
            return accountRepository.GetBalance(AccountNum);
        }

    }
}

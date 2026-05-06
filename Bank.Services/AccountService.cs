using Bank.Repos;
using System;

namespace Bank.Services
{
    // //Write the some business 
    public class AccountService
    {

        AccountRepository accountRepository;
        public AccountService()
        {
            accountRepository = new AccountRepository(); // Agaain problem here as Tightly couple system. 
        }

        public string GetBalance(string AccountNum)
        {
            //AccountRepository accountRepository = new AccountRepository();
            return accountRepository.GetBalance(AccountNum);
        }


        public void Deposit(string amount)
        {
            //AccountRepository accountRepository = new AccountRepository();
            accountRepository.Deposit(amount);
        }
    }
}

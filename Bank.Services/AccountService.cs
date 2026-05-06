using Bank.Repos;
using System;

namespace Bank.Services
{
    // //Write the some business 
    public class AccountService : IAccountService
    {

        AccountRepository _accountRepository;
       
        public AccountService() { 
          _accountRepository = new AccountRepository();
        }

        public string GetBalance(string AccountNum)
        {
            //_accountRepository  = new AccountRepository();
            return this._accountRepository.GetBalance(AccountNum);
        }

       
        public void Deposit(string amount)
        {
            //_accountRepository  = new AccountRepository(); 
            this._accountRepository.Deposit(amount);
        }
    }
}

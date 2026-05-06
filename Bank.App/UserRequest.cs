using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank.Controllers;
using Bank.Repos;
using Bank.Services;
using Microsoft.Extensions.DependencyInjection;
//using Microsoft.

namespace Bank.App
{
    internal class UserRequest
    {
        static void Main(string[] args)
        {

            // Step 1: Create a Service Collection (DI container)
            // This is used to register all dependencies (services, repositories, etc.)
            IServiceCollection services = new ServiceCollection();


            // Step 2: Register AccountService with its interface
            // Whenever IAccountService is requested, AccountService object will be created
            services.AddTransient<IAccountService, AccountService>();


            // Step 3: Register AccountRepository with its interface
            // Whenever IAccountRepository is requested, AccountRepository object will be created
            services.AddTransient<IAccountRepository, AccountRepository>();


            // Step 4: Build the Service Provider
            // This converts registered services into a container that can create objects
            IServiceProvider serviceProvider = services.BuildServiceProvider();


            // Step 5: Get AccountService instance from DI container
            // DI container automatically creates AccountService and injects dependencies
            IAccountService accountService = serviceProvider.GetService<IAccountService>();


            // Step 6: Get AccountRepository instance from DI container
            // Object is created only when requested (lazy creation)
            IAccountRepository accountRepository = serviceProvider.GetService<IAccountRepository>();



            // ------------------ Manual DI (Old Approach) ------------------

            // Manually creating repository object
            //IAccountRepository accountRepository = new AccountRepository();

            // Manually passing dependency to service
            //IAccountService accountService = new AccountService(accountRepository);


            // --------------------------------------------------------------


            // Step 7: Inject service into controller manually
            // Controller depends on service, so passing service object
            AccountController accountController = new AccountController(accountService);


            // Step 8: Call controller method (simulate user request)
            // Controller → Service → Repository → Data flow happens here
            string msg = accountController.GetBalance("HDFCBank12345");


            // Step 9: Print result to console
            Console.WriteLine(msg);

        }
    }
}

using BankWebAPI.Data;
using BankWebAPI.Data.Entities;
using BankWebAPI.Models.DTO;
using BankWebAPI.Services;

namespace BankWebAPI.Services
{
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;

        public AccountService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Account> GetAccounts()
        {
            return _context.Accounts.ToList();
        }

        public Account? GetAccountById(int accountId)
        {
            return _context.Accounts.FirstOrDefault(a => a.Id == accountId);
        }

        public Account CreateAccount(AccountDto accountDto)
        {
            var account = new Account
            {
                UserId = accountDto.UserId,
                Balance = 0
            };

            _context.Accounts.Add(account);
            _context.SaveChanges();

            return account;
        }

        public void UpdateAccount(Account account)
        {
            _context.Accounts.Update(account);
            _context.SaveChanges();
        }

        public bool DeleteAccount(int accountId)
        {
            var account = GetAccountById(accountId);
            if (account == null) return false;

            DeleteAccount(account);
            return true;
        }

        public void DeleteAccount(Account account)
        {
            _context.Accounts.Remove(account);
            _context.SaveChanges();
        }
    }
}
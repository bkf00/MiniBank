using MiniBank.Models;
using MiniBank.Models.Interfaces;
using System.Globalization;


namespace MiniBank.Services
{
    public class AccountRegistry
    {
        private readonly List<BankAccount> _accounts = new();
        private int _nextId = 1;

        private int ReadAccountId(string prompt)
        {
            Console.Write(prompt);
            if (!int.TryParse(Console.ReadLine(), out var id) || id <= 0)
                throw new ArgumentException("Invalid account id.");
            return id;
        }

        private decimal ReadPositiveAmount(string prompt)
        {
            Console.Write(prompt);
            if (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out var amt) || amt <= 0m)
                throw new ArgumentException("Amount must be > 0.");
            return amt;
        }

        private BankAccount? Find(int id) => _accounts.Find(a => a.Id == id);

        private string ReadAccountType()
        {
            Console.Write("Type (Checking/Savings/Loan): ");
            var input = Console.ReadLine()?.Trim().ToLower();

            if (input == "checking" || input == "savings" || input == "loan")
                return input;

            throw new ArgumentException("Invalid type.");
        }

        public void CreateAccount()
        {
            string type = "";
            try
            {
                Console.WriteLine("=== CREATE ACCOUNT ===");
                type = ReadAccountType();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return;
            }


            Console.Write("Owner: ");
            var owner = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(owner))
            {
                Console.WriteLine("Owner required.");
                return;
            }

            Console.Write("Opening amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount.");
                return;
            }

            try
            {
                BankAccount account = type switch
                {
                    "checking" => new CheckingAccount(_nextId, owner, amount),
                    "savings" => new SavingsAccount(_nextId, owner, amount),
                    "loan" => new LoanAccount(_nextId, owner, amount),
                    _ => throw new ArgumentException("Invalid type.")
                };

                _accounts.Add(account);
                Console.WriteLine($"Created #{account.Id} {account.GetType().Name} for {owner} with BAL {account.Balance:C}");
                _nextId++;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        public void ListAccounts()
        {
            if (_accounts.Count == 0)
            {
                Console.WriteLine("No accounts.");
                return;
            }

            foreach (var a in _accounts)
                Console.WriteLine($"#{a.Id} | {a.Owner} | {a.GetType().Name} | {a.Balance.ToString("C")}");
        }
        public void Deposit()
        {
            try
            {
                var id = ReadAccountId("Account id: ");
                var a = Find(id) ?? throw new ArgumentException("Account not found.");
                var amount = ReadPositiveAmount("Amount: ");
                a.Deposit(amount);
                Console.WriteLine($"OK. New BAL {a.Balance.ToString("C")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Withdraw()
        {
            try
            {
                var id = ReadAccountId("Account id: ");
                var a = Find(id) ?? throw new ArgumentException("Account not found.");
                var amount = ReadPositiveAmount("Amount: ");

                if (!a.Withdraw(amount, out var error))
                {
                    Console.WriteLine(error ?? "Withdraw failed.");
                    return;
                }

                Console.WriteLine($"OK. New BAL {a.Balance.ToString("C")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ViewStatement()
        {
            try
            {
                var id = ReadAccountId("Account id: ");
                var a = Find(id) ?? throw new ArgumentException("Account not found.");
                a.PrintStatement();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void RunMonthEnd()
        {
            int lookedAt = 0;

            foreach (var a in _accounts)
            {
                if (a is IInterestBearing ib)
                {
                    ib.ApplyMonthlyInterest();
                    lookedAt++;
                }
            }

            Console.WriteLine(lookedAt > 0
                ? $"Month-end checked {lookedAt} account(s)."
                : "No interest-bearing accounts.");
        }
        public void Transfer()
        {
            try
            {
                var fromId = ReadValidAccountId("From account id: ");
                var from = GetAccountOrThrow(fromId);

                var toId = ReadValidAccountId("To account id: ");
                var to = GetAccountOrThrow(toId);

                if (fromId == toId)
                {
                    Console.WriteLine("Source and destination must differ.");
                    return;
                }

                Console.Write("Amount: ");
                if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0m)
                {
                    Console.WriteLine("Amount must be > 0.");
                    return;
                }

                if (!from.Withdraw(amount, out var error))
                {
                    Console.WriteLine(error ?? "Transfer failed.");
                    return;
                }

                to.Deposit(amount);
                Console.WriteLine($"Transferred {amount} from #{from.Id} to #{to.Id}.");
                Console.WriteLine($"Source BAL: {from.Balance} | Dest BAL: {to.Balance}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private int ReadValidAccountId(string prompt)
        {
            Console.Write(prompt);
            if (!int.TryParse(Console.ReadLine(), out var id) || id <= 0)
                throw new ArgumentException("Invalid id.");
            return id;
        }

        private BankAccount GetAccountOrThrow(int id)
        {
            var acc = _accounts.Find(a => a.Id == id);
            return acc ?? throw new ArgumentException("Account not found.");
        }
    }

}

namespace MiniBank.Models.Interfaces
{
    public interface ITransactable
    {
        public void Deposit(decimal amount);

        public bool Withdraw(decimal amount, out string? error);
    }
}

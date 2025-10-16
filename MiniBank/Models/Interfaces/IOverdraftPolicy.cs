namespace MiniBank.Models.Interfaces
{
    public interface IOverdraftPolicy
    {
        decimal OverdraftLimit { get; }
    }
}

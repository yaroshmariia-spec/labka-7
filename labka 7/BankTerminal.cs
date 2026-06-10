namespace labka_7;

public class BankTerminal
{
    public Action<int>? OnMoneyWithdraw;

    public event Action<int>? OnMoneyWithdrawEvent;

    public void Withdraw(int amount)
    {
        OnMoneyWithdraw?.Invoke(amount);
        OnMoneyWithdrawEvent?.Invoke(amount);
    }
}

using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField, Min(0)] private int balance = 100;

    public int Balance => balance;

    // New balance and the amount received.
    public event Action<int, int> BalanceChanged;

    public bool TryAddMoney(int amount)
    {
        if (amount <= 0 || balance > int.MaxValue - amount)
        {
            return false;
        }

        balance += amount;
        BalanceChanged?.Invoke(balance, amount);
        return true;
    }
    public bool TrySpendMoney(int amount)
    {
        if (amount <= 0 || amount > balance)
        {
            return false;
        }

        balance -= amount;
        BalanceChanged?.Invoke(balance, -amount);
        return true;
    }
}
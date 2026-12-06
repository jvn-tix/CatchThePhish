using System;
using UnityEngine;

public class EconomyAndExpensesManager : MonoBehaviour
{
    [Header("Wallet & Rates")]
    public int money = 150;
    public int baseSalaryPerDay = 100;
    public int bonusPerCorrect = 10;
    public int penaltyPerIncorrect = 20;

    [Header("Daily Expenses")]
    public int foodExpense = 15;
    public int transportExpense = 20;
    public int consecutiveUnpaidDays { get; private set; }

    private int bonusEarnedToday;
    private int penaltyIncurredToday;

    public event Action OnTwoConsecutiveUnpaidDays;

    public void ResetDailyModifiers()
    {
        bonusEarnedToday = 0;
        penaltyIncurredToday = 0;
    }

    public void RecordDecisionOutcome(bool isCorrect)
    {
        if (isCorrect) bonusEarnedToday += bonusPerCorrect;
        else penaltyIncurredToday += penaltyPerIncorrect;
    }

    public int GetNetIncomeToday()
    {
        return baseSalaryPerDay + bonusEarnedToday - penaltyIncurredToday;
    }

    public int GetTotalExpensesToday()
    {
        return foodExpense + transportExpense;
    }

    public void ReceivePaycheck()
    {
        money += GetNetIncomeToday();
    }

    public bool TryPayExpenses()
    {
        int totalExpense = GetTotalExpensesToday();
        if (money >= totalExpense)
        {
            money -= totalExpense;
            consecutiveUnpaidDays = 0;
            return true;
        }

        consecutiveUnpaidDays++;
        if (consecutiveUnpaidDays >= 2)
        {
            OnTwoConsecutiveUnpaidDays?.Invoke();
        }
        return false;
    }

    public void ResetEconomyForNewRun(int startingMoney = 150)
    {
        money = startingMoney;
        consecutiveUnpaidDays = 0;
        ResetDailyModifiers();
    }
}
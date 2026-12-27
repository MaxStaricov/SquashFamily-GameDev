using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static Action onMoneyChanged;
    private int initBalance = 20;

    private void Awake()
    {
        money = initBalance;
    }

    private static int money;
    public static int getBalance()
    {
        return money;
    }

    public static void increaseBalance(int addMoney)
    {
        money += addMoney;
        onMoneyChanged?.Invoke();
    }

    public static void decreasBalance(int subMoney) 
    {
        money -= subMoney;
        onMoneyChanged?.Invoke();
    }

    public static string provideTransaction(ProductDescription product)
    {

        if(money >= product.price)
        {
            bool doesFridgeHasPlace = FridgeManager.setFoodInFridge(product.typeOfFood);
            if (doesFridgeHasPlace)
            {
                money -= product.price;
                onMoneyChanged?.Invoke();
                return "������, ��������";
            }
            else
            {
                return "� ������������ ��� �����";
            }
        }
        else
        {
            return "������������ �������";
        }
    }
}

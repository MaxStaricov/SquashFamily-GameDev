using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyButton : MonoBehaviour
{

    private FoodList typeOfFood;
    private Button buyButton;
    private int price;
    public ShopStatusPanelController statusPanelController;

    void Start()
    {
        buyButton = GetComponent<Button>();
        buyButton.onClick.AddListener(processTransaction);
    }


    private void processTransaction()
    {
        string popupText = MoneyManager.provideTransaction(price, typeOfFood);
        statusPanelController.ShowStatusPanel(popupText);
    }


}

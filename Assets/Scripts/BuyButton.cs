using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyButton : MonoBehaviour
{

    private FoodList typeOfFood;
    private Button buyButton;
    private int price;
    private ProductDescription product;
    public ShopStatusPanelController statusPanelController;

    void Start()
    {
        product = new ProductDescription(price, typeOfFood);
        buyButton = GetComponent<Button>();
        buyButton.onClick.AddListener(processTransaction);
    }


    private void processTransaction()
    {
        string popupText = MoneyManager.provideTransaction(product);
        statusPanelController.ShowStatusPanel(popupText);
    }


}

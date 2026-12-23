public class ProductDescription
{
    public int price { get; }
    public FoodList typeOfFood { get; }

    public ProductDescription(int price, FoodList typeOfFood)
    {
        this.price = price;
        this.typeOfFood = typeOfFood;
    }
}

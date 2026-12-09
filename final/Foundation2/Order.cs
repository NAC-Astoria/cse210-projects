public class Order
{
    private List<Product> _products = new List<Product>();
    private Customer _customer;
    
    public Order (Customer customer, List<Product> products)
    {
        _customer = customer;
        _products = products;
    }
    public double CalculateTotal()
    {
        double total = 0;
        foreach (Product product in _products)
        {
            double cost = product.CalculateTotalPrice();
            total += cost;
        }

        bool shippingCost = _customer.LivesInUsa();
        if (shippingCost == true)
        {
            total += 5;
        }
        else
        {
            total += 35;
        }    
        return total;
    }
    public string GetPackingLabel()
    {   
        string packingLabel = "";
        foreach (Product product in _products)
        {
            string productName = product.GetProductName();
            int productId = product.GetProductId();
            packingLabel += $"{productId} - {productName}\n";
        }
            return packingLabel;
    }
    public string GetShippingLabel()
    {
        string customerName = _customer.GetCustomerName();
        string addressInfo = _customer.GetAddress().GetFullAddress();
        return $"{customerName} \n{addressInfo}";
    }
}
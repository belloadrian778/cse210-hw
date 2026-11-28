using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address(
            "123 Main Street", "American Fork", "Utah", "USA");

        Customer customer1 = new Customer("John Smith", address1);

        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Keyboard", "P001", 49.99m, 2));
        order1.AddProduct(new Product("Mouse", "P002", 24.99m, 1));
        order1.AddProduct(new Product("Monitor", "P003", 199.99m, 1));

        Address address2 = new Address(
            "456 Central Avenue", "Curitiba", "Parana", "Brazil");

        Customer customer2 = new Customer("Carlos Silva", address2);

        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Headphones", "P004", 79.99m, 2));
        order2.AddProduct(new Product("Webcam", "P005", 59.99m, 1));

        Console.WriteLine("========== ORDER 1 ==========");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():F2}");

        Console.WriteLine();

        Console.WriteLine("========== ORDER 2 ==========");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():F2}");
    }
}
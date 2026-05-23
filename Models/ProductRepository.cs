namespace Product.Models
{
    public static  class ProductRepository
    {
       public static List<Product> products = new List<Product>()
        {
            new Product() 
            { 
                Id = 1, ProductName = "Laptop",
                Description = "ASUS Core i5 Laptop",
                Image = "Laptop.jpg" 
            },
            new Product() 
            {   
                Id = 2,
                ProductName="Iphone",
                Description = "IPhone 11 Pro max", 
                Image = "Iphone.jpg"
            },
            new Product()
            { 
                Id = 3,
                ProductName = "HeadPhones", 
                Description = "WireLess HeadPhones", 
                Image = "HeadPhones.jpg"
            },
            new Product()
            {
                Id = 4,
                ProductName = "Smart Watch",
                Description = "Apple Smart Watch",
                Image = "SmartWatch.jpg"
            },
            new Product()
            {
                Id = 5,
                ProductName = "Tablet",
                Description = "Samsung Galaxy Tab S7",
                Image = "Tablet.jpg"
            },
            new Product()
            {
                Id = 6,
                ProductName = "Camera",
                Description = "Canon EOS 5D Mark IV",
                Image = "Camera.jpg"
            },
            new Product()
            {
                Id = 7,
                ProductName = "Gaming Console",
                Description = "PlayStation 5",
                Image = "PlayStation.jpg"
            },
            new Product()
            {
                Id = 8,
                ProductName = "Smart TV",
                Description = "LG OLED TV",
                Image = "SmartTV.jpg"
            }


        };

    }
}

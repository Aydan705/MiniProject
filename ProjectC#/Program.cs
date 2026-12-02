
using Domain.Entities;
using ProjectC_.Controllers;
using Service.Helpers.Enums;

CategoryController categoryController = new CategoryController();
ProductController productController = new ProductController();
while (true)
{
    GetMenu();
    Console.WriteLine("Please select an option : ");
    int option = int.Parse(Console.ReadLine());
    switch (option)
    {
        case (int)Operation.CategoryCreate://1
            categoryController.Create();
            break;
        case (int)Operation.CategoryDelete://2
            categoryController.Delete(null);
            break;
        case (int)Operation.CategoryGetAll://3
            var categories = categoryController.GetAll();
            foreach (var category in categories)
            {
                Console.WriteLine($"Id: {category.Id}, Name: {category.Name}");
            }
            break;
        case (int)Operation.ProductCreate://6
            productController.Create();
            break;

        case (int)Operation.ProductDelete://7
            productController.Delete(null);
            break;
        case (int)Operation.ProductGetAll://8
            var products = productController.GetAll();
            foreach (var product in products)
            {
                Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Price: {product.Price}, CategoryId: {product.CategoryId}");
            }
            break;

        case 16:
            Console.WriteLine("Exiting the application.");
            return;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }
}


static void GetMenu()
{
    Console.WriteLine("Please select an option:");
    Console.WriteLine("1. Create Category");
    Console.WriteLine("2. Delete Category");
    Console.WriteLine("3. Get All Categories");    
    Console.WriteLine("6. Create Product");
    Console.WriteLine("7. Delete Product");
    Console.WriteLine("8. Get All Product");
    Console.WriteLine("16. Exit");
}


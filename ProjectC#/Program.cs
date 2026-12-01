
using Domain.Entities;
using ProjectC_.Controllers;
using Service.Helpers.Enums;

CategoryController categoryController = new CategoryController();
while (true)
{
    GetMenu();
    Console.WriteLine("Please select an option : ");
    int option = int.Parse(Console.ReadLine());
    switch(option)
    {
        case (int)Operation.CategoryCreate:
            categoryController.Create();
            break;
        case (int)Operation.CategoryDelete:
            categoryController.Delete(null);
            break;
        case (int)Operation.CategoryGetAll:
            var categories = categoryController.GetAll();
            foreach (var category in categories)
            {
                Console.WriteLine($"Id: {category.Id}, Name: {category.Name}");
            }
            break;
        case 4:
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
    Console.WriteLine("4. Exit");
}

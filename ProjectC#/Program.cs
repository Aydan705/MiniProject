using ProjectC_.Controllers;
using Service.Helpers.Enums;
using Service.Services;

var categoryService = new CategoryService();
var productService = new ProductService();
var categoryController = new CategoryController(categoryService, productService);
var productController = new ProductController(categoryService, productService);
while (true)
{
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
    GetMainMenu();
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.Write("Please select an option: ");
    var mainInput = Console.ReadLine();
    if (mainInput is null)
    {
        return;
    }
    if (!int.TryParse(mainInput, out int mainOption))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Please enter a valid number.");
        continue;
    }
    if (mainOption < 1 || mainOption > 3)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Please select an option from 1 to 3.");
        continue;
    }

    if (mainOption == 3)
    {
        break;
    }

    switch (mainOption) 
    { 
        case 1:
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
                GetCategoryMenu();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("Please select an option: ");
                var input = Console.ReadLine();
                if (input is null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Input cannot be null.");
                    break;
                }
                if (!int.TryParse(input.Trim(), out int categoryOption))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }
                if (categoryOption < 1 || categoryOption > 8)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please select an option from 1 to 8.");
                    continue;
                }
                if (categoryOption == 8)
                {
                    break;
                }
                switch (categoryOption)
                {
                    case (int)CategoryOperations.Create:
                        categoryController.Create();
                        break;
                    case (int)CategoryOperations.Delete:
                        categoryController.Delete();
                        break;
                    case (int)CategoryOperations.GetAll:
                        var categories = categoryController.GetAll();
                        foreach (var category in categories)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {category.Id}, Name: {category.Name}, Created Time: {category.CreatedTime}");
                        }
                        break;
                    case (int)CategoryOperations.GetById:
                        var foundCategory = categoryController.GetById();
                        if (foundCategory is not null)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {foundCategory.Id}, Name: {foundCategory.Name}, Created Time: {foundCategory.CreatedTime}");
                        }
                        break;
                    case (int)CategoryOperations.Update:
                        categoryController.Update();
                        break;
                    case (int)CategoryOperations.SortByName:
                        var sortedCategories = categoryController.SortCategoriesByName();
                        foreach (var category in sortedCategories)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {category.Id}, Name: {category.Name}, Created Time: {category.CreatedTime}");
                        }
                        break;
                    case (int)CategoryOperations.SearchByName:
                        var searchedCategory = categoryController.SearchCategoriesByName();
                        //if (searchedCategory != null)
                        //{
                        //    Console.WriteLine($"Id: {searchedCategory.Id}, Name: {searchedCategory.Name}");
                        //}
                        foreach (var category in searchedCategory)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {category.Id}, Name: {category.Name}, Created Time: {category.CreatedTime}");
                        }
                        break;
                    case 8:
                        break;


                }
            }
            break;
        case 2:
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
                GetProductMenu();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("|||||||||||||||||||||||||||||||||||||||||||||||||||||||||");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("Please select an option: ");
                var input = Console.ReadLine();
                if (input is null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Input cannot be null.");
                    break;
                }
                if (!int.TryParse(input.Trim(), out int productOption))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please enter a valid number.");
                    continue;
                }
                if (productOption < 1 || productOption > 9)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Please select an option from 1 to 9.");
                    continue;
                }
                if (productOption == 9)
                {
                    break;
                }
                switch (productOption)
                {
                    case (int)ProductOperations.Create:
                        if (!categoryController.GetAll().Any())
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            Console.WriteLine("To create a product, you must first create a category.");
                            categoryController.Create();
                            break;
                        }

                        productController.Create();
                        break;
                    //productController.Create();
                    //break;
                    case (int)ProductOperations.Delete:
                        productController.Delete();
                        break;
                    case (int)ProductOperations.GetAll:
                        var products = productController.GetAll();
                        foreach (var product in products)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, CategoryId: {product.CategoryId}, Created Time: {product.CreatedTime}, Category Name: {product.Category.Name}");
                        }
                        break;
                    case (int)ProductOperations.GetById:
                        var foundProduct = productController.GetById();
                        if (foundProduct is not null)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {foundProduct.Id}, Name: {foundProduct.Name}, Count: {foundProduct.Count}, Price: {foundProduct.Price}, CategoryId: {foundProduct.CategoryId}, Created Time: {foundProduct.CreatedTime}, Category Name: {foundProduct.Category.Name}");
                        }
                        break;
                    case (int)ProductOperations.Update:
                        productController.Update();
                        break;
                    case (int)ProductOperations.SearchByName:
                        var searchedProducts = productController.SearchProductsByName();

                        foreach (var product in searchedProducts)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Count {product.Count} ,Price: {product.Price}, CategoryId: {product.CategoryId}, Created Time: {product.CreatedTime}, Category Name: {product.Category.Name}");
                        }
                        break;
                    case (int)ProductOperations.FilterByCategoryName:
                        var filteredProducts = productController.FilterProductsByCategoryName();
                        foreach (var product in filteredProducts)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, CategoryId: {product.CategoryId}, Created Time: {product.CreatedTime}, Category Name: {product.Category.Name}");
                        }
                        break;
                    case (int)ProductOperations.SortByPrice:
                        var sortedProducts = productController.SortProductsByPrice();
                        foreach (var product in sortedProducts)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkCyan;
                            Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Count: {product.Count}, Price: {product.Price}, CategoryId: {product.CategoryId}, Created Time : {product.CreatedTime}, Category Name: {product.Category.Name}");
                        }
                        break;
                    case 9:
                        break;
                }
            }
            break;
    }
}
static void GetMainMenu()
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("Please select an option:");
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("1. Category Operations");
    Console.WriteLine("2. Product Operations");
    Console.WriteLine("3. Exit");
}
static void GetCategoryMenu()
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("Please select an option:");
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("1. Create Category");
    Console.WriteLine("2. Delete Category");
    Console.WriteLine("3. Get All Categories");
    Console.WriteLine("4. Get Category By Id");
    Console.WriteLine("5. Update Category");
    Console.WriteLine("6. Sort Category By Name");
    Console.WriteLine("7. Search Category By Name");
    Console.WriteLine("8. Back Main Menu");
}
static void GetProductMenu()
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("Please select an option:");
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("1. Create Product");
    Console.WriteLine("2. Delete Product");
    Console.WriteLine("3. Get All Products");
    Console.WriteLine("4. Get Product By Id");
    Console.WriteLine("5. Update Product");
    Console.WriteLine("6. Search Product By Name");
    Console.WriteLine("7. Filter By Category Name");
    Console.WriteLine("8. Sort By Product Price");
    Console.WriteLine("9. Back Main Menu");
}

using Repository.Repositories;
using Service.Helpers.Constants;
using Service.Helpers.Enums;
using Service.Helpers.Exceptions;
using Service.Services;
using ShopApp.Controllers;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var categoryRepository = new CategoryRepository();
var productRepository = new ProductRepository();

var categoryService = new CategoryService(categoryRepository, productRepository);
var productService = new ProductService(productRepository, categoryRepository);

var categoryController = new CategoryController(categoryService);
var productController = new ProductController(productService, categoryService);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Kateqoriya:");
    Console.WriteLine("1.Yarat 2.Yenilə 3.Sil 4.Id ilə göstər 5.Ada görə sırala 6.Axtar 7.Hamısı");
    Console.WriteLine("Məhsul:");
    Console.WriteLine("8.Yarat 9.Yenilə 10.Sil 11.Id ilə göstər 12.Axtar 13.Kateqoriyaya görə filtr 14.Qiymətə görə sırala 15.Hamısı");
    Console.WriteLine("0.Çıxış");
 
    Console.Write("Seçim: ");
    if (!int.TryParse(Console.ReadLine()?.Trim(), NumberStyles.None, null, out int choice))
    {
        Console.WriteLine(ResponseMessage.InvalidInput);
        continue;
    }

    try
    {
        switch ((Operation)choice)
        {
            case Operation.Exit:
                return;
            case Operation.CreateCategory:
                categoryController.Create();
                break;
            case Operation.UpdateCategory:
                categoryController.Update();
                break;
            case Operation.DeleteCategoryById:
                categoryController.Delete();
                break;
            case Operation.GetCategoryById:
                categoryController.GetById();
                break;
            case Operation.SortCategoriesByName:
                categoryController.SortByName();
                break;
            case Operation.SearchCategoriesByName:
                categoryController.SearchByName();
                break;
            case Operation.GetAllCategories:   
                categoryController.GetAll();
                break;
            case Operation.CreateProduct:
                productController.Create();
                break;
            case Operation.UpdateProduct:
                productController.Update();
                break;
            case Operation.DeleteProductById:
                productController.Delete();
                break;
            case Operation.GetProductById:
                productController.GetById();
                break;
            case Operation.SearchProductsByName:
                productController.SearchByName();
                break;
            case Operation.FilterProductsByCategoryName:
                productController.FilterByCategoryName();
                break;
            case Operation.SortProductsByPrice:
                productController.SortByPrice();
                break;
            case Operation.GetAllProducts:
                productController.GetAll();
                break;
            default:
                Console.WriteLine(ResponseMessage.InvalidInput);
                break;
        }
    }
    catch (NotFoundException ex) { Console.WriteLine(ex.Message); }
    catch (ValidationException ex) { Console.WriteLine(ex.Message); }
    catch (Exception) { Console.WriteLine("Gözlənilməz xəta baş verdi."); }
}
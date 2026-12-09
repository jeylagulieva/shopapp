using Domain.Models;
using Service.Helpers.Constants;
using Service.Services.IServices;
using System.Globalization;

namespace ShopApp.Controllers
{
    public class ProductController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        private void ShowList(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine(ResponseMessage.NoResult);
                return;
            }

            foreach (var p in products)
                Console.WriteLine($"{p.Id}. {p.Name} | Say: {p.Count} | Qiymət: {p.Price} | Kateqoriya: {p.Category.Name}");
        }

        public void GetAll()
        {
            var list = _productService.GetAll();
            if (list.Count == 0)
            {
                Console.WriteLine(ResponseMessage.ListEmpty);
                return;
            }
            ShowList(list);
        }

        public void Create()
        {
            foreach (var c in _categoryService.GetAll())
                Console.WriteLine($"{c.Id}. {c.Name}");

            Console.Write("Məhsul adı: ");
            string name = Console.ReadLine();

            Console.Write("Say: ");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count))
                Console.Write(ResponseMessage.InvalidInput + " Say: ");

            Console.Write("Qiymət: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine()?.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out price))
                Console.Write(ResponseMessage.InvalidInput + " Qiymət: ");

            Console.Write("Kateqoriya Id: ");
            int categoryId;
            while (!int.TryParse(Console.ReadLine(), out categoryId))
                Console.Write(ResponseMessage.InvalidInput + " Kateqoriya Id: ");

            _productService.Create(name, count, price, categoryId);

            Console.WriteLine(ResponseMessage.CreateSuccess);
        }

        public void Update()
        {
            GetAll();

            Console.Write("Məhsul Id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write(ResponseMessage.InvalidInput + " Məhsul Id: ");

            foreach (var c in _categoryService.GetAll())
                Console.WriteLine($"{c.Id}. {c.Name}");

            Console.Write("Məhsul adı: ");
            string name = Console.ReadLine();

            Console.Write("Say: ");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count))
                Console.Write(ResponseMessage.InvalidInput + " Say: ");

            Console.Write("Qiymət: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine()?.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out price))
                Console.Write(ResponseMessage.InvalidInput + " Qiymət: ");

            Console.Write("Kateqoriya Id: ");
            int categoryId;
            while (!int.TryParse(Console.ReadLine(), out categoryId))
                Console.Write(ResponseMessage.InvalidInput + " Kateqoriya Id: ");

            _productService.Update(id, name, count, price, categoryId);

            Console.WriteLine(ResponseMessage.UpdateSuccess);
        }

        public void Delete()
        {
            GetAll();

            Console.Write("Məhsul Id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write(ResponseMessage.InvalidInput + " Id: ");

            _productService.Delete(id);

            Console.WriteLine(ResponseMessage.DeleteSuccess);
        }

        public void GetById()
        {
            Console.Write("Məhsul Id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write(ResponseMessage.InvalidInput + " Məhsul Id: ");

            var p = _productService.GetById(id);

            Console.WriteLine($"{p.Id}. {p.Name} | Say: {p.Count} | Qiymət: {p.Price} | Kateqoriya: {p.Category.Name} | Tarix: {p.CreatedDate:dd.MM.yyyy HH:mm}");
        }

        public void FilterByCategoryName()
        {
            Console.Write("Kateqoriya adı: ");
            string categoryName = Console.ReadLine();

            ShowList(_productService.FilterByCategoryName(categoryName));
        }
        public void SearchByName()
        {
            Console.Write("Axtarış mətni: ");
            string text = Console.ReadLine();

            ShowList(_productService.SearchByName(text));
        }

        public void SortByPrice()
        {
            ShowList(_productService.SortByPrice());
        }
    }
}

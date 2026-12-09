using Domain.Models;
using Service.Helpers.Constants;
using Service.Services.IServices;

namespace ShopApp.Controllers
{
    public class CategoryController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void Create()
        {
            Console.Write("Kateqoriya adı: ");
            string name = Console.ReadLine();

            _categoryService.Create(name);

            Console.WriteLine(ResponseMessage.CreateSuccess);
        }
        private void ShowList(List<Category> categories)
        {
            if (categories.Count == 0)
            {
                Console.WriteLine(ResponseMessage.NoResult);
                return;
            }

            foreach (var c in categories)
                Console.WriteLine($"{c.Id}. {c.Name} ({c.CreatedDate:dd.MM.yyyy})");
        }

        public void GetAll()
        {
            var list = _categoryService.GetAll();
            if (list.Count == 0)
            {
                Console.WriteLine(ResponseMessage.ListEmpty);
                return;
            }
            ShowList(list);
        }
        public void Update()
        {
            GetAll();

            Console.Write("Kateqoriya Id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write(ResponseMessage.InvalidInput + " Id: ");

            _categoryService.GetById(id);

            Console.Write("Yeni ad: ");
            string name = Console.ReadLine();

            _categoryService.Update(id, name);

            Console.WriteLine(ResponseMessage.UpdateSuccess);
        }

        public void Delete()
        {
            GetAll();

            Console.Write("Kateqoriya Id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write(ResponseMessage.InvalidInput + " Id: ");

            _categoryService.Delete(id);

            Console.WriteLine(ResponseMessage.DeleteSuccess);
        }

        public void GetById()
        {
            Console.Write("Kateqoriya Id: ");
            int id;
            while (!int.TryParse(Console.ReadLine(), out id))
                Console.Write(ResponseMessage.InvalidInput + " Id: ");

            var category = _categoryService.GetById(id);

            Console.WriteLine($"{category.Id}. {category.Name} ({category.CreatedDate:dd.MM.yyyy})");
        }

        public void SortByName()
        {
            ShowList(_categoryService.SortByName());
        }

        public void SearchByName()
        {
            Console.Write("Axtarış mətni: ");
            string text = Console.ReadLine();

            ShowList(_categoryService.SearchByName(text));
        }
    }
}

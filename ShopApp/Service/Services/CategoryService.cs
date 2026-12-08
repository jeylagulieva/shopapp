using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProductRepository _productRepository;

        public CategoryService(ICategoryRepository categoryRepository, IProductRepository productRepository)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
        }
        public void Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))                          
                throw new ValidationException(ResponseMessage.NameRequired);
            if (GetAll().Any(c => c.Name.EqualsIgnoreCase(name.Trim())))
                throw new ValidationException(ResponseMessage.CategoryNameExists);

            var category = new Category { Name = name.Trim() };           
            _categoryRepository.Create(category);
        }

        public void Delete(int id)
        {
            var category = GetById(id);
            if (_productRepository.GetAll().Any(p => p.Category.Id == id))
                throw new ValidationException(ResponseMessage.CategoryHasProducts);
            
            _categoryRepository.Delete(category);
        }

        public List<Category> GetAll()
        {
            return _categoryRepository.GetAll();
        }

        public Category GetById(int id)
        {
            var category = _categoryRepository.GetById(id);          

            if (category == null)                                 
                throw new NotFoundException(ResponseMessage.CategoryNotFound);

            return category;
        }

        public List<Category> SearchByName(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ValidationException(ResponseMessage.SearchTextRequired);

            return GetAll().Where(c => c.Name.ContainsIgnoreCase(text.Trim())).ToList();
        }

        public List<Category> SortByName()
        {
            return GetAll().OrderBy(c => c.Name).ToList(); 
        }
        public void Update(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException(ResponseMessage.NameRequired);

            var category = GetById(id);

            if (GetAll().Any(c => c.Id != id && c.Name.EqualsIgnoreCase(name.Trim())))
                throw new ValidationException(ResponseMessage.CategoryNameExists);

            category.Name = name.Trim();
        }
    }
}

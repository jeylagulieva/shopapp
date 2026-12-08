using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Extensions;
using Service.Services.IServices;
using Service.Helpers.Exceptions;
namespace Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public void Create(string name, int count, decimal price, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException(ResponseMessage.NameRequired);

            if (GetAll().Any(p => p.Name.EqualsIgnoreCase(name.Trim())))
                throw new ValidationException(ResponseMessage.ProductNameExists);

            if (count < 0)
                throw new ValidationException(ResponseMessage.CountNegative);

            if (price < 0)
                throw new ValidationException(ResponseMessage.PriceNegative);

            var category = _categoryRepository.GetById(categoryId);
            if (category == null)
                throw new NotFoundException(ResponseMessage.CategoryNotFound);

            var product = new Product
            {
                Name = name.Trim(),
                Count = count,
                Price = price,
                Category = category
            };

            _productRepository.Create(product);
        }
        public void Delete(int id)
        {
            var product = GetById(id);
            _productRepository.Delete(product);
        }

        public List<Product> FilterByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                throw new ValidationException(ResponseMessage.SearchTextRequired);
            return GetAll().Where(p => p.Category.Name.EqualsIgnoreCase(categoryName.Trim())).ToList();
        }

        public List<Product> GetAll()
        {
            return _productRepository.GetAll();
        }

        public Product GetById(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null)
                throw new NotFoundException(ResponseMessage.ProductNotFound);
            return product;
        }

        public List<Product> SearchByName(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ValidationException(ResponseMessage.SearchTextRequired);
            return GetAll().Where(p => p.Name.ContainsIgnoreCase(text.Trim())).ToList();
        }

        public List<Product> SortByPrice()
        {
            return GetAll().OrderBy(p => p.Price).ToList();
        }

        public void Update(int id, string name, int count, decimal price, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException(ResponseMessage.NameRequired);

            var product = GetById(id);

            if (GetAll().Any(p => p.Id != id && p.Name.EqualsIgnoreCase(name.Trim())))
                throw new ValidationException(ResponseMessage.ProductNameExists);

            if (count < 0)
                throw new ValidationException(ResponseMessage.CountNegative);

            if (price < 0)
                throw new ValidationException(ResponseMessage.PriceNegative);

            var category = _categoryRepository.GetById(categoryId);

            if (category == null)
                throw new NotFoundException(ResponseMessage.CategoryNotFound);

            product.Name = name.Trim();
            product.Count = count;
            product.Price = price;
            product.Category = category;
        }
    }
}

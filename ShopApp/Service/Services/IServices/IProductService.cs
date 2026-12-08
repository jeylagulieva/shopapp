using Domain.Models;

namespace Service.Services.IServices
{
    public interface IProductService
    {
        void Create(string name, int count, decimal price, int categoryId);
        void Update(int id, string name, int count, decimal price, int categoryId);
        void Delete(int id);
        Product GetById(int id);
        List<Product> SearchByName(string text);
        List<Product> FilterByCategoryName(string categoryName);
        List<Product> SortByPrice();
        List<Product> GetAll();
    }
}

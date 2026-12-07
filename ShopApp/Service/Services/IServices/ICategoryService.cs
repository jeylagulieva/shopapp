using Domain.Models;

namespace Service.Services.IServices
{
    public interface ICategoryService
    {
        void Create(string name);
        void Update(int id, string name);
        void Delete(int id);
        Category GetById(int id);
        List<Category> SortByName();
        List<Category> SearchByName(string text);
        List<Category> GetAll();
    }
}

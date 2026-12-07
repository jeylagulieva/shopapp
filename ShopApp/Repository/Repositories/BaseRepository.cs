using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext<T> _context;
        private int _nextId;
        public BaseRepository()
        {
            _context = new AppDbContext<T>();
        }
        public void Create(T entity)
        {
            entity.Id = ++_nextId;
            _context.Datas.Add(entity);
        }

        public void Delete(T entity)
        {
            _context.Datas.Remove(entity);
        }

        public T? GetById(int id)
        {
            return _context.Datas.FirstOrDefault(x => x.Id == id); 
        }
        public List<T> GetAll()
        {
            return _context.Datas.ToList();
        }

        
    }
}

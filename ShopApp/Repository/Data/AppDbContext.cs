using Domain.Models;

namespace Repository.Data
{
    public class AppDbContext<T> where T : BaseEntity
    {
        public List<T> Datas { get; }

        public AppDbContext()
        {
            Datas = new List<T>();
        }

    }
}

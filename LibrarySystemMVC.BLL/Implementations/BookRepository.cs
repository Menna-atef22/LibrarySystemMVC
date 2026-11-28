using LibrarySystemMVC.BLL.Interfaces;
using LibrarySystemMVC.DAL.Data;
using LibrarySystemMVC.DAL.Models;

namespace LibrarySystemMVC.BLL.Implementations
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}

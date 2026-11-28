using LibrarySystemMVC.BLL.Interfaces;
using LibrarySystemMVC.DAL.Data;
using LibrarySystemMVC.DAL.Models;

namespace LibrarySystemMVC.BLL.Implementations
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}

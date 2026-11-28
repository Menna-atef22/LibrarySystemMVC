using LibrarySystemMVC.BLL.Interfaces;
using LibrarySystemMVC.DAL.Data;
using LibrarySystemMVC.DAL.Models;

namespace LibrarySystemMVC.BLL.Implementations
{
    public class BorrowerRepository : GenericRepository<Borrower>, IBorrowerRepository
    {
        public BorrowerRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}

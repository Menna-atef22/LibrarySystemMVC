using LibrarySystemMVC.BLL.Interfaces;
using LibrarySystemMVC.DAL.Data;

namespace LibrarySystemMVC.BLL.Implementations
{
    public class UnitOfWork : IUnitOfWork // _unitOfWork.Authors / Books / Borrowers
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly Lazy<IAuthorRepository> _authorRepository;
        private readonly Lazy<IBookRepository> _bookRepository;
        private readonly Lazy<IBorrowerRepository> _borrowerRepository;

        public UnitOfWork(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_dbContext));
            _bookRepository = new Lazy<IBookRepository>(() => new BookRepository(_dbContext));
            _borrowerRepository = new Lazy<IBorrowerRepository>(() => new BorrowerRepository(_dbContext));
        }

        public IAuthorRepository Authors => _authorRepository.Value;
        public IBookRepository Books => _bookRepository.Value;
        public IBorrowerRepository Borrowers => _borrowerRepository.Value;

        public async Task<int> SaveChangesAsync()
            => await _dbContext.SaveChangesAsync();
    }
}

using LibrarySystemMVC.BLL.Interfaces;
using LibrarySystemMVC.BLL.Models;
using LibrarySystemMVC.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystemMVC.BLL.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthorService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<Result<Author>> CreateAsync(Author author)
        {
            author.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.Authors.CreateAsync(author);
            await _unitOfWork.SaveChangesAsync();
            return Result<Author>.Success(author);
        }

        public async Task<Result<Author>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Succeeded || result.Data is null)
                return result;

            try
            {
                _unitOfWork.Authors.Delete(result.Data);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Books are still linked to this author (FK is Restrict)
                return Result<Author>.Failure("Can not delete an author that still has books.");
            }

            return result;
        }

        public async Task<Result<PaginatedList<Author>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var authors = await _unitOfWork.Authors.GetAllAsync();
            var paginatedList = PaginatedList<Author>.Create(authors, pageIndex, pageSize);
            return Result<PaginatedList<Author>>.Success(paginatedList);
        }

        public async Task<Result<Author>> GetByIdAsync(int id)
        {
            var author = await _unitOfWork.Authors.GetAsync(id);

            return author is null
                ? Result<Author>.Failure("Author is not found.")
                : Result<Author>.Success(author);
        }

        public async Task<Result<Author>> UpdateAsync(Author author)
        {
            // Load the tracked entity so CreatedAt/CreatedBy are not overwritten by the posted model
            var existing = await _unitOfWork.Authors.GetAsync(author.Id);

            if (existing is null)
                return Result<Author>.Failure("Author is not found.");

            existing.Name = author.Name;
            existing.BirthDate = author.BirthDate;
            existing.ModifiedAt = DateTime.UtcNow;

            _unitOfWork.Authors.Update(existing);
            await _unitOfWork.SaveChangesAsync();
            return Result<Author>.Success(existing);
        }
    }
}

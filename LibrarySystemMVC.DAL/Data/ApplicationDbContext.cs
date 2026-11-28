using LibrarySystemMVC.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystemMVC.DAL.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // One-to-Many: Author -> Books
            // (an author that still has books can not be deleted by mistake)
            builder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Many-to-Many: Book <-> Borrower through Loan
            builder.Entity<Book>()
                .HasMany(b => b.Borrowers)
                .WithMany(br => br.Books)
                .UsingEntity<Loan>(
                    l => l.HasOne(x => x.Borrower).WithMany(br => br.Loans).HasForeignKey(x => x.BorrowerId),
                    l => l.HasOne(x => x.Book).WithMany(b => b.Loans).HasForeignKey(x => x.BookId),
                    l =>
                    {
                        l.HasKey(x => new { x.BookId, x.BorrowerId });
                        l.ToTable("Loans");
                    });
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Borrower> Borrowers { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}

using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace LibrarySystemMVC.DAL.Models
{
    public class Book : BaseEntity
    {
        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string ISBN { get; set; } = string.Empty;

        // Many-to-One with Author
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        // Many-to-Many with Borrower (through Loan)
        public virtual ICollection<Borrower> Borrowers { get; set; } = new Collection<Borrower>();
        public virtual ICollection<Loan> Loans { get; set; } = new Collection<Loan>();
    }
}

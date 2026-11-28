using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace LibrarySystemMVC.DAL.Models
{
    public class Borrower : BaseEntity
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Membership Date")]
        [DataType(DataType.Date)]
        public DateTime MembershipDate { get; set; }

        // Many-to-Many with Book (through Loan)
        public virtual ICollection<Book> Books { get; set; } = new Collection<Book>();
        public virtual ICollection<Loan> Loans { get; set; } = new Collection<Loan>();
    }
}

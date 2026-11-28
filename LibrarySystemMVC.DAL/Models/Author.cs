using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace LibrarySystemMVC.DAL.Models
{
    public class Author : BaseEntity
    {
        [Required(ErrorMessage = "Name is required!")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Birth Date")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        // Navigational Property (Many)
        public virtual ICollection<Book> Books { get; set; } = new Collection<Book>();
    }
}

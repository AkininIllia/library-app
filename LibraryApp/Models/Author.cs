using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int BirthYear { get; set; }
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();

        public override string ToString()
        {
            return $"{FirstName} {LastName} ({BirthYear})";
        }
    }
}
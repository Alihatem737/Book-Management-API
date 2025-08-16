using System.ComponentModel.DataAnnotations;

namespace Book_Management_API.model
{
    public class Book
    {
        public int id { get; set; }


        [Required , MaxLength(100)]
        public string Title { get; set; }

        [Required, MaxLength(50)]
        public  string Author { get; set; }

        public int? PublishedYear { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;




namespace Book_Management_API.model
{
    public class BookContext : DbContext 
    {


        public DbSet<Book> books { get; set; }
        public BookContext(DbContextOptions<BookContext> options) : base(options) { }


    }
}

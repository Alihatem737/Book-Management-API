using Book_Management_API.filter;
using Book_Management_API.model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Book_Management_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class booksController : ControllerBase
    {

        private readonly BookContext context;


        public booksController (BookContext _context)
        {
            context = _context;
        }



        [HttpGet]

        public IActionResult getbook()
        {
            var booklist = context.books.ToList();
            return Ok(booklist);
        }



        [HttpGet("{id}")]
        public IActionResult getbyid(int id)
        {
            var dept = context.books.FirstOrDefault(d => d.id == id);
            if (dept == null)
                return NotFound();

            return Ok(dept);
        }




        [HttpPost]
        [Publishedyearattribute]
        public IActionResult adddept(Book book)
        {
            context.books.Add(book);
            context.SaveChanges();
            return CreatedAtAction(nameof(getbyid), new { id = book.id }, book);
        }




        [HttpPut("{id:int}")]
        [Publishedyearattribute]

        public IActionResult edit(int id, Book bookrequest)
        {
            var bookfrom = context.books.FirstOrDefault(d => d.id == id);

            if (bookfrom != null)
            {
                bookfrom.id = bookrequest.id;
                bookfrom.Title = bookrequest.Title;
                bookfrom.Author = bookrequest.Author;
               
                context.SaveChanges();
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }




        [HttpDelete("{id:int}")]
        public IActionResult delete(int id)
        {
           
            var bookToDelete = context.books.FirstOrDefault(d => d.id == id);

            if (bookToDelete == null)
                return NotFound(); 

            context.books.Remove(bookToDelete); 
            context.SaveChanges(); 

            return NoContent(); 
        }

    }
}

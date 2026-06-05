using Microsoft.AspNetCore.Mvc;
using RocketLibrary.Database;
using RocketLibrary.Models;

namespace RocketLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : RocketLibraryController
    {
        public LibraryList library = new LibraryList();
        [HttpPost]
        public IActionResult Create([FromBody] Book body)
        {
            if (!Book.IsValidLength(body.Title) || !Book.IsValidLength(body.Author))
            {
                return BadRequest("Invalid title or author length.");
            }
            if (!Book.IsGenreValid(body.Genre))
            {
                return BadRequest("Invalid genre.");
            }
            if (!Book.IsPriceValid(body.Price) || !Book.IsStockValid(body.Stock))
            {
                return BadRequest("Invalid price format.");
            }

            var AlreadyRegisteredBook = LibraryList.Books.Find(book => book.Title == body.Title || book.Author == body.Author);

            if (AlreadyRegisteredBook != null)
            {
                return BadRequest("This title is already registered.");
            }

            var book = new Book
            {
                Author = body.Author,
                Genre = body.Genre,
                Title = body.Title,
                Price = body.Price,
                Stock = body.Stock,
            };

            LibraryList.Books.Add(book);

            return Ok("Book registered successfully.");
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<Book>), StatusCodes.Status200OK)]
        public IActionResult GetMany()
        {
            var books = LibraryList.Books;
            return Ok(books);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
        public IActionResult Get([FromRoute] string id)
        {
            var book = LibraryList.Books.Find(item => item.Id.ToString() == id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Book), StatusCodes.Status204NoContent)]
        public IActionResult Update([FromRoute] string id, [FromBody] Book body)
        {
            
            var index = LibraryList.Books.FindIndex(book => book.Id.ToString() == id);
            if (index < 0)
            {
                return NotFound();
            }

            if (!Book.IsValidLength(body.Title) || !Book.IsValidLength(body.Author))
            {
                return BadRequest("Invalid title or author length.");
            }
            if (!Book.IsGenreValid(body.Genre))
            {
                return BadRequest("Invalid genre.");
            }
            if (!Book.IsPriceValid(body.Price) || !Book.IsStockValid(body.Stock))
            {
                return BadRequest("Invalid price format.");
            }

            LibraryList.Books[index].Title = body.Title;
            LibraryList.Books[index].Author = body.Author;
            LibraryList.Books[index].Genre = body.Genre;
            LibraryList.Books[index].Price = body.Price;
            LibraryList.Books[index].Stock = body.Stock;
            LibraryList.Books[index].UpdatedAt = DateTime.Now;
            

            return Ok("Book updated successfully.");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] string id)
        {
            var index = LibraryList.Books.FindIndex(item => item.Id.ToString() == id);

            if(index < 0)
            {
                return NotFound();
            }

            LibraryList.Books.RemoveAt(index);

            return Ok("Resource deleted.");
        }
    }
}

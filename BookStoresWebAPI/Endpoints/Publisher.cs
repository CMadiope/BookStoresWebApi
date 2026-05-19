using BookStoresWebAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStoresWebAPI.Endpoints
{

    [ApiController]
    [Route("[controller]")]
    public class PublisherController : ControllerBase
    {
        private readonly BookStoresDbContext _context;

        public PublisherController(BookStoresDbContext context)
        {
            _context = context;
        }

        // GET: /publisher
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Publisher>>> GetPublishers()
        {
            return await _context.Publishers.ToListAsync();
        }

        // GET: /publisher/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Publisher>> GetPublisher(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);

            if (publisher == null)
            {
                return NotFound();
            }

            return publisher;
        }
        // GET: /publisher/{id}
        [HttpGet("GetPublisherDetails/{id}")]
        public async Task<ActionResult<Publisher>> GetPublisherDetails(int id)
        {
            // Eager loading
            // var publisher = _context.Publishers.Include(pub => pub.Books).ThenInclude(book => book.Sales).Include(pub => pub.Users).Where(pub => pub.PubId == id).FirstOrDefault();

            // Explicit loading
            var publisher = await _context.Publishers.SingleAsync(p => p.PubId == id);

            _context.Entry(publisher).Collection(pub => pub.Users).Query().Where(user => user.EmailAddress.Contains("karin")).Load();
            _context.Entry(publisher).Collection(pub => pub.Books).Query().Include(book => book.Sales).Load();

            if (publisher == null)
            {
                return NotFound();
            }

            return publisher;
        }
        [HttpGet("PostPublisherDetails/")]
        public async Task<ActionResult<Publisher>> PostPublisherDetails()
        {
            var publisher = new Publisher();
            publisher.PublisherName = "Harper & brothers";
            publisher.City = "New York City";
            publisher.State = "NY";
            publisher.Country = "USA";

            Book book1 = new Book();
            book1.Title = "The Great Gatsby";
            book1.Type = "Fiction";
            book1.PublishedDate = DateTime.Now;

            Book book2 = new Book();
            book2.Title = "The Great Gatsby 2";
            book2.Type = "Fiction";
            book2.PublishedDate = DateTime.Now;

            Sale sale1 = new Sale();
            sale1.Quantity = 2;
            sale1.StoreId = "8042";
            sale1.OrderDate = DateTime.Now;
            sale1.PayTerms = "Net 30";
            sale1.OrderNum = "XYZ";

            Sale sale2 = new Sale();
            sale2.Quantity = 3;
            sale2.StoreId = "7131";
            sale2.OrderDate = DateTime.Now;
            sale2.PayTerms = "Net 30";
            sale2.OrderNum = "QA124";

            book1.Sales.Add(sale1);
            book2.Sales.Add(sale2);
            publisher.Books.Add(book1);
            publisher.Books.Add(book2);

            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();

            var publishers = _context.Publishers.Include(pub => pub.Books).ThenInclude(book => book.Sales).Include(pub => pub.Users).Where(pub => pub.PubId == publisher.PubId).FirstOrDefault();

            if (publisher == null)
            {
                return NotFound();
            }

            return publisher;
        }

        // PUT: /publisher/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPublisher(int id, Publisher publisher)
        {
            if (id != publisher.PubId)
            {
                return BadRequest();
            }

            _context.Entry(publisher).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (System.Exception)
            {

                throw;
            }
            return NoContent();

        }
        // POST: /publisher
        [HttpPost]
        public async Task<ActionResult<Publisher>> PostPublisher(Publisher publisher)
        {
            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPublisher", new { id = publisher.PubId }, publisher);
        }

        // DELETE: /publisher/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<Publisher>> DeletePublisher(int id)
        {
            var publisher = await _context.Publishers.FindAsync(id);
            if (publisher == null)
            {
                return NotFound();
            }

            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();

            return publisher;
        }
    }
}
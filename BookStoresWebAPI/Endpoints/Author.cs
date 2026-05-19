
using BookStoresWebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStoresWebAPI.Endpoints
{
    [ApiController]
    [Route("[controller]")]
    public class AuthorController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<Author> Get()
        {
            using (var context = new BookStoresDbContext())
            {
                // get all authors
                // return context.Authors.ToList();

                // get author by id
                // return context.Authors.Where(auth => auth.AuthorId == 1).ToList();

                // add author to the database
                // Author author = new Author();
                // author.FirstName = "John";
                // author.LastName = "Doe";
                // context.Authors.Add(author);

                // update author in the database
                // Author author = context.Authors.Where(auth => auth.FirstName == "John").FirstOrDefault();
                // author.Phone = "1234567890";

                // remove author from the database
                // Author author = context.Authors.Where(auth => auth.FirstName == "John").FirstOrDefault();
                // context.Authors.Remove(author);

                // context.SaveChanges();
                return context.Authors.Where(auth => auth.FirstName == "John").ToList();
            }
        }

    }
}
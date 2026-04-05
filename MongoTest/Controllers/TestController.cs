using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Vintora.MongoContext.Abstraction;
using Vintora.MongoContext.Attributes;

namespace MongoTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IRepository<Student> _repo;

        public TestController(IRepository<Student> repo)
        {
            _repo = repo;
        }

        [HttpGet("get")]
        public IActionResult Get()
        {
            Student obj = new()
            {
                Age = 12,
                Name = "Test",
            };

            _repo.InsertAsync(obj).Wait();
            return Ok(obj);
        }
    }

    [BsonCollection("user")]
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
}

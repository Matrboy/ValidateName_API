using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ValidateName_API.Models;

namespace ValidateName_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        List<User> users = new List<User>()
        {
            new User()
            {
            Id = 1 ,
            FullName="Ivanov Ivan Ivanovich",
            BirthDate = new DateOnly(2005,3,1)
            },
            new User()
            {
            Id = 2 ,
            FullName="Petrov Egor Andreevich",
            BirthDate = new DateOnly(2000,11,1)
            },
            new User()
            {
            Id = 3 ,
            FullName="Egorova Anna Nicolaevna",
            BirthDate = new DateOnly(2005,5,8)
            }
        };

        [HttpGet(Name = "GetUsers")]
        public IEnumerable<User> Get()
        {

            return users;
        }
    }
}

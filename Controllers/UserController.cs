using Api_CF_Many2manySln.Data;
using Api_CF_Many2manySln.Infrastucture;
using Api_CF_Many2ManySln.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_CF_Many2many.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _service;

        public UserController(UserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            return Ok(await _service.GetByUserId(id));
        }


        [HttpPost]

        public async Task<ActionResult<IEnumerable<User>>> PostUser(User u)
        {
            return Ok(await _service.AddUser(u));
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<User>> UpdateUser(int id, User user)
        {


            return Ok(await _service.UpdateUser(id, user));

            
        }
    }
}

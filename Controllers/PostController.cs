using Api_CF_Many2manySln.Infrastucture;
using Api_CF_Many2ManySln.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_CF_Many2many.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {

        private readonly PostService _pservice;

        public PostController(PostService pservice)
        {
            _pservice = pservice;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetAll()
        {
            return Ok(await _pservice.GetAll());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Post>> GetById(int id)
        {
            return Ok(await _pservice.GetByPostId(id));
        }

        [HttpPost]

        public async Task<ActionResult<IEnumerable<Post>>> AddPost(Post p)
        {
            return Ok(await _pservice.AddPost(p));
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<Post>> UpdateUser(int id, Post user)
        {


            return Ok(await _pservice.UpdatePost(id, user));



        }
    }
}

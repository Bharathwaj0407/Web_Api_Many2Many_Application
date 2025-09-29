
using Api_CF_Many2manySln.Infrastucture;
using Api_CF_Many2ManySln.Domain;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserPostController : ControllerBase
{
    private readonly UserPostService userPostService;

    public UserPostController(UserPostService serv)
    {
        userPostService = serv;
    }

    [HttpGet]
    public async Task<IEnumerable<UserPost>> GetAllUserPosts()
    {
        return await userPostService.GetAllUserPost();
    }

    

    [HttpPost] 
    public async Task<UserPost> CreateUserPosts([FromBody] UserPost userPost)
    {
        return await userPostService.CreateUserPosts(userPost);
    }

    [HttpPut("{id:int}")] 
    public async Task<UserPost> EditUserPost(int id, [FromBody] UserPost userPost)
    {
        return await userPostService.EditUserPost(id, userPost);
    }

    //[HttpDelete("{id:int}")] // ✅ Add explicit id parameter
    //public async Task<UserPost> DeleteUserPost(int id)
    //{
    //    return await userPostService.DeleteUserPost(id);
    //}
}

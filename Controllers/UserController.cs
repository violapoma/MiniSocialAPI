using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("users")]
public class UserController : ControllerBase
{
  private readonly UserService _srv;
  public UserController(UserService srv)
  {
    _srv = srv;
  }

  [HttpGet]
  public IActionResult GetAll()
  {
    return Ok(_srv.GetAll());
  }

  /*
    //approccio più RESTful per ricevere i post di un utente (altrimenti mettilo in PostController per approccio più data-centric)
    [HttpGet("{userId}/posts")] // GET /users/1/posts
    public IActionResult GetUserPosts(int userId)
    {
      //recuperi da db
      return Ok($"Posts of user: {userId}");
    }
  */
  [HttpPost]
  public IActionResult Create(CreateUserRequest req)
  {
    _srv.Create(req.Name);
    return Ok("User created");
  }
}
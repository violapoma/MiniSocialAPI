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
  [HttpGet("{id}")]
  public IActionResult GetUserById(int id)
  {
    var user = _srv.GetUserById(id);
    if (user == null)
      return NotFound();
    return Ok(user);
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
  public IActionResult Create([FromBody] CreateUserRequest req)
  {
    var user = _srv.Create(req.Name);
    return CreatedAtAction(
        nameof(GetUserById),
        new { id = user.Id },
        user
    );
  }

  [HttpPut("{id}")]
  public IActionResult Update(int id, [FromBody] UpdateUserRequest req)
  {
    var ok = _srv.Update(id, req.Name);
    if (!ok) return NotFound();
    return Ok($"User {id} updated");
  }

  [HttpDelete("{id}")]
  public IActionResult Delete(int id)
  {
    var ok = _srv.Delete(id);
    if (!ok) return NotFound();
    return NoContent(); //204
  }

}
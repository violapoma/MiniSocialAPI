using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("posts")]

public class PostController : ControllerBase
{
  private readonly PostService _srv;
  private readonly UserService _userSrv;
  public PostController(PostService srv, UserService userSrv)
  {
    _srv = srv;
    _userSrv = userSrv;

  }
  [HttpGet]
  public IActionResult GetAll()
  {
    return Ok(_srv.GetAll());
  }

  [HttpGet("{id:int}")]
  public IActionResult GetPostById(int id)
  {
    var post = _srv.GetPostById(id);
    if (post == null)
      return NotFound();
    return Ok(post);
  }

  //approccio più data-centric per ricevere i post di un solo utente
  [HttpGet("by-user/{userId:int}")]
  public IActionResult GetByUser(int userId)
  {
    //Console.WriteLine($"HIT CONTROLLER userId={userId}");
    if (!_userSrv.UserExists(userId)) return NotFound("User not found");
    var posts = _srv.GetByUser(userId);
    return Ok(posts);
  }

  [HttpPost]
  public IActionResult Create([FromBody] CreatePostRequest req)
  {
    _srv.Create(req.UserId, req.Content); //campi di CreatePostRequest
    return Ok($"Created post by user: {req.UserId}, content: {req.Content}");
  }

  [HttpPut("{id}")]
  public IActionResult Update(int id, [FromBody] UpdatePostRequest req)
  {
    var ok = _srv.Update(id, req.Content);
    if (!ok) return NotFound();
    return Ok($"Updated user {id}");
  }

  [HttpDelete("{id}")]
  public IActionResult Delete(int id)
  {
    var ok = _srv.Delete(id);
    if (!ok) return NotFound();
    return NoContent();
  }

  //   [HttpGet("debug")]
  //   public IActionResult Debug()
  //   {
  //     return Ok("controller works");
  //   }
}
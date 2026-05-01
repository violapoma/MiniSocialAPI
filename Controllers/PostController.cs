using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("posts")]

public class PostController : ControllerBase
{
  private readonly PostService _srv;
  public PostController(PostService srv)
  {
    _srv = srv;
  }

  [HttpGet]
  public IActionResult GetAll()
  {
    return Ok(_srv.GetAll());
  }

  //approccio più data-centric per ricevere i post di un solo utente
  [HttpGet]
  public IActionResult GetByUser([FromQuery] int userId)
  {
    //recupera da db
    return Ok($"Posts by user: {userId}");
  }

  [HttpPost]
  public IActionResult Create(CreatePostRequest req)
  {
    _srv.Create(req.UserId, req.Content); //campi di CreatePostRequest
    return Ok($"Created post by user: {req.UserId}, content: {req.Content}");
  }
}
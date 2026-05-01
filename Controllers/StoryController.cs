using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

[ApiController]
[Route("stories")]

public class StoryController : ControllerBase
{
  private readonly StoryService _srv;
  public StoryController(StoryService srv) //costruttore
  {
    _srv = srv;
  }

  [HttpGet]
  public IActionResult GetAll()
  {
    return Ok(_srv.GetAll());
  }
  [HttpPost]
  public IActionResult Create(CreateStoryRequest req)
  {
    _srv.Create(req.UserId, req.Content);
    return Ok($"Story created by user {req.UserId} with content: {req.Content}");
  }
}
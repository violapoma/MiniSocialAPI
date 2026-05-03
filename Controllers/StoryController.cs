using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("stories")]

public class StoryController : ControllerBase
{
  private readonly StoryService _srv;
  private readonly UserService _userSrv;

  public StoryController(StoryService srv, UserService userSrv)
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
  public IActionResult GetStoryById(int id)
  {
    var story = _srv.GetStoryById(id);
    if (story == null) return NotFound();
    return Ok(story);
  }

  [HttpGet("by-user/{userId:int}")]
  public IActionResult GetByUser(int userId)
  {
    Console.WriteLine($"HIT CONTROLLER userId={userId}");
    if (!_userSrv.UserExists(userId)) return NotFound("User not found");
    var stories = _srv.GetByUser(userId);
    return Ok(stories);
  }

  [HttpPost]
  public IActionResult Create([FromBody] CreateStoryRequest req)
  {
    _srv.Create(req.UserId, req.Content);
    return Ok($"Story created by user {req.UserId} with content: {req.Content}");
  }

  [HttpPut("{id:int}")]
  public IActionResult Update(int id, [FromBody] UpdateStoryRequest req)
  {
    var ok = _srv.Update(id, req.Content);
    if (!ok) return NotFound();
    return NoContent();
  }

  [HttpDelete("{id:int}")]
  public IActionResult Delete(int id)
  {
    var ok = _srv.Delete(id);
    if (!ok) return NotFound();
    return NoContent();
  }
  [HttpGet("debug")]
  public IActionResult Debug()
  {
    return Ok("controller works");
  }

}
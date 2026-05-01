public class StoryService
{
  private static readonly List<string> _stories = new();

  public void Create(int userId, string content)
  {
    _stories.Add($"User: {userId}, Content: {content}");
  }

  public List<string> GetAll()
  {
    return _stories;
  }
}
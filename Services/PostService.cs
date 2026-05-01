public class PostService
{
  private static readonly List<string> _posts = new();
  public void Create(int userId, string content)
  {
    _posts.Add($"User: {userId}, Content: {content}");
  }
  public List<string> GetAll()
  {
    return _posts;
  }
}
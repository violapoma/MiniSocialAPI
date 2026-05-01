public class UserService
{
  private static readonly List<string> _users = new();
  public void Create(string name)
  {
    _users.Add(name);
  }
  public List<string> GetAll()
  {
    return _users;
  }
}
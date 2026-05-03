public class User
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public List<Post> Posts { get; set; } = new();
  public List<Story> Stories { get; set; } = new();
}
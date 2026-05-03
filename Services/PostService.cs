using Microsoft.EntityFrameworkCore;

public class PostService
{
  private readonly AppDbContext _db;
  public PostService(AppDbContext db) { _db = db; }
  public List<Post> GetAll()
  {
    return _db.Posts.ToList();
  }
  public Post? GetPostById(int id)
  {
    return _db.Posts.FirstOrDefault(p => p.Id == id);
  }
  public List<Post> GetByUser(int id)
  {
    return _db.Posts.Where(p => p.UserId == id).ToList();
  }
  public Post Create(int userId, string content)
  {
    var post = new Post
    {
      UserId = userId,
      Content = content
    };

    _db.Posts.Add(post);
    _db.SaveChanges();

    return post;
  }
  public bool Update(int postId, string content)
  {
    var post = _db.Posts.FirstOrDefault(p => p.Id == postId);
    if (post == null) return false;
    post.Content = content;
    _db.SaveChanges();
    return true;
  }

  public bool Delete(int postId)
  {
    var post = _db.Posts.FirstOrDefault(p => p.Id == postId);
    if (post == null) return false;
    _db.Posts.Remove(post);
    _db.SaveChanges();
    return true;
  }
}
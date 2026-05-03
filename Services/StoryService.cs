public class StoryService
{
  private readonly AppDbContext _db;
  public StoryService(AppDbContext db) { _db = db; }
  public List<Story> GetAll()
  {
    return _db.Stories.ToList();
  }
  public Story? GetStoryById(int id)
  {
    return _db.Stories.FirstOrDefault(s => s.Id == id);
  }
  public List<Story> GetByUser(int id)
  {
    return _db.Stories.Where(s => s.UserId == id).ToList();
  }
  public void Create(int userId, string content)
  {
    var story = new Story { UserId = userId, Content = content };
    _db.Stories.Add(story);
    _db.SaveChanges();
  }
  public bool Update(int storyId, string content)
  {
    var story = _db.Stories.FirstOrDefault(s => s.Id == storyId);
    if (story == null) return false;
    story.Content = content;
    _db.SaveChanges();
    return true;
  }

  public bool Delete(int storyId)
  {
    var story = _db.Stories.FirstOrDefault(s => s.Id == storyId);
    if (story == null) return false;
    _db.Stories.Remove(story);
    _db.SaveChanges();
    return true;
  }
}
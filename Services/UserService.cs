public class UserService
{
  private readonly AppDbContext _db;
  public UserService(AppDbContext db) { _db = db; }

  public bool UserExists(int userId)
  {
    return _db.Users.Any(u => u.Id == userId);
  }
  public List<User> GetAll()
  {
    Console.WriteLine("before db");
    var users = _db.Users.ToList();
    Console.WriteLine("after db");
    return users;
  }
  public User? GetUserById(int id)
  {
    return _db.Users.FirstOrDefault(u => u.Id == id);
  }
  public User Create(string name)
  {
    var user = new User { Name = name };
    _db.Users.Add(user);
    _db.SaveChanges();
    return user;
  }

  public bool Update(int id, string name)
  {
    var user = _db.Users.FirstOrDefault(u => u.Id == id);
    if (user == null) return false;
    user.Name = name;
    _db.SaveChanges();
    return true;
  }

  public bool Delete(int id)
  {
    var user = _db.Users.FirstOrDefault(u => u.Id == id);
    if (user == null) return false;
    _db.Users.Remove(user);
    _db.SaveChanges();
    return true;
  }

}
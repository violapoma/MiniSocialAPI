using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

  public DbSet<User> Users { get; set; }
  public DbSet<Post> Posts { get; set; }
  public DbSet<Story> Stories { get; set; }

  //come sono collegate le risorse
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    //post ---< User
    modelBuilder.Entity<Post>() //sto confogurando la tabella dei post
      .HasOne(p => p.User) //un post ha un solo user
      .WithMany(u => u.Posts) //uno user ha molti post
      .HasForeignKey(p => p.UserId) //la chiave esterna è userId
      .OnDelete(DeleteBehavior.Cascade); //se cancello user, cancella i post

    //story ---< User
    modelBuilder.Entity<Story>()
      .HasOne(s => s.User)
      .WithMany(u => u.Stories)
      .HasForeignKey(s => s.UserId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}
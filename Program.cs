using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

/* lifetime della DI
 * SINGLETON -> un'istanza per tutta l'app -> NO DB
 * SCOPED -> un'istanza per ogni richiesta HTTP -> PRO x DB e EF Core -> DbContext sempre SCOPED
 * TRANSIENT -> nuova istanza ogni volta -> usato raramente
*/
// builder.Services.AddSingleton<UserService>();
// builder.Services.AddSingleton<PostService>();
// builder.Services.AddSingleton<StoryService>();

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(opts =>
  opts.UseSqlite("Data Source=app.db"));

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<PostService>();
builder.Services.AddScoped<StoryService>();

var app = builder.Build();

//qui vanno i mw, ordine molto importante
app.UseMiddleware<ExceptionMW>();
app.UseMiddleware<LoggingMW>();
//app.UseMiddleware<RequestTimingMW>();
//app.UseMiddleware<MiniAuthMw>();

app.MapControllers();

app.MapGet("/test", () => "ok");

app.Run();

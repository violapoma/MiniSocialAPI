var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<PostService>();
builder.Services.AddSingleton<StoryService>();

builder.Services.AddControllers();

var app = builder.Build();

//qui avanno i mw, ordine molto importante
app.UseMiddleware<ExceptionMW>();
app.UseMiddleware<LoggingMW>();
app.UseMiddleware<RequestTimingMW>();
app.UseMiddleware<MiniAuthMw>();

app.MapControllers();

app.Run();

//esempio minimale; blocca le richieste senza header 
public class MiniAuthMw
{
  private readonly RequestDelegate _next;
  public MiniAuthMw(RequestDelegate next) { _next = next; }

  public async Task InvokeAsync(HttpContext ctx)
  {
    if (ctx.Request.Path.StartsWithSegments("/admin"))
    {
      if (!ctx.Request.Headers.ContainsKey("x-api-key"))
      {
        ctx.Response.StatusCode = 401;
        await _next(ctx);
        return;
      }
    }
    await _next(ctx);
  }
}
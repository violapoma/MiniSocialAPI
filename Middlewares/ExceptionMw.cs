//gestore di errori globale, li intercetta in tutta l'app
public class ExceptionMW
{
  private readonly RequestDelegate _next;
  public ExceptionMW(RequestDelegate next) { _next = next; }
  public async Task InvokeAsync(HttpContext ctx)
  {
    try { await _next(ctx); }
    catch (Exception ex)
    {
      Console.WriteLine($"[ERROR]: {ex.Message}");
      ctx.Response.StatusCode = 500;
      await ctx.Response.WriteAsync("Internal error");
    }
  }
}
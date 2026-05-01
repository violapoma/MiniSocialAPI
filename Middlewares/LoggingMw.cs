//LOG di richiesta in entrata e risposta in uscita
public class LoggingMW
{
  private readonly RequestDelegate _next;
  public LoggingMW(RequestDelegate next) { _next = next; }
  public async Task InvokeAsync(HttpContext ctx)
  {
    Console.WriteLine($"[LOG REQ] {ctx.Request.Method} {ctx.Request.Path}");
    await _next(ctx);
    Console.WriteLine($"[LOG RES] {ctx.Response.StatusCode}");
  }
}
//misura il tempo di ogni request, per gestire le performance
public class RequestTimingMW
{
  private readonly RequestDelegate _next;
  public RequestTimingMW(RequestDelegate next) { _next = next; }
  public async Task InvokeAsync(HttpContext ctx)
  {
    var start = DateTime.UtcNow;
    await _next(ctx);
    var elapsed = DateTime.UtcNow - start;
    Console.WriteLine($"[TIME]: {ctx.Request.Path} took {elapsed.TotalMilliseconds} ms");
  }
}
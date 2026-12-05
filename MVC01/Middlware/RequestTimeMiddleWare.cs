using System.Diagnostics;

namespace MVC01.MiddleWare
{
    public class RequestTimeMiddleWare
    {
        private readonly RequestDelegate next;

        public RequestTimeMiddleWare(RequestDelegate next)
        {
            this.next = next;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            var stop=Stopwatch.StartNew();
            await this.next.Invoke(context);
            stop.Stop();
            Console.WriteLine($"{context.Request.Path}--->{stop.ElapsedMilliseconds}");
        }
    }
}

namespace UserManagementApi.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestResponseLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine($"HTTP Method: {context.Request.Method}");
            Console.WriteLine($"Request Path: {context.Request.Path}");

            await _next(context);

            Console.WriteLine($"Response Status Code: {context.Response.StatusCode}");
        }
    }
}
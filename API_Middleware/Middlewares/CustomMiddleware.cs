namespace API_Middleware.Middlewares
{
    public class CustomMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            var firstStep = "FirstStep";

            await _next(httpContext);   // pass the request to next middleware      

            var secondStep = "SecondStep";
        }
    }
}

//using System.Security.Claims;
//using MePhim_BE_MTKPM.Services.Interfaces;

//namespace MePhim_BE_MTKPM.middlewares;

//public class JwtMiddleware
//{
//    private readonly RequestDelegate _next;

//    public JwtMiddleware(RequestDelegate next)
//    {
//        _next = next;
//    }

//    public async Task InvokeAsync(HttpContext context, IJwtService jwtService)
//    {
//        var token = ExtractToken(context);

//        if (!string.IsNullOrEmpty(token))
//        {
//            var principal = jwtService.ValidateToken(token);
//            if (principal != null)
//            {
//                context.User = principal;
//            }
//        }

//        await _next(context);
//    }

//    private static string? ExtractToken(HttpContext context)
//    {
//        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
//        if (authHeader != null && authHeader.StartsWith("Bearer "))
//            return authHeader["Bearer ".Length..].Trim();
//        return null;
//    }
//}

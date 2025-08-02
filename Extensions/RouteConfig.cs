
namespace IISStatsDashboard.Extensions
{
    public static class RouteConfig
    {
        public static void RegisterSystemRoutes(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapControllerRoute(
                name: "default",
                pattern: "{controller=Dashboard}/{action=Index}/{id?}")
                .WithStaticAssets();
        }
    }
}

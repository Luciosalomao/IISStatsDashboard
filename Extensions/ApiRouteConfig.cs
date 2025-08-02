namespace IISStatsDashboard.Extensions
{
    public static class ApiRouteConfig
    {
        public static void RegisterApiRoutes(this WebApplication app)
        {
            app.MapControllers(); 
        }
    }
}

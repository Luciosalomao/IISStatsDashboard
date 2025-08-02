namespace IISStatsDashboard.Models
{
    public class DashboardStatsViewModel
    {
        public int CurrentConnections { get; set; }  // Conexões ativas do IIS
        public int CpuUsage { get; set; }             // Uso de CPU
        public int AverageResponseTime { get; set; }  // Tempo médio de resposta

        public string[] MostAccessedUrls { get; set; }  // URLs mais acessadas
        public int ActiveConnections { get; set; }     // Nova propriedade para conexões ativas
    }
}


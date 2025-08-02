using System.Diagnostics;
using System.Threading.Tasks;

namespace IISStatsDashboard.Services
{
    public class IISStatsService
    {
        private readonly PerformanceCounter _activeConnections;
        private readonly PerformanceCounter _cpuUsage;
        private readonly PerformanceCounter _responseTime;

        public IISStatsService()
        {
            // Configuração segura dos contadores de desempenho
            _activeConnections = InitializePerformanceCounter("Web Service", "Current Connections", "_Total");
            _cpuUsage = InitializePerformanceCounter("Processor", "% Processor Time", "_Total");
            _responseTime = InitializePerformanceCounter("Web Service", "Average Response Time", "_Total");
        }

        // Método genérico para inicializar os contadores de desempenho com tratamento de erros
        private PerformanceCounter InitializePerformanceCounter(string categoryName, string counterName, string instanceName)
        {
            try
            {
                var counter = new PerformanceCounter(categoryName, counterName, instanceName);
                // Verifica se o contador é válido
                counter.NextValue();
                return counter;
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Erro ao inicializar o contador de desempenho: {ex.Message}");
                return null; // Retorna null caso o contador não possa ser inicializado
            }
        }

        // Método assíncrono para obter as conexões ativas
        public Task<float?> GetCurrentConnectionsAsync()
        {
            return Task.Run(() => GetCounterValue(_activeConnections));
        }

        // Método assíncrono para obter a utilização da CPU
        public Task<float?> GetCpuUsageAsync()
        {
            return Task.Run(() => GetCounterValue(_cpuUsage));
        }

        // Método assíncrono para obter o tempo médio de resposta
        public Task<float?> GetAverageResponseTimeAsync()
        {
            return Task.Run(() => GetCounterValue(_responseTime));
        }

        // Método auxiliar para pegar o valor do contador de forma segura
        private float? GetCounterValue(PerformanceCounter counter)
        {
            if (counter != null)
            {
                try
                {
                    return counter.NextValue();
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Erro ao obter valor do contador: {ex.Message}");
                    return null; // Retorna null caso haja algum erro ao obter o valor
                }
            }
            return null; // Retorna null caso o contador não tenha sido inicializado corretamente
        }
    }
}

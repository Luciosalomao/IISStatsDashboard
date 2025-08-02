
using IISStatsDashboard.Models;
using Microsoft.Extensions.Options;

namespace IISStatsDashboard.Services
{
    public class IISLogsService
    {

        private readonly string _logDirectory;
        public IISLogsService(IOptions<LogSettings> options)
        {
            _logDirectory = options.Value.LogDirectory;
        }

        public async Task<DashboardStatsViewModel> GetDashboardStatsAsync(int top = 10)
        {
            var urls = new List<string>();

            // Coletar todos os arquivos de log na pasta
            var logFiles = Directory.GetFiles(_logDirectory, "*.log");

            var tasks = new List<Task>();

            foreach (var file in logFiles)
            {
                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        // Usando FileShare.Read para permitir que o arquivo seja lido enquanto outro processo pode escrever nele
                        using (var reader = new StreamReader(file, System.Text.Encoding.UTF8, true))
                        {
                            string line;
                            while ((line = await reader.ReadLineAsync()) != null)
                            {
                                var columns = line.Split(' ');

                                // Aqui vamos pegar a URL (5ª coluna é geralmente a URL)
                                if (columns.Length > 4)
                                {
                                    var url = columns[4]; // URL

                                    // Verifique se é uma URL válida e não é um dado extra como "Services" ou "cs-method"
                                    if (Uri.IsWellFormedUriString(url, UriKind.RelativeOrAbsolute))
                                    {
                                        lock (urls)
                                        {
                                            urls.Add(url);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Erro ao acessar o arquivo {file}: {ex.Message}");
                    }
                }));
            }

            await Task.WhenAll(tasks);

            // Agrupa as URLs por contagem e retorna as mais acessadas
            return new DashboardStatsViewModel
            {
                // Converte a lista para um array de strings
                MostAccessedUrls = urls
                    .GroupBy(url => url)
                    .OrderByDescending(g => g.Count())
                    .Take(top)
                    .Select(g => g.Key)
                    .ToArray(),  // Converte para um array
                ActiveConnections = 0  // Aqui você pode inserir a lógica para contar as conexões ativas
            };
        }
    }
}

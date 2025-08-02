using IISStatsDashboard;
using IISStatsDashboard.Extensions;
using IISStatsDashboard.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<LogSettings>(builder.Configuration.GetSection("LogSettings"));
builder.Services.AddSingleton<IISStatsService>();
builder.Services.AddSingleton<IISLogsService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configuração do pipeline de requisição
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.RegisterSystemRoutes();
app.RegisterApiRoutes();

app.Run();

using AkademiQRapidApi.Configuration;
using AkademiQRapidApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<RapidApiOptions>(
    builder.Configuration.GetSection(RapidApiOptions.SectionName));

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<ICoinRankingService, CoinRankingService>();
builder.Services.AddHttpClient<IGasPriceService, GasPriceService>();
builder.Services.AddHttpClient<IWeatherService, WeatherService>();
builder.Services.AddHttpClient<ITastyService, TastyService>();
builder.Services.AddHttpClient<INewsService, NewsService>();
builder.Services.AddHttpClient<IImdbTop250Service, ImdbTop250Service>();
builder.Services.AddHttpClient<IYoutubeMp3Service, YoutubeMp3Service>();
builder.Services.AddHttpClient<IQuotesService, QuotesService>();
builder.Services.AddScoped<IHomeDashboardService, HomeDashboardService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

using AITextAdapter.Adapters;
using AITextAdapter.Core;
using AITextAdapter.VendorAPIs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//  ”ÃÌ· «·‹ Adaptees («·Œœ„«  «·Œ«—ÃÌ…) „⁄ HttpClient
builder.Services.AddHttpClient<SentimentAnalysisApi>();
builder.Services.AddHttpClient<TextSummarizationApi>();
builder.Services.AddHttpClient<LanguageTranslationApi>();

//  ”ÃÌ· «·‹ Adapters  Õ  «·Ê«ÃÂ… «·„ÊÕœ… IAIService
builder.Services.AddScoped<IAIService, SentimentAnalysisAdapter>();
builder.Services.AddScoped<IAIService, TextSummarizationAdapter>();
builder.Services.AddScoped<IAIService, LanguageTranslationAdapter>();

var app = builder.Build();

// Configure the HTTP request pipeline.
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
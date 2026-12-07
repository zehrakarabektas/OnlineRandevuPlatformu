using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using RandevuPlatformuUI.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRateLimiter(options=> {
    options.RejectionStatusCode=StatusCodes.Status429TooManyRequests;
    options.AddPolicy("TokenBucket",context=>{
        var key = context.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor";

        return RateLimitPartition.GetTokenBucketLimiter(
            partitionKey:key,
            factory: _ => new TokenBucketRateLimiterOptions
            {
                TokenLimit=5,
                TokensPerPeriod=2,
                ReplenishmentPeriod=TimeSpan.FromSeconds(30),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit=1,
            }
        );
    });

    options.OnRejected = async (ctx, token) =>
    {
        var http = ctx.HttpContext;
        var page = "/ratelimiting";  
    
        if (HttpMethods.IsGet(http.Request.Method) && http.Request.Headers.Accept.ToString().Contains("text/html"))
        {
            http.Response.Redirect(page);
            return;
        }
    
        await http.Response.WriteAsJsonAsync(new
        {
            message = "Çok fazla deneme yaptınız. Biraz bekleyip tekrar deneyin.",
            redirect = page
        }, token);
    };
});


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<BaererTokenHelpers>();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("RandevuApi", client =>
{
    client.BaseAddress=new Uri(builder.Configuration.GetConnectionString("ApiUrl")!);
}).AddHttpMessageHandler<BaererTokenHelpers>();

builder.Services.AddHttpClient("RandevuApiRefresh", client =>
{
    client.BaseAddress=new Uri(builder.Configuration.GetConnectionString("ApiUrl")!);
});

builder.Services.AddAuthentication("cookie")
    .AddCookie("cookie", options =>
    {
        options.Cookie.Name = "MyAuthCookie";
        options.LoginPath = "/giris";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

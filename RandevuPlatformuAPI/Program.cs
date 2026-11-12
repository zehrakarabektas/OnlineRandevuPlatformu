using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using System.Text;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Services;
using RandevuPlatformuAPI.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApiContext")));
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme=JwtBearerDefaults.AuthenticationScheme;
    
}).AddJwtBearer(options=>
{
    options.RequireHttpsMetadata=false;
    options.SaveToken=true;
    options.TokenValidationParameters=new TokenValidationParameters{
        ValidIssuer=builder.Configuration["TokenSettings:Issuer"],
        ValidAudience=builder.Configuration["TokenSettings:Audience"],
        IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["TokenSettings:Key"]!)),
        ValidateIssuer=true,
        ValidateAudience=true,
        ValidateLifetime=true,
        ValidateIssuerSigningKey=true,
    };
}
);
builder.Services.AddAuthorization();//kimlik için eklendim entegre etmedin daha
builder.Services.AddControllers();


builder.Services.AddScoped<IAuthService,AuthService>();
builder.Services.AddScoped<ITokenService,TokenService>();
builder.Services.AddScoped<IBusinessService,BusinessService>();
builder.Services.AddScoped<IHashService,HashService>();
builder.Services.AddScoped<IPasswordHasher<User>,PasswordHasher<User>>();
builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IAppointmentService,AppointmentService>();
builder.Services.AddScoped<TimeService>();
builder.Services.AddScoped<IServiceServices,ServiceServices>();
builder.Services.AddScoped<IStaffServices,StaffServices>();
builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IMailService,MailService>();
builder.Services.AddScoped<ICustomerService,CustomerService>();

var app = builder.Build();


using(var scope=app.Services.CreateAsyncScope())
{
    
    var services=scope.ServiceProvider;
    try
    {
        var context=services.GetRequiredService<ApiContext>();
        var hasher=services.GetRequiredService<IHashService>();
        var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
        {
            await context.Database.MigrateAsync(); 
        }
        Console.WriteLine("seede gonderilcek");
        await SeedData.DatabaseAddSeed(context,hasher);
        Console.WriteLine("Veri tabanı hazır.");
    }
    catch (Exception ex)
    {
        var logger=services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex,"Hata oluştu");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.UseAuthentication();
app.UseAuthorization();


app.Run();



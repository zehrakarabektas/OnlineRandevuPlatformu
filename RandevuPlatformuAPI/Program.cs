using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using RandevuPlatformuAPI.Data;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using System.Text;
using RandevuPlatformuAPI.Services.Interfaces;
using RandevuPlatformuAPI.Services;
using RandevuPlatformuAPI.Entities;
using Microsoft.OpenApi;
using RandevuPlatformuAPI.Services.Availability;
using RandevuPlatformuAPI.Services.Availability.AvailabilityRules;
using RandevuPlatformuAPI.Hubs;
using RandevuPlatformuAPI.Background;
using RandevuPlatformuAPI.Templates;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ApiContext")));
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Login'den aldığın token'ı yapıştır (başına Bearer yazma)"
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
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
        LifetimeValidator=(notBefore,expires,securityToken,tokenValidationParameters) => expires!=null ? expires> DateTime.UtcNow :false
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var token = context.Request.Query["access_token"];
            if (!string.IsNullOrEmpty(token) && context.HttpContext.Request.Path.StartsWithSegments("/SignalRHub"))
                context.Token = token;
            return Task.CompletedTask;
        }
    };
}
);

builder.Services.AddAuthorization();//kimlik için eklendim entegre etmedin daha
builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(x => x.Value!.Errors.Count > 0)
            .ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        var first = errors.Values.SelectMany(v => v).FirstOrDefault() ?? "Gönderilen bilgiler geçersiz.";

        return new BadRequestObjectResult(new { message = first, errors });
    };
});


builder.Services.AddScoped<IAuthService,AuthService>();
builder.Services.AddScoped<ITokenService,TokenService>();
builder.Services.AddScoped<IBusinessService,BusinessService>();
builder.Services.AddScoped<IHashService,HashService>();
builder.Services.AddScoped<IPasswordHasher<User>,PasswordHasher<User>>();
builder.Services.AddScoped<IAppointmentService,AppointmentService>();
builder.Services.AddScoped<TimeService>();
builder.Services.AddScoped<IServiceServices,ServiceServices>();
builder.Services.AddScoped<IStaffServices,StaffServices>();
builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IMailService,MailService>();
builder.Services.AddScoped<ICustomerService,CustomerService>();
builder.Services.AddScoped<IWorkingHoursService,WorkingHoursService>();
builder.Services.AddScoped<ITimeOffsService,TimeOffsService>();
builder.Services.AddScoped<IEmailLogsService,EmailLogsService>();
builder.Services.AddScoped<IDiscountService, DiscountService>();

builder.Services.AddScoped<AppointmentRules>();
builder.Services.AddScoped<TimeOffRules>();
builder.Services.AddScoped<TimeSlotRules>();
builder.Services.AddScoped<WorkingHoursRules>();
builder.Services.AddScoped<CustomerRules>(); 
builder.Services.AddScoped<IAvailabilityChains,AvailabilityChains>();

builder.Services.AddHostedService<EmailBackground>();

builder.Services.Configure<HostOptions>(options=>
{
    options.ServicesStartConcurrently=true;
    options.ServicesStopConcurrently=true;
});

builder.Services.AddCors(option=>
{
    option.AddPolicy("CorsPolicy", builder =>
    {
        builder.AllowAnyHeader()
               .AllowAnyMethod()
               .SetIsOriginAllowed((host) =>true)
               .AllowCredentials();

    });
});
builder.Services.AddSignalR();

builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddProblemDetails();
MailTemplates.UiBaseUrl = builder.Configuration["UiBaseUrl"]!.TrimEnd('/');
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
app.UseCors("CorsPolicy");
app.UseExceptionHandler();
//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<SignalRHub>("/signalrHub");
app.Run();



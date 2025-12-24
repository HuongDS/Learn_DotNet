using FluentValidation;
using FluentValidation.AspNetCore;
using Hangfire;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OfficeOpenXml;
using Serilog;
using ToDoApp.Application.ActionFilters;
using ToDoApp.Application.Dtos;
using ToDoApp.Application.MapperProfile;
using ToDoApp.Application.Middleware;
using ToDoApp.Application.Services;
using ToDoApp.Application.Services.CacheService;
using ToDoApp.Domain.AppsettingsConfigurations;
using ToDoApp.Domain.Entities;
using ToDoApp.Infrastructure;
using TodoWeb.DataAccess.Repositories;
//using ToDoApp.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. 

builder.Services.AddControllers(option =>
{
    option.Filters.Add<TestFilter>();
});

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TodoApp",
        Version = "v1",
        Description = "TodoApp API"
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Please enter a token",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = "Bearer"
        }
    };

    option.AddSecurityDefinition("Bearer", securityScheme);

    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {securityScheme, new string[]{ } }
    });
});

string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<IApplicationDbContext, ApplicationDbContext>(option =>
{
    option.UseSqlServer(connectionString);
});
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddTransient<IGuidGenarator, GuidGenarator>();
builder.Services.AddSingleton<ISingletonGenerator, SingletonGenerator>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddTransient<GuidData>();
builder.Services.AddScoped<ISchoolService, SchoolService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICourseStudentService, CourseStudentService>();
builder.Services.AddScoped<IQuestionService, QuestionService>();
builder.Services.AddScoped<ITestService, TestService>();
builder.Services.AddScoped<ISubmitService, SubmitService>();
builder.Services.AddAutoMapper(typeof(TodoProfile));
builder.Services.AddSingleton<LogMiddleware>();
builder.Services.AddSingleton<RateLimitMiddleware>();
builder.Services.AddSingleton<ICacheService, CacheService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<GenericRepository<Course>>();
builder.Services.AddScoped<IGenericRepository<Course>, CacheRepository<Course>>(serviceprovider =>
{
    return new CacheRepository<Course>(
            serviceprovider.GetRequiredService<ApplicationDbContext>(),
            serviceprovider.GetRequiredService<GenericRepository<Course>>(),
            serviceprovider.GetRequiredService<IMemoryCache>()
        );
});
builder.Services.AddMemoryCache();
//builder.Services.AddSingleton<LogFilter>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromSeconds(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
//                {
//                    options.Cookie.HttpOnly = true;
//                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
//                    options.ExpireTimeSpan = TimeSpan.FromSeconds(30);
//                    options.SlidingExpiration = true;

//                    options.Events = new CookieAuthenticationEvents
//                    {
//                        OnRedirectToLogin = context =>
//                        {
//                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
//                            return Task.CompletedTask;
//                        },
//                        OnRedirectToAccessDenied = context =>
//                        {
//                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
//                            return Task.CompletedTask;
//                        }
//                    };

//                });

var fileInformation = builder.Configuration.GetSection("FileInformation");

builder.Services.Configure<FileInformation>(fileInformation);

var jwtSettings = builder.Configuration.GetSection("JwtSettings");

builder.Services.Configure<JwtSettings>(jwtSettings);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(jwtSettings["SecretKey"])),
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"]
    };
});


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Warning()
    .WriteTo.File(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt"),
    rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

ExcelPackage.License.SetNonCommercialPersonal("HuongDS");

builder.Services.AddHangfire(x => x.UseSqlServerStorage(connectionString));

builder.Services.AddHangfireServer();

// DI Containers, IServiceProvider(Singleton)

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseExceptionHandler("/Error");

app.UseHttpsRedirection();

app.UseSession();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.UseCors(option => option.WithOrigins("http://localhost:3000").AllowAnyMethod().AllowAnyHeader());

//app.Use(async (context, next) =>
//{
//    Console.WriteLine("Request to middleware 1");
//    await next(context);
//    Console.WriteLine("Response to middleware 1");
//});

//app.Use(async (context, next) =>
//{
//    Console.WriteLine("Request to middleware 2");
//    await next(context);
//    Console.WriteLine("Response to middleware 2");
//});

app.UseMiddleware<RateLimitMiddleware>();

app.UseMiddleware<LogMiddleware>();

app.UseHangfireDashboard();

RecurringJob.AddOrUpdate("Test Job", () => Console.WriteLine("Hello, Recurring Job!"), Cron.Minutely);

app.Run();

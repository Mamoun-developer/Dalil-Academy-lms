using DalilAcademy.Api.Middlware;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Security;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.Settings;
using DalilAcademy.Core.Validators;
using DalilAcadmy.Infra.Data;
using DalilAcadmy.Infra.Repository;
using DalilAcadmy.Infra.Security;
using DalilAcadmy.Infra.Service;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer(); // Add Swagger/OpenAPI support

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Version = "v1",
        Title = "Dalil Academy API",
        Description = "An ASP.NET Core Web API for managing courses in Dalil Academy.",
    });
}); // Configure Swagger/OpenAPI documentation

builder.Services.AddScoped<ICourseService, CourseService>(); // Register the CourseService for dependency injection
builder.Services.AddScoped<ICourseRepository, CourseRepository>(); // Register the CourseRepository for dependency injection
builder.Services.AddScoped<IStudentService, StudentService>(); // Register the StudentService for dependency injection
builder.Services.AddScoped<IStudentRepository, StudentRepository>(); // Register the StudentRepository for dependency injection
builder.Services.AddScoped<IInstructorRepository, InstructorRepository>();
builder.Services.AddScoped<IInstructorServices, InstructorService>();
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.Configure<PayPalSettings>(builder.Configuration.GetSection("PayPal"));

builder.Services.AddHttpClient<IPaymentGateway, PayPalPaymentGateway>(client =>
{
    var baseUrl = builder.Configuration["PayPal:BaseUrl"]!;
    client.BaseAddress = new Uri(baseUrl);
});
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IEnrollmentServices, EnrollmentService>();
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")); // Use PostgreSQL with the connection string from appsettings.json
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddValidatorsFromAssemblyContaining<CreateCourseDtoValidator>();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var jwt = builder.Configuration.GetSection("jwt").Get<JwtSetting>();
builder.Services.Configure<JwtSetting>(builder.Configuration.GetSection("jwt"));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    ValidIssuer = jwt.Issuer,
    ValidAudience = jwt.Audience,
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
    ClockSkew = TimeSpan.FromMinutes(1)

});

builder.Services.AddAuthorization();

var app = builder.Build(); //Line(_________________________________________________________________)

if (app.Environment.IsDevelopment()) // Enable Swagger only in development environment and allow it to be accessed from the root URL
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Dalil Academy API v1");
        options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();

app.UseAuthorization();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

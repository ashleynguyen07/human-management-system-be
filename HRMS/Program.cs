using System.Net;
using HRMS.DTOs; 
using HRMS.Model1s;
using HRMS.Repositories;
using HRMS.Services;
using HRMS.Services.Mappers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.OData.ModelBuilder;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configure OData
var modelBuilder = new ODataConventionModelBuilder();
modelBuilder.EntitySet<DepartmentDto>("Departments");
modelBuilder.EntitySet<EmployeeDto>("Employees");
modelBuilder.EntitySet<RecruitmentRequestDto>("RecruitmentRequests"); // Dòng 16 sẽ hết lỗi

builder.Services.AddControllers()
    .AddOData(options => options
        .Select()
        .Filter()
        .OrderBy()
        .Expand()
        .Count()
        .SetMaxTop(100)
        .AddRouteComponents("odata", modelBuilder.GetEdmModel()));

builder.Services.AddDbContext<HrmsContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("MyCnn"))
);

// Configure Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults
    .AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "HRMS.Auth";
options.Cookie.HttpOnly = true;
options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
options.Cookie.SameSite = SameSiteMode.Lax;
options.ExpireTimeSpan = TimeSpan.FromHours(8);
options.SlidingExpiration = true;
options.LoginPath = "/Auth/Login";
options.LogoutPath = "/Auth/Logout";
options.AccessDeniedPath = "/Auth/AccessDenied";
options.Events.OnRedirectToLogin = context =>
{
    context.Response.StatusCode = 401;
    return Task.CompletedTask;
};
    });

builder.Services.AddAuthorization();

// Add Session support
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// Register Repositories
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IRequestRecruitmentRepository, RequestRecruitmentRepository>();
// Recruitment plan repository
builder.Services.AddScoped<IRecruitmentPlanRepository, RecruitmentPlanRepository>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

// Register Services
builder.Services.AddScoped<IRecruitmentRequestService, RecruitmentRequestService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
// Dòng 44 VẪN SẼ BÁO LỖI. Đừng lo.
builder.Services.AddScoped<IRecruitmentRequestService, RecruitmentRequestService>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddSingleton<IOtpService, OtpService>();


// Recruitment plan service
builder.Services.AddScoped<IRecruitmentPlanService, RecruitmentPlanService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
        policy.WithOrigins("http://localhost:7126", "https://localhost:7126")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Mappers
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowReact");

app.UseHttpsRedirection();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();
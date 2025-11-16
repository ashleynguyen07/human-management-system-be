using HRMS.DTOs; 
using HRMS.Model1s;
using HRMS.Repositories;
using HRMS.Services;
using HRMS.Services.Mappers;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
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

// Register Repositories
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IRequestRecruitmentRepository, RequestRecruitmentRepository>();
// Recruitment plan repository
builder.Services.AddScoped<IRecruitmentPlanRepository, RecruitmentPlanRepository>();

// Register Services
builder.Services.AddScoped<IRecruitmentRequestService, RecruitmentRequestService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
// Dòng 44 VẪN SẼ BÁO LỖI. Đừng lo.
builder.Services.AddScoped<IRecruitmentRequestService, RecruitmentRequestService>();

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

app.UseAuthorization();

app.MapControllers();

app.Run();
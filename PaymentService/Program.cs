using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ✅ Add Database Connection (EF Core + SQL Server)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Register Repository (Dependency Injection)
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// ✅ Add Controllers
builder.Services.AddControllers();

// ✅ Enable Swagger (API testing UI)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ Enable Swagger in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ✅ Middleware
app.UseHttpsRedirection();

app.UseAuthorization();

// ✅ Map Controllers
app.MapControllers();

// ✅ Run Application
app.Run();
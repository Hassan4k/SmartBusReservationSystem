using Microsoft.EntityFrameworkCore;
using BookingService.Data;
using BookingService.Repositories;
using BookingService.Services;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<PaymentServiceClient>()
    .ConfigurePrimaryHttpMessageHandler(() =>
        new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        });
// ✅ DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Repositories
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

// ✅ External Services
builder.Services.AddHttpClient<PaymentServiceClient>();
builder.Services.AddHttpClient<NotificationServiceClient>();

// ✅ Controllers
builder.Services.AddControllers();

// ✅ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
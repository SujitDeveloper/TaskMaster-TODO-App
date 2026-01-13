using Microsoft.EntityFrameworkCore;
using ResignationAPI.Data;
using ResignationAPI.Repositories;
using ResignationAPI.Services.Email;
using ResignationAPI.Services.Portal;
using ResignationAPI.Services.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Settings
builder.Services.Configure<PortalSettings>(builder.Configuration.GetSection("Portal"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure DbContext
// - If SQL Server connection string is present, use SQL Server
// - Otherwise, fall back to EF InMemory so the API runs immediately
var defaultConn = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrWhiteSpace(defaultConn))
{
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(defaultConn));
}
else
{
    builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase("ResignationDb"));
}

// Register repositories
builder.Services.AddScoped<IResignationRepository, ResignationRepository>();

// Email + workflow services
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<IEmailTemplateFactory, EmailTemplateFactory>();
builder.Services.AddScoped<IEmailService, SmtpEmailService>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();

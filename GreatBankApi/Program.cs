using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(Database.ConnectionString));

// Register dependencies
builder.Services.AddScoped<
    IDatabaseConnectionFactory,
    DatabaseConnectionFactory>();

builder.Services.AddScoped<
    ICustomerRepository,
    CustomerRepository>();

builder.Services.AddScoped<
    IBankAccountRepository,
    BankAccountRepository>();

builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<BankAccountService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
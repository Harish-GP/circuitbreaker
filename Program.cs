using CircuitBreaker;
using CircuitBreaker.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("ExternalApi", client =>
{
    //test with example urls
    //client.BaseAddress = new Uri("https://localhost:7194/");
    //client.BaseAddress = new Uri("https://httpstat.us/");
    client.BaseAddress = new Uri("https://postman-echo.com/");
})
.AddPolicyHandler(HttpPolicies.GetCircuitBreakerPolicy()) 
.AddPolicyHandler(HttpPolicies.GetRetryPolicy())         
.AddPolicyHandler(HttpPolicies.GetTimeoutPolicy());

builder.Services.AddScoped<ExternalApiService>();
// Add services to the container.

builder.Services.AddControllers();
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

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

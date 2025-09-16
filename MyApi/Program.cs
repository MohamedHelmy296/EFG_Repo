using Dapper;
using Microsoft.Data.SqlClient;
using MyApi.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//    ?? "Server=HD-POOL1625;Database=test;Trusted_Connection=True;TrustServerCertificate=True;";


builder.Services.AddScoped<IProcessedRequestsRepository>(sp =>
    new RequestsRepository(sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnprocessedRequestsRepository>(sp =>
    new RequestsRepository(sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")));




var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseAuthorization();
app.MapControllers();
app.Run();








//using Microsoft.EntityFrameworkCore;
//using MyApi.data;

//var builder = WebApplication.CreateBuilder(args);

//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//    ?? "Server=HD-POOL1625;Database=test;Trusted_Connection=True;TrustServerCertificate=True;";




//// Add services to the container.
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
////builder.Services.UseSwaggerGen();
//builder.Services.AddSwaggerGen();


//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
////builder.Services.AddOpenApi();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    //app.MapOpenApi();
//}

////app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();

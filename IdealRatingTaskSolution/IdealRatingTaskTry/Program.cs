using BusinessLogic.PersonService.CompositePersonService;
using BusinessLogic.PersonService.DTOs;
using Domain;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var ConnectionString = builder.Configuration.GetConnectionString("DefaultConnectionString");
builder.Services.AddDbContext<DataContext>(Options => Options.UseSqlServer(ConnectionString));
builder.Services.Configure<CSVMatrial>(
    builder.Configuration.GetSection("CSVMatrial"));
// Add services to the container.
builder.Services.AddTransient<IPersonService, CompositePerson>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin",
        policy => policy
            .WithOrigins(builder.Configuration["FrontEndOrigin"]??"")
            .AllowAnyHeader()
            .AllowAnyMethod());
});
var app = builder.Build();
app.UseRouting();
app.UseCors("AllowOrigin");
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

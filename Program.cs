using Imprecion_Facturacion_Backend.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

var conexion = builder.Configuration.GetConnectionString("cn");
builder.Services.AddDbContext<BaseDbContext>(
    op => op.UseMySql(conexion, ServerVersion.Parse("5.7.24")));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddCors(options =>
{
    options.AddPolicy("Facturacion",

        credendicales =>
        {
            credendicales.WithOrigins("http://localhost:4200") // Especifica los orígenes permitidos
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseCors("Facturacion");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

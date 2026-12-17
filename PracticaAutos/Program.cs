using Microsoft.EntityFrameworkCore;
using PracticaAutos.Data;
using PracticaAutos.Repository;
using PracticaAutos.Repository.IRepository;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContext") ?? throw new InvalidOperationException("Connection string 'ApplicationDbContext' not found.");
//var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContext") ?? throw new InvalidOperationException("Connection string 'ApplicationDbContext' not found.");

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("ApiVentasAutos"));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Agregamos el repositorio
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IMarcaRepository, MarcaRepository>();
builder.Services.AddScoped<IVendedorRepository, VendedorRepository>();

var app = builder.Build();

//// Datos opcionales para probar solo el CRUD de Ventas sin otros endpoints.
//if (app.Environment.IsDevelopment() && app.Configuration.GetValue<bool>("Ventas:UsarDatosDemo"))
//{
//    using var scope = app.Services.CreateScope();
//    await VentasDatosDemo.Cargar(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
//}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Agregamos el automapper
//builder.Services.AddAutoMapper(typeof(PeliculasMapper));

app.UseAuthorization();

app.MapControllers();

app.Run();

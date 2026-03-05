using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJueves.Data;
using MvcCubosCarritoJueves.Repositories;
using MvcNetCoreUtilidades.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(); 

//BASE DE Datos con contexto CubosContext y repositorio RepositoryCubos
string connectionstring = builder.Configuration.GetConnectionString("MySqlCubos");
builder.Services.AddDbContext<CubosContext>(options =>
    options.UseMySQL(connectionstring));
builder.Services.AddTransient<RepositoryCubos>();

//Esto es para recoger el nombre del server y el puerto para crear la url de los ficheros subidos
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<HelperPathProvider>();

//Necesitamos Añadir el uso de session y caching
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cubos}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

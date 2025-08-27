var builder = WebApplication.CreateBuilder(args);


builder.Services.AddHttpClient("MyWebApi", client =>
{
    client.BaseAddress = new Uri("http://localhost:5085/"); // Cambia el puerto si tu API usa otro
});

// Agregar servicios MVC
builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // Activa el servicio de sesiones


var app = builder.Build();

// Configuración del pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession(); //Esto va ANTES de app.UseAuthorization()
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

using LoginApp.Data;
using LoginApp.Repositories;
using LoginApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Data access & business logic layers (previously all mixed inside LoginController)
builder.Services.AddSingleton<IUserRepository>(
    new UserRepository(builder.Configuration.GetConnectionString("DefaultConnection")!));
builder.Services.AddScoped<IAuthService, AuthService>();

// Sesión: IdleTimeout de 20 minutos (regla de negocio: control de inactividad)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Crea la base de datos, la tabla y los usuarios semilla si todavía no existen.
// Esto es lo que permite levantar el proyecto en CUALQUIER máquina con un solo
// "docker compose up", sin ejecutar el script .sql manualmente.
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var connectionString = app.Configuration.GetConnectionString("DefaultConnection")!;
    DbInitializer.Initialize(connectionString, logger);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// NOTA: se quitó UseHttpsRedirection() porque, dentro del contenedor, la app
// solo expone HTTP en el puerto 8080 (no hay certificado TLS configurado).
// Para un despliegue productivo real, se recomienda poner un reverse proxy
// (ej. Nginx o un Ingress) delante que sí maneje HTTPS.
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // IMPORTANTE: debe ir antes de UseAuthorization() y de MapControllerRoute

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}");

app.Run();

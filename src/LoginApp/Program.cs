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

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // IMPORTANTE: debe ir antes de UseAuthorization() y de MapControllerRoute

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Index}/{id?}");

app.Run();

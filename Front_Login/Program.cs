using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);


// --- SECCIÓN 1: CONFIGURAR SERVICIOS ---
// (Todo lo que empieza con builder.Services... va aquí)

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient(); // Cliente HTTP genérico

// Agregar servicios de sesión
builder.Services.AddDistributedMemoryCache(); // Requerido para sesiones
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración de la sesión
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


// --- NUESTRO SERVICIO DE API REST (ApiSalud) ---
// Configura un HttpClient que apunta a la base de tu API Spring Boot
builder.Services.AddHttpClient("ApiSalud", client =>
{
    // Base de tu API REST
    client.BaseAddress = new Uri("http://localhost:8080/api/");
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});
// --- FIN DE NUESTRO SERVICIO ---



// --- SECCIÓN 2: CONSTRUIR LA APP ---
// (app.Build() marca el fin de la configuración de servicios)
var app = builder.Build();


// --- SECCIÓN 3: CONFIGURAR EL PIPELINE ---
// (Todo lo que empieza con app... va aquí)

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Usar la sesión
app.UseSession();

app.MapControllerRoute(
    name: "default",
    // --- CAMBIO AQUÍ ---
    // Cambiamos "Home" o "Usuarios" por "Doctor"
    pattern: "{controller=Doctor}/{action=Index}/{id?}");

app.Run();


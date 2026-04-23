using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mantenimiento.UI.Data;
using Mantenimiento.Abstracciones.Interfaces.AD;
using Mantenimiento.Abstracciones.Interfaces.LN;
using Mantenimiento.AccesoADatos;
using Mantenimiento.LogicaDeNegocios;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IHalogenFillAD, HalogenFillAD>();
builder.Services.AddScoped<IHalogenFillLN, HalogenFillLN>();

// Identity + EF Core (para login)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Rutas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Rutas Identity (Login/Logout/Register)
app.MapRazorPages();

app.Run();
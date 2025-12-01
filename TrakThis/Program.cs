using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrakThis.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register services required for hashing
builder.Services.AddSingleton<IPasswordHasher<UserModel>, PasswordHasher<UserModel>>();

// Configurar o banco de dados PostgreSQL
// var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
    
//cookies de sessão
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "LoggedUser";
    options.DefaultSignInScheme = "LoggedUser";
}).AddCookie("LoggedUser", options =>
{
    options.Cookie.Name = "LoggedUser";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.LoginPath = "/User/Login";
    options.LogoutPath = "/User/Logout";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
});

builder.WebHost.UseWebRoot("wwwroot");

var app = builder.Build();

/*TEMPORARY, FIXES THE PATHS TO THE IMAGE FILES WHEN NEEDED, BUT DURING THAT EXECUTION GENERATES ERROR WITH DATETIME FOR SOME REASON
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<AppDbContext>();
    var env = services.GetRequiredService<IWebHostEnvironment>();

    var migrator = new ImageMigrationTool();
    await migrator.MigrateImagePaths(dbContext, env);
}
*/

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("AllowAll");
app.UseRouting();

Console.WriteLine("Esquema de autenticação configurado: " + app.Services.GetRequiredService<IAuthenticationSchemeProvider>().GetAllSchemesAsync().Result.Select(s => s.Name).Aggregate((a, b) => a + ", " + b));
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "listDetails",
    pattern: "lists/{username}/{listname}",
    defaults: new { controller = "List", action = "Details" }
);

app.Run();




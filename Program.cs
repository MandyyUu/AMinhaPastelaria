using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Login.Data;
using Login.Services;
  
var builder = WebApplication.CreateBuilder(args);
 
// 1. Configurar DbContext com SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
 
// 2. Registar os serviços do Identity
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Regras simplificadas para facilitações em ambiente de aula
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 4;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedEmail = true;
    options.User.RequireUniqueEmail = true;
 })
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

// 3. Registar o serviço de Email
builder.Services.AddScoped<IEmailSender, EmailSender>();

builder.Services.AddControllersWithViews();
 
var app = builder.Build();

// Automatically run database migrations on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        dbContext.Database.Migrate();
        Console.WriteLine("Database migrations executed successfully.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error executing migrations: {ex.Message}");
        throw;
    }
}
 
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
 
app.UseHttpsRedirection();
app.UseStaticFiles();
 
app.UseRouting();
 
// 3. ATENÇÃO À ORDEM: Autenticação ANTES da Autorização
app.UseAuthentication();
app.UseAuthorization();
 
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
 
app.Run();

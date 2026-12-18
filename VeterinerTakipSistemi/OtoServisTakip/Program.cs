using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerTakipSistemi.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<VeterinerTakipSistemi.Services.RandevuService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.ExecuteSqlRawAsync(@"
        IF COL_LENGTH('dbo.AsiKayitlari', 'Durum') IS NULL
            ALTER TABLE dbo.AsiKayitlari ADD Durum nvarchar(max) NOT NULL DEFAULT N'Bekliyor';
        IF COL_LENGTH('dbo.AsiKayitlari', 'Notlar') IS NULL
            ALTER TABLE dbo.AsiKayitlari ADD Notlar nvarchar(250) NULL;
        IF COL_LENGTH('dbo.Veterinerler', 'VerebildigiHizmetler') IS NULL
            ALTER TABLE dbo.Veterinerler ADD VerebildigiHizmetler nvarchar(250) NULL;
    ");
}

await DbSeeder.SeedAsync(app.Services);
app.MapMcp("/mcp").RequireAuthorization();
app.Run();
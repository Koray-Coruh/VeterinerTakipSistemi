using Microsoft.AspNetCore.Identity;
using VeterinerTakipSistemi.Models;

namespace VeterinerTakipSistemi.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            string[] roller = { "Admin", "Veteriner", "Uye" };
            foreach (var rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                    await roleManager.CreateAsync(new IdentityRole(rol));
            }

            var adminEmail = "B241210080@sakarya.edu.tr";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "sau");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            if (!context.Hizmetler.Any())
            {
                context.Hizmetler.AddRange(
                    new Hizmet { Ad = "Genel Muayene", Aciklama = "Detaylı fiziksel kontrol", SureDakika = 30, Ucret = 600 },
                    new Hizmet { Ad = "Karma Aşı", Aciklama = "Yıllık koruyucu aşı uygulaması", SureDakika = 20, Ucret = 850 },
                    new Hizmet { Ad = "Kuduz Aşısı", Aciklama = "Zorunlu kuduz aşısı", SureDakika = 15, Ucret = 500 }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Veterinerler.Any())
            {
                context.Veterinerler.AddRange(
                    new Veteriner
                    {
                        AdSoyad = "Dr. Ahmet Yılmaz",
                        UzmanlikAlani = "Cerrahi",
                        BaslangicSaati = new TimeSpan(9, 0, 0),
                        BitisSaati = new TimeSpan(18, 0, 0)
                    },
                    new Veteriner
                    {
                        AdSoyad = "Dr. Zeynep Kaya",
                        UzmanlikAlani = "Dahiliye ve Aşı",
                        BaslangicSaati = new TimeSpan(10, 0, 0),
                        BitisSaati = new TimeSpan(19, 0, 0)
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
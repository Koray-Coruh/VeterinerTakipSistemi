using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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

            // Admin hesabi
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

            // Ornek Veteriner hesabi (sunumda Veteriner rolunu test etmek icin)
            var vetEmail = "veteriner@sakarya.edu.tr";
            var vetUser = await userManager.FindByEmailAsync(vetEmail);
            if (vetUser == null)
            {
                vetUser = new IdentityUser
                {
                    UserName = vetEmail,
                    Email = vetEmail,
                    EmailConfirmed = true
                };

                var vetResult = await userManager.CreateAsync(vetUser, "sau");
                if (vetResult.Succeeded)
                    await userManager.AddToRoleAsync(vetUser, "Veteriner");
            }

            if (!context.Hizmetler.Any())
            {
                context.Hizmetler.AddRange(
                    new Hizmet { Ad = "Genel Muayene", Aciklama = "Kapsamlı fiziksel kontrol ve ateş ölçümü", SureDakika = 30, Ucret = 650 },
                    new Hizmet { Ad = "Karma Aşı", Aciklama = "Yıllık koruyucu karma aşı uygulaması", SureDakika = 20, Ucret = 900 },
                    new Hizmet { Ad = "Kuduz Aşısı", Aciklama = "Yasal zorunlu kuduz aşısı ve pasaport kaydı", SureDakika = 15, Ucret = 550 },
                    new Hizmet { Ad = "Diş Taşı Temizliği", Aciklama = "Ultrasonik ağız ve diş bakımı", SureDakika = 45, Ucret = 1400 }
                );
                await context.SaveChangesAsync();
            }

            if (!context.Veterinerler.Any())
            {
                context.Veterinerler.AddRange(
                    new Veteriner
                    {
                        UserId = vetUser.Id,
                        AdSoyad = "Dr. Selim Karahan",
                        UzmanlikAlani = "Cerrahi ve Küçük Hayvan",
                        VerebildigiHizmetler = "Genel Muayene, Karma Aşı, Diş Taşı Temizliği",
                        BaslangicSaati = new TimeSpan(9, 0, 0),
                        BitisSaati = new TimeSpan(18, 0, 0)
                    },
                    new Veteriner
                    {
                        AdSoyad = "Dr. Elif Aksoy",
                        UzmanlikAlani = "Dahiliye ve Koruyucu Hekimlik",
                        VerebildigiHizmetler = "Genel Muayene, Karma Aşı, Kuduz Aşısı",
                        BaslangicSaati = new TimeSpan(10, 0, 0),
                        BitisSaati = new TimeSpan(19, 0, 0)
                    }
                );
                await context.SaveChangesAsync();
            }
            else
            {
                // Mevcut veritabaninda ilk hekimin UserId'si bos ise ornek veteriner hesabina bagla
                var ilkVet = await context.Veterinerler.OrderBy(v => v.Id).FirstOrDefaultAsync();
                if (ilkVet != null && string.IsNullOrEmpty(ilkVet.UserId))
                {
                    ilkVet.UserId = vetUser.Id;
                    if (string.IsNullOrWhiteSpace(ilkVet.VerebildigiHizmetler))
                        ilkVet.VerebildigiHizmetler = "Genel Muayene, Karma Aşı, Kuduz Aşısı";
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
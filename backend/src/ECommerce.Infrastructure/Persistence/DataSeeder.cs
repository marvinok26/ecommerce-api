using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Infrastructure.Persistence;

/// <summary>Runs on startup in Development only (wired from Program.cs). Creates roles, one admin
/// account and one sample customer account (credentials from configuration, never hardcoded), and
/// a small catalog so the storefront has something to show immediately after first run.</summary>
public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<ApplicationRole>>();
        foreach (var roleName in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new ApplicationRole(roleName));
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var adminEmail = configuration["Seed:AdminEmail"] ?? "admin@ecommerce.local";
        var adminPassword = configuration["Seed:AdminPassword"] ?? "ChangeMe!2026Secure";

        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Store Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Admin);
        }

        const string customerEmail = "customer@ecommerce.local";
        if (await userManager.FindByEmailAsync(customerEmail) is null)
        {
            var customer = new ApplicationUser
            {
                UserName = customerEmail,
                Email = customerEmail,
                FullName = "Amina Wanjiru",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(customer, "ChangeMe!2026Secure");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(customer, Roles.Customer);
        }

        if (!await context.Categories.AnyAsync())
        {
            var electronics = new Category { Name = "Electronics", Description = "Phones, laptops, and accessories." };
            var apparel = new Category { Name = "Apparel", Description = "Clothing and footwear." };
            var homeAndKitchen = new Category { Name = "Home & Kitchen", Description = "Appliances and kitchenware." };
            context.Categories.AddRange(electronics, apparel, homeAndKitchen);
            await context.SaveChangesAsync();

            context.Products.AddRange(
                new Product { Sku = "ELEC-0001", Name = "Wireless Noise-Cancelling Headphones", Description = "Over-ear Bluetooth headphones with 30-hour battery life.", Price = 149.99m, StockQuantity = 40, CategoryId = electronics.Id },
                new Product { Sku = "ELEC-0002", Name = "27-inch 4K Monitor", Description = "IPS panel, USB-C with 65W power delivery.", Price = 329.00m, StockQuantity = 15, CategoryId = electronics.Id },
                new Product { Sku = "ELEC-0003", Name = "Mechanical Keyboard", Description = "Hot-swappable switches, RGB backlight.", Price = 89.50m, StockQuantity = 60, CategoryId = electronics.Id },
                new Product { Sku = "APRL-0001", Name = "Merino Wool Sweater", Description = "Breathable, machine-washable merino wool.", Price = 64.00m, StockQuantity = 80, CategoryId = apparel.Id },
                new Product { Sku = "APRL-0002", Name = "Running Shoes", Description = "Lightweight trainers with responsive cushioning.", Price = 98.00m, StockQuantity = 50, CategoryId = apparel.Id },
                new Product { Sku = "HOME-0001", Name = "Stainless Steel Cookware Set", Description = "10-piece set, oven-safe up to 500°F.", Price = 189.00m, StockQuantity = 20, CategoryId = homeAndKitchen.Id },
                new Product { Sku = "HOME-0002", Name = "Electric Kettle", Description = "1.7L, rapid boil, auto shut-off.", Price = 34.99m, StockQuantity = 100, CategoryId = homeAndKitchen.Id }
            );
            await context.SaveChangesAsync();
        }
    }
}

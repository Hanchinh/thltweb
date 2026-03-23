using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tien_Final_2237.Data;
using Tien_Final_2237.Models;
using Tien_Final_2237.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình kết nối SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Identity using ApplicationUser - relax password rules for simple passwords
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    // Relax password requirements
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6; // keep a minimal length
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

builder.Services.AddRazorPages();

builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

// Seed default roles and admin user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Ensure Admin role exists
        var adminRole = "Admin";
        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            await roleManager.CreateAsync(new IdentityRole(adminRole));
        }

        // Ensure User role exists
        var userRole = "User";
        if (!await roleManager.RoleExistsAsync(userRole))
        {
            await roleManager.CreateAsync(new IdentityRole(userRole));
        }

        // Ensure default admin user exists
        var adminEmail = builder.Configuration["AdminSettings:Email"] ?? "admin@example.com";
        var adminPassword = builder.Configuration["AdminSettings:Password"] ?? "Admin@123";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "User"
            };
            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, adminRole);
            }
        }

        // Seed a test regular user so you can log in immediately
        var testUserEmail = builder.Configuration["TestUser:Email"] ?? "user@example.com";
        var testUserPassword = builder.Configuration["TestUser:Password"] ?? "123456789";
        var testUser = await userManager.FindByEmailAsync(testUserEmail);
        if (testUser == null)
        {
            testUser = new ApplicationUser
            {
                UserName = testUserEmail,
                Email = testUserEmail,
                EmailConfirmed = true,
                FirstName = "Test",
                LastName = "User"
            };
            var tuResult = await userManager.CreateAsync(testUser, testUserPassword);
            if (tuResult.Succeeded)
            {
                await userManager.AddToRoleAsync(testUser, userRole);
                Console.WriteLine($"Seeded test user: {testUserEmail} / {testUserPassword}");
            }
            else
            {
                Console.WriteLine("Failed to create test user:");
                foreach (var err in tuResult.Errors) Console.WriteLine(err.Description);
            }
        }
        else
        {
            Console.WriteLine($"Test user already exists: {testUserEmail}");
        }
    }
    catch (Exception ex)
    {
        // Logging could be added here
        Console.WriteLine("Error seeding roles/users: " + ex.Message);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseRouting();

// Session middleware must be before authentication/authorization if session used in identity-related flows
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Map attribute-routed API controllers
app.MapControllers();

// Map Razor Pages first so /Identity pages are handled before controller area routes
app.MapRazorPages();

// Map area route for Admin
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
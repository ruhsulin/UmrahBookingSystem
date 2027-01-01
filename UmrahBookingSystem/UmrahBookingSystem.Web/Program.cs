using Microsoft.EntityFrameworkCore;
using UmrahBookingSystem.Application.DependencyInjection;
using UmrahBookingSystem.Infrastructure.DependencyInjection;
using UmrahBookingSystem.Infrastructure.Persistence.Context;
using UmrahBookingSystem.Infrastructure.Persistence.Seed;
using UmrahBookingSystem.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true); 
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddWebAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
    await AdminSeeder.SeedAsync(scope.ServiceProvider);
}

// 1. Errors (wraps everything). The address and the error code stay, only the page changes.
app.UseExceptionHandler("/Home/Error");
app.UseStatusCodePagesWithReExecute("/Home/StatusPage/{0}");

//  2. HTTPS (security first) - Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// 3. Static files (serve CSS/JS/images without routing)
app.MapStaticAssets(); // files known at build time like: css, js, lib
app.UseStaticFiles(); // files added at runtime like: wwwroot/uploads

// 4. Routing (figure out which controller)
app.UseRouting();

// 5. Authentication (who are you?)
app.UseAuthentication();

// 6. Authorization (do you have permission?)
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// A wrong address: "Page not found" for everyone, also without login.
app.MapFallback("{**path}", context =>
{
    context.Response.StatusCode = StatusCodes.Status404NotFound;
    return Task.CompletedTask;
}).AllowAnonymous();

app.Run();

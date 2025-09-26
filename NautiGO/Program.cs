using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NautiGO.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<NautiGOContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("NautiGOContext") ?? throw new InvalidOperationException("Connection string 'NautiGOContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

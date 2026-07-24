using Microsoft.EntityFrameworkCore;
using BloodBankApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Register MVC (controllers + views)
builder.Services.AddControllersWithViews();

// Register the scaffolded DbContext, pointed at BloodBankDB via the connection string
builder.Services.AddDbContext<BloodBankDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BloodBankDBConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Donor}/{action=Index}/{id?}");

app.Run();

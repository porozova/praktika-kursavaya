using Bailiffs.Application.Services;
using Microsoft.EntityFrameworkCore;
using Bailiffs.Domain;
using Bailiffs.Persistence;

var builder = WebApplication.CreateBuilder(args);

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IBailiffService, BailiffService>();
builder.Services.AddScoped<IDebtorService, DebtorService>();
builder.Services.AddScoped<IDebtorPropertyService, DebtorPropertyService>();
builder.Services.AddScoped<IEnforcementActionService, EnforcementActionService>();
builder.Services.AddScoped<IEnforcementCaseService, EnforcementCaseService>();


var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseDeveloperExceptionPage();
}
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

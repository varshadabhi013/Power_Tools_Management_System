using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// ✅ MVC
builder.Services.AddControllersWithViews();

// ✅ SESSION (IMPORTANT for Login)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // session time
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ✅ ERROR HANDLING
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ✅ MIDDLEWARE
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ✅ SESSION USE (VERY IMPORTANT)
app.UseSession();

// ❌ Authentication abhi use nahi kar rahe (simple login hai)

// ✅ ROUTING
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Login}/{id?}"
);

// 🚀 RUN
app.Run();
var builder = WebApplication.CreateBuilder(args);

// 🔹 MVC
builder.Services.AddControllersWithViews();

// 🔐 SESSION
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// 🔹 ERROR HANDLING
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 🔹 HTTPS + STATIC FILES
app.UseHttpsRedirection();
app.UseStaticFiles();

// 🔹 ROUTING
app.UseRouting();

// 🔐 SESSION
app.UseSession();

// 🔹 AUTH
app.UseAuthorization();


// ✅ 🔥 RUTA SPECIALĂ PENTRU /Admin
app.MapControllerRoute(
    name: "admin-root",
    pattern: "Admin",
    defaults: new { controller = "Admin", action = "Dashboard" }
);

// 🔹 RUTA DEFAULT
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

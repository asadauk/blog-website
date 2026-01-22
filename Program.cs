using Fitness_Info.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("constr")));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(option =>
{
    option.Password.RequireNonAlphanumeric = false;
    option.Password.RequireDigit = false;
    option.Password.RequireUppercase = false;
    option.Password.RequireLowercase = false;
    option.Password.RequiredLength = 6;
}).AddEntityFrameworkStores<AppDbContext>();
builder.Services.ConfigureApplicationCookie(option =>
{
    option.LoginPath = "/Auth/Login";
    option.AccessDeniedPath = "/Auth/AccessDenied";
    option.ExpireTimeSpan = TimeSpan.FromDays(7);
    option.SlidingExpiration = true;
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var _userManger = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var _rolemanger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string AdmainEmail = "admin@gmail.com";
    string AdminPassword = "Admin@1210";
    var ExistAdminRole = await _rolemanger.FindByNameAsync("Admin");
    if (ExistAdminRole == null)
    {
        await _rolemanger.CreateAsync(new IdentityRole("Admin"));
    }
    var ExistingAdminUser = await _userManger.FindByEmailAsync(AdmainEmail);
    if (ExistingAdminUser == null)
    {
        var adminUser = new IdentityUser { UserName = AdmainEmail, Email = AdmainEmail };
        await _userManger.CreateAsync(adminUser,AdminPassword);
        await _userManger.AddToRoleAsync(new IdentityUser { UserName = AdmainEmail, Email = AdmainEmail }, "Admin");
    }
    
}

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
    pattern: "{controller=Post}/{action=Index}/{id?}");

app.Run();

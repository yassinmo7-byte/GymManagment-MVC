
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_GYM_WEB.Contexts;
using MVC_GYM_WEB.IServices;
using MVC_GYM_WEB.Profiles;
using MVC_GYM_WEB.Repositories.Classes;
using MVC_GYM_WEB.Repositories.Interfaces;
using MVC_GYM_WEB.Services;


var builder = WebApplication.CreateBuilder(args);

// 1. Register Services
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();


builder.Services.AddAutoMapper(cfg => cfg.AddProfile(new MappingProfile()));

//Auto Check the ForgeryToken
builder.Services.AddControllersWithViews(o =>
{

    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddDbContext<GymDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});







// 2. Build Application
var app = builder.Build();

// 3. Configure HTTP Request Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// 4. Run Application
app.Run();

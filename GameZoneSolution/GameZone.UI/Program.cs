using GameZone.Core.Domain.IdentityEntities;
using GameZone.Core.Domain.RepositoryContracts;
using GameZone.Core.ServiceContracts;
using GameZone.Core.Services;
using GameZone.Infrastructure.Data.DBContext;
using GameZone.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var ConnectionString = builder.Configuration.GetConnectionString("constr") ?? throw new InvalidOperationException("Connection string 'constr' not found !");
// 1 - get connection string from appsettings.json
// connection string is a string that contains information about how to connect to a database
// 2- appsettings.json file contains the connection string named "constr" and constr is used to connect to the database

builder.Services.AddDbContext<ApplicationDbContext>(options => // This means that you register the ApplicationDbContext class inside Dependency Injection
                                                               // so that you can use it anywhere via Constructor Injection 
options.UseSqlServer(ConnectionString)); // use sql server database with the connection string

builder.Services.AddScoped<IGamesService, GamesService>();
builder.Services.AddScoped<IGamesRepository, GamesRepository>();

builder.Services.AddScoped<ICategoriesService, CategoriesService>();
builder.Services.AddScoped<ICategoriesRepository, CategoriesRepository>();

builder.Services.AddScoped<IDevicesService, DevicesService>();
builder.Services.AddScoped<IDevicesRepository, DevicesRepository>();

builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();

// add identity service into the Ioc container 
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequiredLength = 5;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = true;
    options.Password.RequireDigit = false;
    options.Password.RequiredUniqueChars = 3; // atleast 3 unique characters AB12AB 
}) 
    // When dealing with users (Users), use a class called ApplicationUser When dealing with roles (Roles), use a class called ApplicationRole 
    .AddEntityFrameworkStores<ApplicationDbContext>() //Store Data in database 
    .AddDefaultTokenProviders() //to generate tokens for reset password , email confirmation , change email etc
    .AddUserStore<UserStore<ApplicationUser, ApplicationRole, ApplicationDbContext, Guid>>() // UserStore that Stores the user details as ApplicationUser in database
    .AddRoleStore<RoleStore<ApplicationRole, ApplicationDbContext, Guid>>(); // RoleStore that Stores the user roles as ApplicationRole in database


builder.Services.AddAuthorization(options =>
{
    //enforces authorization policy (user must be authenticated) for all the action methods 
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

    // Custom Authorization Policy : NotAuthorized 
    // only non-authenticated users are authorized to access the resources having this policy
    options.AddPolicy("NotAuthorized", policy =>
    {
        policy.RequireAssertion(context =>
        {
            // if the user is authenticated then return false (not authorized to access)
            return !context.User.Identity!.IsAuthenticated;
        });
    });
});
// if the user not logged in we have provide Fallback Url
builder.Services.ConfigureApplicationCookie(Options =>
{
    // if the user not logged in then automatically it has to redirect Login 
    Options.LoginPath = "/Account/Login";
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHsts();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

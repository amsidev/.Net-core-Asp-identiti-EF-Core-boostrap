using _03_pages_manual.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using _03_pages_manual.Authorization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true
    )
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddRazorPages(
    options => options.Conventions.AuthorizeFolder("/").AllowAnonymousToPage("/Index")
);
// experimento para fa
builder.Services.AddAuthorization(
    options => options.FallbackPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build()
);
// fin experimento

builder.Services.AddSingleton<IAuthorizationHandler, AdministradoresAuthorizationHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, CordinadoresAuthorizationHandler>();
builder.Services.AddScoped<IAuthorizationHandler, SecretariasAuthorizationHandler>();

var app = builder.Build();

using ( var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    //try
    //{
    //    string clAdmin = builder.Configuration.GetValue<string>("claveAdmin");
    //    string clco1 = builder.Configuration.GetValue<string>("claveCord1");
    //    string clsec1 = builder.Configuration.GetValue<string>("claveSec1");
    //    string clsec2 = builder.Configuration.GetValue<string>("claveSec2");
    //    string clsec3 = builder.Configuration.GetValue<string>("claveSec3");
    //    string clusr = builder.Configuration.GetValue<string>("claveAdmin");
    //    await SeedData.Initialize(services, clAdmin, clco1, clsec1, clsec2,clusr);

    //}
    //catch (Exception) { 
    //    throw new InvalidOperationException("Falta configurar el password de los usuarios ");
    //}

    string clAdmin = builder.Configuration.GetValue<string>("claveAdmin") ??
        throw new InvalidOperationException("admin");
    string clco1 = builder.Configuration.GetValue<string>("claveCord1") ??
        throw new InvalidOperationException("cord1");
    string clsec1 = builder.Configuration.GetValue<string>("claveSecre1") ??
        throw new InvalidOperationException("clsec1");
    string clsec2 = builder.Configuration.GetValue<string>("claveSecre2") ??
        throw new InvalidOperationException("clsec2");
    string clusr = builder.Configuration.GetValue<string>("claveAdmin") ??
        throw new InvalidOperationException("clusr");

    await SeedData.Initialize(services, clAdmin, clco1, clsec1, clsec2, clusr);
}
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();

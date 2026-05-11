using LeaveManagmnetSystemNew.Connection;
using LeaveManagmnetSystemNew.Helper;
using LeaveManagmnetSystemNew.Interfaces;
using LeaveManagmnetSystemNew.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add MVC services
// This enables Controllers, Razor Views, and MVC architecture
builder.Services.AddControllersWithViews();

// Add Session service
// Session is used to store login user details like EmployeeId, Role, JWT token, etc.
builder.Services.AddSession();

// Read JWT secret key from appsettings.json
var jwtKey = builder.Configuration["Jwt:Key"];

// Configure JWT Authentication
// This tells ASP.NET Core to use JWT Bearer token authentication
builder.Services.AddAuthentication(options =>
{
    // Default authentication scheme
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

    // Default challenge scheme
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    // JWT token validation rules
    options.TokenValidationParameters = new TokenValidationParameters
    {
        // Validate token issuer
        ValidateIssuer = true,

        // Validate token audience
        ValidateAudience = true,

        // Validate token expiry time
        ValidateLifetime = true,

        // Validate token signing key
        ValidateIssuerSigningKey = true,

        // Issuer value from appsettings.json
        ValidIssuer = builder.Configuration["Jwt:Issuer"],

        // Audience value from appsettings.json
        ValidAudience = builder.Configuration["Jwt:Audience"],

        // Secret key used to validate token signature
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey!)
        )
    };
});

// Dependency Injection for database connection factory
// Singleton means one object is created and reused throughout the application
builder.Services.AddSingleton<DbConnectionFactory>();

// Repository registration
// Whenever IEmployeeRepository is required,
// EmployeeRepository object will be provided automatically
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// dependency injection for AdminRepository
builder.Services.AddScoped<IAdminRepository, AdminRepository>();

// JwtHelper registration so it can be injected into controllers
builder.Services.AddScoped<JwtHelper>();

var app = builder.Build();

// Configure error handling for production environment
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    // HSTS adds security header for HTTPS
    app.UseHsts();
}

// Redirect HTTP request to HTTPS
app.UseHttpsRedirection();

// Enable static files like CSS, JS, images
app.MapStaticAssets();

// Enable routing system
app.UseRouting();

// Enable Session middleware
// Must be added before accessing HttpContext.Session
app.UseSession();

// Enable Authentication middleware
// This checks who the user is
app.UseAuthentication();

// Enable Authorization middleware
// This checks what permission/role the user has
app.UseAuthorization();

// Default MVC route
// Example: /Employee/GetAllEmployee
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employee}/{action=GetLogin}/{id?}")
    .WithStaticAssets();

app.Run();
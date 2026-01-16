using BlazorAuthSample.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)   // ← make JwtBearer the DEFAULT scheme
    .AddJwtBearer(options =>
    {
        // Standard JWT validation - fill in your values
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "at-least-32-chars-super-secret-key!!!!"))
        };

        // ────────────────────────────────────────────────
        // Critical part for Blazor Server + Cookie JWT
        // ────────────────────────────────────────────────
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // 1. Try to read from cookie (our HttpOnly jwt cookie)
                var tokenFromCookie = context.Request.Cookies["jwt"];

                if (!string.IsNullOrEmpty(tokenFromCookie))
                {
                    context.Token = tokenFromCookie;
                    return Task.CompletedTask;
                }

                // 2. Fallback: also allow classic Authorization header (useful for API calls)
                var tokenFromHeader = context.Request.Headers.Authorization.FirstOrDefault()?.Replace("Bearer ", "");
                if (!string.IsNullOrEmpty(tokenFromHeader))
                {
                    context.Token = tokenFromHeader;
                }

                return Task.CompletedTask;
            }
        };

        // Optional: more strict in production
        options.RequireHttpsMetadata = builder.Environment.IsProduction();
        options.SaveToken = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

//builder.Services.AddHttpClient();
builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri("https://localhost:7078/"); 
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator  // ← only for local dev with self-signed certs!
});

//builder.Services.AddCascadingAuthenticationState();

builder.Services.AddSingleton<JwtService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapGet("/set-token", (string? access_token, HttpContext ctx) =>
{
    if (string.IsNullOrWhiteSpace(access_token))
    {
        return Results.BadRequest("Missing token");
    }

    var cookieOptions = new CookieOptions
    {
        HttpOnly = true,
        Secure = ctx.Request.IsHttps,           // ← very important in production!
        SameSite = SameSiteMode.Strict,
        Expires = DateTimeOffset.UtcNow.AddMinutes(75), // little buffer over token lifetime
        Path = "/",
        IsEssential = true
    };

    ctx.Response.Cookies.Append("jwt", access_token, cookieOptions);

    // Redirect to your protected home / dashboard page
    return Results.Redirect("/", permanent: false);
});

app.MapPost("/api/auth/login", (JwtService jwtService, LoginRequest request) =>
{
    // In real app → check credentials against database
    if (request.Username == "test" && request.Password == "123456")
    {
        var token = jwtService.GenerateToken(request.Username, 120); // 2 hours
        return Results.Ok(new { AccessToken = token });
    }

    return Results.Unauthorized();
})
.AllowAnonymous();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

public class LoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public class JwtService
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly string _key;

    public JwtService(IConfiguration config)
    {
        _issuer = config["Jwt:Issuer"] ?? "https://localhost:7078";
        _audience = config["Jwt:Audience"] ?? "https://localhost:7078";
        _key = config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key missing");
    }

    public string GenerateToken(string username, int minutesValid = 60)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, username),
            // Add more claims as needed
            // new Claim(ClaimTypes.Role, "User"),
        };

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutesValid),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
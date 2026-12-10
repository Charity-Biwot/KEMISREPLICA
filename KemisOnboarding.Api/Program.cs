
using System.Text;
using KemisOnboarding.Api.Data;
using KemisOnboarding.Api.Models;
using KemisOnboarding.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<
    IPasswordHasher<AppUser>,
    PasswordHasher<AppUser>>();

builder.Services.AddScoped<InstitutionOnboardingService>();
builder.Services.AddScoped<InstitutionWorkflowService>();
builder.Services.AddScoped<TokenService>();

builder.Services.AddScoped<
    IInstitutionEmailSender,
    SmtpEmailSender>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is not configured.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer is not configured.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience is not configured.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.MapInboundClaims = false;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)),

        NameClaimType = "name",
        RoleClaimType = "role"
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapPost(
        "/api/dev/email-test",
        async Task<IResult> (
            IInstitutionEmailSender emailSender,
            IConfiguration configuration,
            CancellationToken ct) =>
        {
            var recipient =
                configuration["EmailSettings:SenderEmail"];

            if (string.IsNullOrWhiteSpace(recipient))
            {
                return Results.BadRequest(
                    "Test email recipient is not configured.");
            }

            try
            {
                await emailSender.SendAsync(
                    recipient,
                    "KEMIS Email Test",
                    "Congratulations! Your KEMIS application has successfully sent a test email using Gmail SMTP.",
                    ct);

                return Results.Ok(
                    "Test email sent. Check your Gmail inbox.");
            }
            catch (Exception)
            {
                return Results.Problem(
                    "Email sending failed. Check the backend logs.");
            }
        });
}


app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// One-time ULI backfill for learners registered before ULIs existed.
// Runs only when "Uli": { "RunBackfill": true } is set in appsettings.Development.json.
// Apply the AddLearnerUli migration first, then switch the setting off again.
if (app.Configuration.GetValue<bool>("Uli:RunBackfill"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    var updated = await UliBackfill.RunAsync(db);

    app.Logger.LogInformation("ULI backfill: {Count} learners updated.", updated);
}

app.Run();
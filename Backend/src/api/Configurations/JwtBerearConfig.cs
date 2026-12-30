using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using UserModule.Application.Interfaces.Security;

namespace api.Configurations;

public static class JwtBerearConfig
{
    public static void AddCustomJwtAuth(
        this IServiceCollection services,
        ConfigurationManager configuration)
    {
        var issuer = configuration["JWT:Issuer"];
        var secretKey = configuration["JWT:SecretKey"];

        if (string.IsNullOrWhiteSpace(issuer))
            throw new InvalidOperationException("JWT Issuer is missing.");

        if (string.IsNullOrWhiteSpace(secretKey))
            throw new InvalidOperationException("JWT SecretKey is missing.");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;

            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;

        }).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = false,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey)),

                ValidateLifetime = true
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    Claim? claim = context.Principal?.FindFirst(ClaimTypes.NameIdentifier);

                    if (claim == null)
                    {
                        context.Fail("Invalid user id.");
                        return;
                    }

                    var checker = context.HttpContext.RequestServices
                        .GetRequiredService<IUserStatusChecker>();

                    if (!await checker.IsActiveAsync(claim.Value, context.HttpContext.RequestAborted))
                    {
                        context.Fail("User is inactive.");
                    }
                }
            };
        });
    }
}
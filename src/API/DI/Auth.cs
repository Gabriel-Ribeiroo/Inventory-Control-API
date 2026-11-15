namespace API.DI;

using System.Text;
using Adapters.Out.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Core.Out.Auth;
using Core.Out.Repositories;

public static class Auth
{
    public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection(JwtOptions.Section);
        services.Configure<JwtOptions>(section);
        var jwt = section.Get<JwtOptions>()!;

        if (string.IsNullOrWhiteSpace(jwt.Key) || Encoding.UTF8.GetByteCount(jwt.Key) < 32)
            throw new InvalidOperationException("Configure Jwt:Key (mínimo de 32 bytes).");

        services.AddSingleton<ITokenGenerator, JwtGenerator>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false; 
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    RoleClaimType = "role",
                    NameClaimType = "sub",
                };

                o.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async ctx =>
                    {
                        var sub = ctx.Principal?.FindFirst("sub")?.Value;
                        if (!Guid.TryParse(sub, out var userId))
                        {
                            ctx.Fail("Subject inválido.");
                            return;
                        }

                        var repo = ctx.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                        var user = await repo.GetOneByIdAsync(userId, ctx.HttpContext.RequestAborted);

                        if (user is null || !user.IsActive)
                            ctx.Fail("Usuário inativo ou não encontrado.");
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }
}
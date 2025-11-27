using TARGET.AUTH.API.Data;
using TARGET.AUTH.API.Services.LoginServices;
using TARGET.INFRA.AuthServices;
using TARGET.MODULOS.Modulos.AUTH.Repositories;
using TARGET.MODULOS.Modulos.USUARIO.Repositories;

namespace TARGET.AUTH.API.InjecaoDependencias
{
    public static class AddDependeciesServicesModule
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(ValidarLoginService));
            services.AddScoped(typeof(LoginServices));
            services.AddScoped(typeof(TokenService));
            services.AddScoped(typeof(RefreshTokenService));

            return services;
        }
        public static IServiceCollection AddRepositories(this IServiceCollection repositories)
        {
            repositories.AddScoped(typeof(UsuarioRepository<AuthDbContext>));
            repositories.AddScoped(typeof(RefreshTokenRepository<AuthDbContext>));

            return repositories;
        }
    }
}

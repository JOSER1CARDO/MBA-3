using Microsoft.EntityFrameworkCore;
using Tech.Conteudo.Data.Context;

namespace Tech.Api.Configuration
{
    public static class DbContextConfig
    {
        public static WebApplicationBuilder AddDbContextConfig(this WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<ConteudoDbContext>(options =>
            {
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            return builder;
        }
    }
}

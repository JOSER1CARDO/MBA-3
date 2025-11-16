using Microsoft.EntityFrameworkCore;
using Tech.Aluno.Data.Context;
using Tech.Auth.Data.Context;
using Tech.Conteudo.Data.Context;
using Tech.Faturamento.Data.Context;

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
            builder.Services.AddDbContext<AuthDbContext>(options =>
            {
                options.UseSqlite(builder.Configuration.GetConnectionString("AuthConnection"));
            });
            builder.Services.AddDbContext<AlunoDbContext>(options =>
            {
                options.UseSqlite(builder.Configuration.GetConnectionString("AlunoConnection"));
            });
            builder.Services.AddDbContext<FaturamentoDbContext>(options =>
            {
                options.UseSqlite(builder.Configuration.GetConnectionString("FaturamentoConnection"));
            });

            return builder;
        }
    }
}

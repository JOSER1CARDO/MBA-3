using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tech.Aluno.Data.Context;
using Tech.Aluno.Domain.Entities;
using Tech.Auth.Data.Context;
using Tech.Auth.Domain.Entities;
using Tech.Conteudo.Data.Context;
using Tech.Conteudo.Domain.Entities;
using Tech.Core.SharedDTO.Aluno.Enum;
using Tech.Faturamento.Data.Context;
using Tech.Faturamento.Domain.Entities;

namespace Tech.Api.Configuration
{
    public static class DbMigrationHelperExtension
    {
        // Método público para chamar do Program.cs
        public static void UseDbMigrationHelper(this WebApplication app, RoleManager<ApplicationRole> roleManager)
        {
            DbMigrationHelpers.EnsureSeedData(app, roleManager).Wait();
        }

        private static class DbMigrationHelpers
        {
            public static async Task EnsureSeedData(WebApplication app, RoleManager<ApplicationRole> roleManager)
            {
                using var scope = app.Services.CreateScope();
                var services = scope.ServiceProvider;

                var authContext = services.GetRequiredService<AuthDbContext>();
                var cursosDbContext = services.GetRequiredService<ConteudoDbContext>();
                var alunoDbContext = services.GetRequiredService<AlunoDbContext>();
                var faturamentoContext = services.GetRequiredService<FaturamentoDbContext>();
                var env = services.GetRequiredService<IWebHostEnvironment>();

                // Executa migrations se estiver em development
                if (env.IsDevelopment())
                {
                    await authContext.Database.MigrateAsync();
                    await cursosDbContext.Database.MigrateAsync();
                    await alunoDbContext.Database.MigrateAsync();
                    await faturamentoContext.Database.MigrateAsync();
                }

                // Seed de roles
                await EnsureSeedRoles(roleManager);
                await EnsureSeedCursos(cursosDbContext);
                await EnsureSeedAulas(cursosDbContext);
                await EnsureSeedUsers(services.GetRequiredService<UserManager<ApplicationUser>>(),services.GetRequiredService<RoleManager<ApplicationRole>>(),alunoDbContext);
                await EnsureSeedMatriculas(alunoDbContext, cursosDbContext, faturamentoContext);
                //await EnsureSeedPagamentos(faturamentoContext, alunoDbContext);
                //await EnsureSeedAulasAssistidas(alunoDbContext, cursosDbContext);
                //await EnsureSeedCertificados(alunoDbContext, cursosDbContext);






            }

            private static async Task EnsureSeedRoles(RoleManager<ApplicationRole> roleManager)
            {
                string[] roles = { "Administrador", "Aluno" };

                foreach (var roleName in roles)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                        await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
                }
            }

            private static async Task EnsureSeedCursos(ConteudoDbContext cursosDbContext)
            {
                if (await cursosDbContext.Cursos.AnyAsync())
                    return;

                var curso1 = new Curso(
                    titulo: "Introdução ao C#",
                    descricao: "Curso básico de fundamentos da linguagem C# e .NET.",
                    ativo: true,
                    dataCriacao: DateTime.UtcNow,
                    preco: 49.90m
                );

                var curso2 = new Curso(
                    titulo: "ASP.NET Core Web API",
                    descricao: "API completa com autenticação, Entity Framework e padrões de mercado.",
                    ativo: true,
                    dataCriacao: DateTime.UtcNow,
                    preco: 79.90m
                );

                var curso3 = new Curso(
                    titulo: "Entity Framework Core Avançado",
                    descricao: "Migrations, relações, performance, interceptors e boas práticas.",
                    ativo: true,
                    dataCriacao: DateTime.UtcNow,
                    preco: 59.90m
                );

                await cursosDbContext.Cursos.AddRangeAsync(curso1, curso2, curso3);
                await cursosDbContext.SaveChangesAsync();
            }

            private static async Task EnsureSeedAulas(ConteudoDbContext cursosDbContext)
            {
                if (await cursosDbContext.Aulas.AnyAsync())
                    return;

                var cursos = await cursosDbContext.Cursos.ToListAsync();

                var aulas = new List<Aula>();

                foreach (var curso in cursos)
                {
                    if (curso.Titulo == "Introdução ao C#")
                    {
                        aulas.Add(new Aula(curso.Id, "Introdução à linguagem C#", 30, 1, "https://exemplo.com/aula1"));
                        aulas.Add(new Aula(curso.Id, "Tipos de dados e variáveis", 25, 2, "https://exemplo.com/aula2"));
                        aulas.Add(new Aula(curso.Id, "Estruturas de controle", 40, 3, "https://exemplo.com/aula3"));
                    }
                    else if (curso.Titulo == "ASP.NET Core Web API")
                    {
                        aulas.Add(new Aula(curso.Id, "Introdução ao ASP.NET Core", 35, 1, "https://exemplo.com/api1"));
                        aulas.Add(new Aula(curso.Id, "Controladores e Rotas", 45, 2, "https://exemplo.com/api2"));
                        aulas.Add(new Aula(curso.Id, "Autenticação e Autorização", 50, 3, "https://exemplo.com/api3"));
                    }
                    else if (curso.Titulo == "Entity Framework Core Avançado")
                    {
                        aulas.Add(new Aula(curso.Id, "Configuração e Migrations", 40, 1, "https://exemplo.com/ef1"));
                        aulas.Add(new Aula(curso.Id, "Relacionamentos e navegação", 50, 2, "https://exemplo.com/ef2"));
                        aulas.Add(new Aula(curso.Id, "Performance e interceptors", 45, 3, "https://exemplo.com/ef3"));
                    }
                }

                await cursosDbContext.Aulas.AddRangeAsync(aulas);
                await cursosDbContext.SaveChangesAsync();
            }

            private static async Task EnsureSeedUsers(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, AlunoDbContext alunoDbContext)
            {
                
                if (userManager.Users.Any())
                    return;

                string[] roles = { "Administrador", "Aluno" };
                foreach (var roleName in roles)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                        await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
                }

                var users = new List<(ApplicationUser authUser, bool ativo, DateTime criadoEm, string senha, string nome, bool adm)>
                {
                    (
                        new ApplicationUser
                        {
                            Id = Guid.NewGuid(),
                            Email = "admin@gmail.com",
                             UserName = "admin@gmail.com"
                        },
                        true,
                        DateTime.Now,
                        "Admin123.",
                        "Administrador",
                        true
                    ),
                    (
                        new ApplicationUser
                        {
                            Id = Guid.NewGuid(),
                            Email = "jose@gmail.com",
                             UserName = "jose@gmail.com"
                        },
                        true,
                        DateTime.Now,
                        "Jose123.",
                        "José Ricardo",
                        false
                    ),
                    (
                        new ApplicationUser
                        {
                            Id = Guid.NewGuid(),
                            Email = "maria.souza@gmail.com",
                             UserName = "maria.souza@gmail.com"
                        },
                        true,
                        DateTime.Now,
                        "Maria123.",
                        "Maria Souza",
                        false
                    ),
                    (
                        new ApplicationUser
                        {
                            Id = Guid.NewGuid(),
                            Email = "joao.silva@gmail.com",
                             UserName = "joao.silva@gmail.com"
                        },
                        true,
                        DateTime.Now,
                        "Joao123.",
                        "João Silva",
                        false
                    ),
                    (
                        new ApplicationUser
                        {
                            Id = Guid.NewGuid(),
                            Email = "carla.monteiro@gmail.com",
                             UserName = "carla.monteiro@gmail.com"
                        },
                        true,
                        DateTime.Now,
                        "Carla123.",
                        "Carla Monteiro",
                        false
                    ),
                    (
                        new ApplicationUser
                        {
                            Id = Guid.NewGuid(),
                            Email = "suporte@gmail.com",
                             UserName = "suporte@gmail.com"
                        },
                        true,
                        DateTime.Now,
                        "Suporte123.",
                        "Usuário Suporte",
                        true
                    )
                };

                foreach (var (authUser, ativo, criadoEm, senha, nome, adm) in users)
                {
                    var result = await userManager.CreateAsync(authUser, senha);
                    if (!result.Succeeded)
                        throw new Exception($"Erro ao criar usuário {authUser.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");

                    // Adiciona usuário à role correta
                    var roleName = adm ? "Administrador" : "Aluno";
                    var roleResult = await userManager.AddToRoleAsync(authUser, roleName);
                    if (!roleResult.Succeeded)
                        throw new Exception($"Erro ao adicionar usuário {authUser.Email} à role {roleName}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");

                    // Cria aluno com mesmo Guid do AuthUser
                    var aluno = new Tech.Aluno.Domain.Entities.Aluno(
                        authUser.Id,
                        nome,
                        authUser.Email,
                        ativo: ativo,
                        adm: adm,
                        DateTime.UtcNow
                    );

                    alunoDbContext.Alunos.Add(aluno);
                }

                await alunoDbContext.SaveChangesAsync();
            }

            private static async Task EnsureSeedMatriculas(AlunoDbContext alunoDbContext, ConteudoDbContext cursosDbContext, FaturamentoDbContext faturamentoContext)
            {
                if (await alunoDbContext.Matriculas.AnyAsync())
                    return;

                var alunos = await alunoDbContext.Alunos.ToListAsync();
                var cursos = await cursosDbContext.Cursos.ToListAsync();

                var matriculas = new List<Matricula>();
                var pagamentos = new List<DadosPagamento>();
                var aulasAssistidasList = new List<AulaAssistida>();
                var certificados = new List<Certificado>();


                var aulas = await cursosDbContext.Aulas.ToListAsync();

                foreach (var aluno in alunos)
                {
                    // Matricula o aluno no primeiro curso por exemplo
                    var curso = cursos.First();

                    var matricula = new Matricula(
                        cursoId: curso.Id,
                        alunoId: aluno.Id,
                        dataMatricula: DateTime.Now,
                        status: StatusMatricula.Concluido                        
                    );

                    var pagamento = new DadosPagamento(
                        matriculaId: matricula.Id,
                        statusPagamento: StatusPagamento.Aprovado,
                        dataPagamento: DateTime.Now,
                        valor: curso.Preco, 
                        numero: "4111111111111111",
                        nomeTitular: "José Ricardo",
                        validade: "12/2026",
                        cVV: "123"
                    );

                    var aulasDoCurso = aulas.Where(a => a.CursoId == matricula.CursoId).ToList();
                    foreach (var aula in aulasDoCurso)
                    {
                        aulasAssistidasList.Add(new AulaAssistida(
                            matriculaCursoId: matricula.Id,
                            aulaId: aula.Id,
                            dataTermino: DateTime.Now.AddDays(-1)
                        ));
                    }

                    var certificado = new Certificado(matricula.Id);
                    certificado.CriarData();
                    certificado.Path();

                    certificados.Add(certificado);

                    pagamento.StatusAprovado();
                    pagamento.CriarData();

                    matricula.CriarDataConcluido();

                    matriculas.Add(matricula);
                    pagamentos.Add(pagamento);



                }

                await alunoDbContext.Matriculas.AddRangeAsync(matriculas);
                await alunoDbContext.AulaAssistidas.AddRangeAsync(aulasAssistidasList);
                alunoDbContext.Certificados.AddRange(certificados);
                await alunoDbContext.SaveChangesAsync();

                await faturamentoContext.Pagamento.AddRangeAsync(pagamentos);
                await faturamentoContext.SaveChangesAsync();
            }

            private static async Task EnsureSeedPagamentos(FaturamentoDbContext faturamentoContext, AlunoDbContext alunoDbContext)
            {
                if (await faturamentoContext.Pagamento.AnyAsync())
                    return;

                var matriculas = await alunoDbContext.Matriculas.ToListAsync();

                var pagamentos = new List<DadosPagamento>();

                foreach (var matricula in matriculas)
                {
                    var pagamento = new DadosPagamento(
                        matriculaId: matricula.Id,
                        statusPagamento: StatusPagamento.Aprovado,
                        dataPagamento: DateTime.Now,
                        valor: 50.00m, // exemplo, pode pegar o valor do curso
                        numero: "4111111111111111",
                        nomeTitular: "José Ricardo",
                        validade: "12/2026",
                        cVV: "123"
                    );

                    pagamento.StatusAprovado();
                    pagamento.CriarData();

                    pagamentos.Add(pagamento);
                }

                await faturamentoContext.Pagamento.AddRangeAsync(pagamentos);
                await faturamentoContext.SaveChangesAsync();
            }

            private static async Task EnsureSeedAulasAssistidas(AlunoDbContext alunoDbContext,ConteudoDbContext cursosDbContext)
            {
                if (await alunoDbContext.AulaAssistidas.AnyAsync())
                    return;

                var matriculas = await alunoDbContext.Matriculas.ToListAsync();
                var aulas = await cursosDbContext.Aulas.ToListAsync();

                var aulasAssistidasList = new List<AulaAssistida>();

                foreach (var matricula in matriculas)
                {
                    var aulasDoCurso = aulas
                        .Where(a => a.CursoId == matricula.CursoId)
                        .ToList();
                    foreach (var aula in aulasDoCurso.Take(2))
                    {
                        aulasAssistidasList.Add(new AulaAssistida(
                            matriculaCursoId: matricula.Id,
                            aulaId: aula.Id,
                            dataTermino: DateTime.Now.AddDays(-1) 
                        ));
                    }

                    var ultimaAula = aulasDoCurso.Last();
                    aulasAssistidasList.Add(new AulaAssistida(
                        matriculaCursoId: matricula.Id,
                        aulaId: ultimaAula.Id,
                        dataTermino: DateTime.Now
                    ));
                }

                await alunoDbContext.AulaAssistidas.AddRangeAsync(aulasAssistidasList);
                await alunoDbContext.SaveChangesAsync();
            }

            private static async Task EnsureSeedCertificados(AlunoDbContext alunoDbContext,ConteudoDbContext cursosDbContext)
            {
                if (await alunoDbContext.Certificados.AnyAsync())
                    return;

                var matriculas = await alunoDbContext.Matriculas.ToListAsync();
                var aulas = await cursosDbContext.Aulas.ToListAsync();
                var aulasAssistidas = await alunoDbContext.AulaAssistidas.ToListAsync();

                var certificados = new List<Certificado>();

                foreach (var matricula in matriculas)
                {
                    var aulasDoCurso = aulas.Where(a => a.CursoId == matricula.CursoId).ToList();

                    var aulasQueAlunoAssistiu = aulasAssistidas
                        .Where(a => a.MatriculaCursoId == matricula.Id)
                        .ToList();

                    bool cursoConcluido = aulasDoCurso.All(a =>
                        aulasQueAlunoAssistiu.Any(x => x.AulaId == a.Id && x.DataTermino != null));

                    if (cursoConcluido)
                    {
                        var certificado = new Certificado(matricula.Id);
                        certificado.CriarData();
                        certificado.Path();

                        certificados.Add(certificado);

                        matricula.statuConcluido();  
                    }
                }

                alunoDbContext.Certificados.AddRange(certificados);
                await alunoDbContext.SaveChangesAsync();
            }



        }
    }
}

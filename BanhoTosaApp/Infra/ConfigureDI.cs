
using BanhoTosaDomain.Classes;
using BanhoTosaRepository.Base;
using BanhoTosaRepository.Context;
using BanhoTosaService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BanhoTosaApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services;
        public static IServiceProvider ServiceProvider;

        public static void Configure()
        {
            Services = new ServiceCollection();

            #region Banco de Dados Injeção de Dependência
            var strCon = File.ReadAllText("Config/ConfigDB.txt");
            Services.AddDbContext<MyDBContext>(options => options.UseNpgsql(strCon));
            #endregion

            #region Repositórios Injeção de Dependência
            Services.AddScoped<IBaseRepository<Dono>, BaseRepository<Dono>>();
            Services.AddScoped<IBaseRepository<Pet>, BaseRepository<Pet>>();
            Services.AddScoped<IBaseRepository<Agendamento>, BaseRepository<Agendamento>>();
            Services.AddScoped<IBaseRepository<Servico>, BaseRepository<Servico>>();
            Services.AddScoped<IBaseRepository<Pagamento>, BaseRepository<Pagamento>>();
            Services.AddScoped<IBaseRepository<DescontoServico>, BaseRepository<DescontoServico>>();
            #endregion

            #region Serviços Injeção de Dependência
            Services.AddScoped<IBaseService<Dono>, BaseService<Dono>>();
            Services.AddScoped<IBaseService<Pet>, BaseService<Pet>>();
            Services.AddScoped<IBaseService<Agendamento>, BaseService<Agendamento>>();
            Services.AddScoped<IBaseService<Servico>, BaseService<Servico>>();
            Services.AddScoped<IBaseService<Pagamento>, BaseService<Pagamento>>();
            Services.AddScoped<IBaseService<DescontoServico>, BaseService<DescontoServico>>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}

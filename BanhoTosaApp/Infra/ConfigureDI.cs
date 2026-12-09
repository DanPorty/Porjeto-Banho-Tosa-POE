
using AutoMapper;
using BanhoTosaApp.Cadastros;
using BanhoTosaApp.Models;
using BanhoTosaDomain.Classes;
using BanhoTosaRepository.Base;
using BanhoTosaRepository.Context;
using BanhoTosaService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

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

            #region AutoMapper Injeção de Dependência
            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Dono, DonoViewModel>().ReverseMap();

                cfg.CreateMap<Pet, PetViewModel>()
                    .ForMember(dest => dest.DonoId, opt => opt.MapFrom(src => src.Dono.Id))
                    .ForMember(dest => dest.DonoNome, opt => opt.MapFrom(src => src.Dono.Nome));

                cfg.CreateMap<Servico, ServicoViewModel>().ReverseMap();

                cfg.CreateMap<Agendamento, AgendamentoViewModel>()
                    .ForMember(dest => dest.PetId, opt => opt.MapFrom(src => src.Pet.Id))
                    .ForMember(dest => dest.PetNome, opt => opt.MapFrom(src => src.Pet.Nome))
                    .ForMember(dest => dest.DonoNome, opt => opt.MapFrom(src => src.Pet.Dono.Nome))
                    .ForMember(dest => dest.ServicoId, opt => opt.MapFrom(src => src.Servico.Id))
                    .ForMember(dest => dest.ServicoTarefa, opt => opt.MapFrom(src => src.Servico.Tarefa))
                    .ForMember(dest => dest.DescontoServicoId, opt => opt.MapFrom(src => src.DescontoServico == null ? (int?)null : src.DescontoServico.Id))
                    .ForMember(dest => dest.PorcentagemDesconto, opt => opt.MapFrom(src => src.DescontoServico == null ? 0 : src.DescontoServico.Porcentagem))
                    .ForMember(dest => dest.TipoDesconto, opt => opt.MapFrom(src => src.DescontoServico == null ? (Tipo?)null : src.DescontoServico.Tipo));

                cfg.CreateMap<DescontoServico, DescontoServicoViewModel>().ReverseMap();

                cfg.CreateMap<Pagamento, PagamentoViewModel>()
                    .ForMember(dest => dest.AgendamentoId, opt => opt.MapFrom(src => src.Agendamento.Id))
                    .ForMember(dest => dest.AgendamentoData, opt => opt.MapFrom(src => src.Agendamento.Data))
                    .ForMember(dest => dest.PetNome, opt => opt.MapFrom(src => src.Agendamento.Pet.Nome))
                    .ForMember(dest => dest.DonoNome, opt => opt.MapFrom(src => src.Agendamento.Pet.Dono.Nome))
                    .ForMember(dest => dest.ServicoTarefa, opt => opt.MapFrom(src => src.Agendamento.Servico.Tarefa));

            }, NullLoggerFactory.Instance);
            #endregion

            Services.AddSingleton(mapperConfig.CreateMapper());

            Services.AddTransient<CadastroDono, CadastroDono>();
            Services.AddTransient<CadastroPet, CadastroPet>();
            Services.AddTransient<CadastroServico, CadastroServico>();
            Services.AddTransient<CadastroAgendamento, CadastroAgendamento>();
            Services.AddTransient<CadastroPagamento, CadastroPagamento>();

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}

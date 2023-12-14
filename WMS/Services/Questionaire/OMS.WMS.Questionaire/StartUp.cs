using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;
using FluentValidation;
using FluentValidation.AspNetCore;
//using Service.Handler.Retailers;
//using Service.Core.Implementation;
//using Service.Core.Interfaces;
using System.Text.Json.Serialization;
using OMS.WMS.Questionnaire.Service.Handler.Person;
using OMS.WMS.Questionnaire.Service.Interfaces;
using OMS.WMS.Questionnaire.Service.Core.Implementation;

namespace OMS.WMS.Questionaire
{
    public class StartUp
    {
        protected readonly IConfiguration _config;
        public StartUp(IConfiguration configuration)
        {
            _config = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddResponseCaching();
            services.AddDefaultCorsPolicy();
            services.RegisterDatabaseService(_config);
            services.AddMapster(maxDepth: 2, withPreserve: false);
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetAllQuestionnairesHandler>());
            services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
            services.AddTransient<IQuestionnaireService, QuestionnaireService>();
            services.AddTransient<IReportManager, ReportManager>();
            services.AddAuthorization();

            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();
            services.AddValidatorsFromAssembly(typeof(Program).Assembly);
            services.AddRouting(opt => opt.LowercaseUrls = true);
            services.AddHealthChecks();
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddDefaultSwaggerGen("Ithuba Company Services", "Ithuba API Services");
        }
    }
}

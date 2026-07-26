using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using DotnetApi.Models;
using DotnetApi.Services;
using Npgsql;
using DotnetApi.Repositories;

namespace DotnetApi
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllers();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "DotnetApi", Version = "v1" });
            });

            // Connection details come from configuration/environment so the same
            // build runs against dev and prod without editing source. Set
            // DB_HOST / DB_PORT / DB_USERNAME / DB_PASSWORD / DB_NAME, or supply a
            // full connection string via ConnectionStrings:Postgres.
            var connectionString = Configuration.GetConnectionString("Postgres");
            if (string.IsNullOrEmpty(connectionString))
            {
                var builder = new NpgsqlConnectionStringBuilder
                {
                    Host = Configuration["DB_HOST"] ?? "connect-api-db.internal",
                    Port = int.TryParse(Configuration["DB_PORT"], out var port) ? port : 5432,
                    Username = Configuration["DB_USERNAME"] ?? "postgres",
                    Password = Configuration["DB_PASSWORD"]
                        ?? System.Environment.GetEnvironmentVariable("DATABASE_PW"),
                    Database = Configuration["DB_NAME"] ?? "postgres"
                };
                connectionString = builder.ToString();
            }
            services.AddDbContext<PostgresContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped<AppService>();
            services.AddScoped<AttributeService>();
            services.AddScoped<AttributeTypeService>();
            services.AddScoped<EntityService>();
            services.AddScoped<EntityTypeService>();
            services.AddScoped<RecordService>();
            services.AddScoped<EntityRelationshipService>();
            services.AddScoped<S3Service>();

            services.AddScoped<AppRepository>();
            services.AddScoped<AttributeRepository>();
            services.AddScoped<AttributeTypeRepository>();
            services.AddScoped<EntityRepository>();
            services.AddScoped<EntityTypeRepository>();
            services.AddScoped<RecordRepository>();
            services.AddScoped<EntityRelationshipRepository>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // The developer exception page renders full stack traces (and can
            // surface connection details) to any caller, so keep it out of prod.
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "DotnetApi v1"));

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}

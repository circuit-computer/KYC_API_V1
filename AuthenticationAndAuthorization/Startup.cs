using LiveExController.API.Models.DbContextClass;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Xml;
using System.Text;

namespace AuthenticationAndAuthorization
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
           services.AddEndpointsApiExplorer();
            //services.AddSwaggerGen(c =>
            //{
            //    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
            //});

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Kyc Right Source",
                    Version = "v1",
                    Description = "API Documentation: <a href=\"https://liveexshield.ca/documents/start.html\" target=\"_blank\">https://liveexshield.ca/documents/start.html</a>"
                });
                c.DocumentFilter<ExternalDocsFilter>();
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please Insert token",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer" // This should match the scheme name you've defined
                            }
                        },
                        new string[] {} // Scopes if required (e.g., new string[] {"read", "write"})
                       
                         
                    }
               });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
                c.DocumentFilter<IgnoreTypesDocumentFilter>();


            });
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = Configuration["Jwt:Audience"],
                    ValidIssuer = Configuration["Jwt:Issuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"]))
                };
            });
            services.AddControllers();
            services.AddDbContext<DbContextMain>(option => option.UseSqlServer(Configuration.GetConnectionString("strConnection")));
            // Authorization aur Case_detail bhi appsettings.json ki strConnection hi use karein
            services.AddDbContext<AuthenticationAndAuthorization.DBModels.ProductDataContext>(option => option.UseSqlServer(Configuration.GetConnectionString("strConnection")));
            services.AddSwaggerGen();
        }







        public class ExternalDocsFilter : IDocumentFilter
        {
            public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
            {
                swaggerDoc.ExternalDocs = new OpenApiExternalDocs
                {
                    Description = "KYC Right Source API Documentation",
                    Url = new Uri("https://liveexshield.ca/documents/start.html")
                };
            }
        }

        public class IgnoreTypesDocumentFilter : IDocumentFilter
        {
            public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
            {
                var excludedControllerNames = new HashSet<string>
        {
            "ExcludedController1",
            "ExcludedController2",
            // Add the names of controllers you want to exclude here
        };

                foreach (var apiDescription in context.ApiDescriptions)
                {
                    var actionDescriptor = apiDescription.ActionDescriptor as ControllerActionDescriptor;

                    if (actionDescriptor != null)
                    {
                        var controllerName = actionDescriptor.ControllerName;

                        if (excludedControllerNames.Contains(controllerName))
                        {
                            var key = "/" + apiDescription.RelativePath.TrimEnd('/');
                            swaggerDoc.Paths.Remove(key);
                        }
                    }
                }
            }
        }



        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseSwagger();

            string virDir = Configuration.GetSection("VirtualDirectory").Value;

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint(virDir + "/swagger/v1/swagger.json", "My Web API");
            });

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}

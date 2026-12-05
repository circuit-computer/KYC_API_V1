using AuthenticationAndAuthorization;
using LiveExController.API.Models.DbContextClass;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;



public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
   Host.CreateDefaultBuilder(args)
       .ConfigureWebHostDefaults(webBuilder =>
       {
           webBuilder.UseStartup<Startup>();
       });
}

// string RoutePrfix = "";
// string RouteTemplate = "/swagger/{documentName}/swagger.json";
// string SwaggerEndpoint = "/swagger/v1/swagger.json";
// string SwaggerTitle = "MY API";



//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

////builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
////builder.Services.AddSwaggerGen();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
//});
//builder.Services.AddControllers();

//builder.Services.AddDbContext<DbContextMain>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("strConnection")));

//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
//{
//    options.RequireHttpsMetadata = false;
//    options.SaveToken = true;
//    options.TokenValidationParameters = new TokenValidationParameters()
//    {
//        ValidateIssuer = true,
//        ValidateAudience = true,
//        ValidAudience = builder.Configuration["Jwt:Audience"],
//        ValidIssuer = builder.Configuration["Jwt:Issuer"],
//        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
//    };
//});

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();

//    //app.UseSwaggerUI();
//    string virDir = builder.Configuration.GetSection("VirtualDirectory").Value;

//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint(virDir + "/swagger/v1/swagger.json", "My Web API");
//    });
//}
//app.UseAuthentication();
//app.UseAuthorization();


//app.MapControllers();

//app.Run();

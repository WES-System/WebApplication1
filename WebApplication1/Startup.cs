using FreeSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Microsoft.OpenApi.Models;
using RabbitMQ.Client;
using ShippingMode.Server.Configuration;
using ShippingMode.Server.IConfiguration;
using ShippingMode.Server.IService;
using ShippingMode.Server.Service;
using ShippingMode.Server.Start.Extensions;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WebApplication1.Background;

namespace WebApplication1
{
    public class Startup
    {
        public Startup(Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public Microsoft.Extensions.Configuration.IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IUtils, Utils>();
            services.AddTransient<IConfiguration, Configuration>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = Configuration["Jwt:Issuer"],
                    ValidAudience = Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["Jwt:Key"])),
                    ClockSkew = TimeSpan.Zero
            };
            options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            });
            services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
            });

            string ips = Configuration["AllowedOrigins:IPs"];
            if (string.IsNullOrWhiteSpace(ips))
            {
                ips = "http://localhost:7777,http://192.168.1.2:7777,http://10.60.209.53:7777,http://10.60.209.60:7777,http://10.60.209.61:7777,http://10.60.209.62:7777,http://127.0.0.1:7777,http://10.60.209.53:5432,http://10.60.209.60:5432,http://10.60.209.61:5432,http://10.60.209.62:5432,http://127.0.0.1:5432,http://192.168.1.10:9998,http://192.168.1.10:9998,http://localhost:5173,http://localhost:7788,http://192.168.1.30:9998,http://10.69.240.186:7788,https://10.60.209.74:443,https://localhost:443,https://10.69.240.184:8090,https://10.69.240.184:80,https://10.69.240.184:1003";
            }

            var allowedOrigins = !string.IsNullOrWhiteSpace(ips) ? ips.Split(',', StringSplitOptions.RemoveEmptyEntries) : new[] { "http://localhost:5000" };

            var connString = Configuration["ConnectionStrings:PostgreSQL"];
            var fsql = new FreeSqlBuilder()
                .UseConnectionString(DataType.PostgreSQL, connString)
                .UseAutoSyncStructure(true) 
                .Build();
            services.AddSingleton<IFreeSql>(fsql);
            services.AddScoped(typeof(FreeSqlHostingUtils.IFreeSqlRepository<>), typeof(FreeSqlHostingUtils.FreeSqlRepository<>));
            fsql.Aop.CurdAfter += (_, e) =>
            {
                if (e.ElapsedMilliseconds > 200)
                {
                    Console.WriteLine($"[SLOW SQL] {e.Sql} | 时间: {e.ElapsedMilliseconds}ms");
                }
            };

            services.AddMemoryCacheSetup();
            services.AddRedisCacheSetup();
            services.AddRabbitMQSetup();
            services.AddFreeSqlSetup();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "WebApplication1", Version = "v1" });
            });

            services.AddCors(options =>
            {
                options.AddPolicy("LimitRequests",
                builder =>
                {
                    builder.WithOrigins(allowedOrigins)
                           .WithMethods("GET", "POST", "PUT", "DELETE")
                           .AllowAnyHeader()
                           .AllowCredentials();
                });
            });
            
            services.AddAutoMapper(typeof(MappingProfile));
            
            services.AddControllers()
                .AddJsonOptions(options => { options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()); });
            
            services.AddScoped<ITask1Service, Task1Service>();
            services.AddScoped<ITask2Service, Task2Service>();
            services.AddScoped<ITask3Service, Task3Service>();
            services.AddHostedService<AGVBackgroundService>();

        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseDeveloperExceptionPage();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseCors("LimitRequests");
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApplication1 v1"));
            app.UseCookiePolicy();
            app.UseStatusCodePages();
            app.UseMiddleware<LoggingMiddleware>();
            //app.UseRequestResponseLogging();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
    
}

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PaynowAPI.BusinessService.Interfaces;
using PaynowAPI.BusinessService.Services;
using System;
using Microsoft.OpenApi.Models;
using PaynowAPI.DataAccess;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PaynowAPI.Model;
using PaynowAPI.Objects.Model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using PaynowAPI.DataAccess.DAL;
using PaynowAPI.BusinessService.Services.Flights;
using PaynowAPI.BusinessService.Interfaces.Flights;
using PaynowAPI.BusinessService.Services.Hotel;
using PaynowAPI.BusinessService.Interfaces.Hotel;
using PaynowAPI.BusinessService.Interfaces.Pms;
using PaynowAPI.BusinessService.Services.Pms;
using PaynowAPI.BusinessService.Interfaces.Sales;
using PaynowAPI.BusinessService.Services.Sales;
using PaynowAPI.BusinessService.Services.Notification;
using PaynowAPI.BusinessService.Interfaces.EServices;
using PaynowAPI.BusinessService.Services.EServices;
using PaynowAPI.BusinessService.Interfaces.Salary;
using PaynowAPI.BusinessService.Services.Salary;
using PaynowAPI.BusinessService.Services.AEPS;
using PaynowAPI.BusinessService.Interfaces.AEPS;
using PaynowAPI.BusinessService.Services.DMT;
using PaynowAPI.BusinessService.Interfaces.DMT;
using PaynowAPI.BusinessService.Interfaces.Admin;
using PaynowAPI.BusinessService.Services.Admin;
using PaynowAPI.BusinessService.Services.Whatsapp;
using PaynowAPI.BusinessService.Services.Campaign;
using PaynowAPI.BusinessService.Interfaces.Order;
using PaynowAPI.BusinessService.Services.Order;
using PaynowAPI.BusinessService.Services.LeadManagement;
using PaynowAPI.BusinessService.Interfaces.Transactions;
using PaynowAPI.BusinessService.Services.Transactions;
using PaynowAPI.BusinessService.Interfaces.Blogs;
using PaynowAPI.BusinessService.Services.Blogs;
using PaynowAPI.BusinessService.Interfaces.Inventory;
using PaynowAPI.BusinessService.Services.Inventory;

namespace PaynowAPI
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
            services.AddCors();
            services.AddMvc();
            
            var connection = Configuration.GetConnectionString("DefaultConnection");
            
            //["DefaultConnection"];
            services.AddDbContext<PaynowAPIDbContext>(item => item.UseMySQL(connection));


            //services.AddIdentity<ApplicationUser, IdentityRole<long>>(options => options.SignIn.RequireConfirmedAccount = true)

            services.AddDbContext<ApplicationDbContext>(options => options.UseMySQL(connection));
            services.AddIdentity<ApplicationUser, ApplicationRole>(options => options.SignIn.RequireConfirmedAccount = true)
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            //services.AddIdentity<ApplicationUser,ApplicationRole>()
            //    .AddEntityFrameworkStores<ApplicationDbContext>();

            //services.AddDbContext<DMTDbContext>(options => options.UseMySQL(connection)
            //    .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

            //services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            //services.AddTransient<IUnitOfWork, UnitOfWork>();

            services.AddControllersWithViews();
            services.AddRazorPages();

            services.AddMvcCore()
            .AddNewtonsoftJson();
            // register the swagger generator

            services.Configure<ConfigKeys>(Configuration.GetSection("ConfigKeys"));

            //Jwt Start
            var jwtTokenConfig = Configuration.GetSection("jwtTokenConfig").Get<JwtTokenConfig>();
            services.AddSingleton(jwtTokenConfig);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = true;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtTokenConfig.Issuer,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtTokenConfig.Secret)),
                    ValidAudience = jwtTokenConfig.Audience,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero //TimeSpan.FromMinutes(1)
                };
            });
            services.AddSingleton<IJwtAuthManager, JwtAuthManager>();
            services.AddSingleton<WebSocketManager>();
            services.AddHostedService<JwtRefreshTokenCache>();
            // Jwt End
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
            });
            
            services.AddControllers();

            services.AddHttpContextAccessor();
            services.TryAddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.AddScoped<IPms, PmsServices>();
            services.AddScoped<ISales, SalesServices>();
            services.AddScoped<INotification, NotificationServices>();
            services.AddScoped<IEServices, EServices>();
            services.AddScoped<ISalary, SalaryServices>();
            services.AddScoped<IPayout, PayoutServices>();
            services.AddScoped<IAEPS, AEPSServices>();
            services.AddScoped<IAuth, AuthServices>();
            services.AddScoped<IFlights, FlightsServices>();
            services.AddScoped<IHotel, HotelServices>();
            services.AddScoped<IDMT, DMTServices>();
            services.AddScoped<IPG, PGServices>();
            services.AddScoped<IAdmin, AdminServices>();
            services.AddScoped<IWhatsapp, WhatsappServices>();
            services.AddScoped<ICampaign, CampaignServices>();
            services.AddScoped<IUser, UserServices>();
            services.AddScoped<IOrder, OrderServices>();
            services.AddScoped<ILeadManagement, LeadManagementServices>();
            services.AddScoped<IEntitlement, EntitlementServices>();
            services.AddScoped<ITransactions, TransactionsServices>();
            services.AddScoped<IDoordash, DoordashServices>();
            services.AddScoped<IAccount, AccountServices>();
            services.AddScoped<IBlog, BlogServices>();
            services.AddScoped<ISuperAdmin, SuperAdminServices>();
            services.AddScoped<IInventory, InventoryServices>();

            services.AddAutoMapper(typeof(Startup));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            

            //app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors(x => x
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true) // allow any origin
                .AllowCredentials()); // allow credentials

            app.UseAuthentication();
            app.UseAuthorization();
            
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            //app.UseCors(builder =>
            //{
            //    builder
            //    .AllowAnyOrigin()
            //    .AllowAnyMethod()
            //    .AllowAnyHeader();
            //});
            

            // Enable Swagger middleware 
            app.UseSwagger();

            // specify the Swagger JSON endpoint.
          
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
            });

            app.UseWebSockets();
            app.UseMiddleware<WebSocketMiddleware>();



        }
    }
}

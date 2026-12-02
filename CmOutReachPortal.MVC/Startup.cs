using CmOutReachPortal.Application.Interfaces;
using CmOutReachPortal.Infra.Data.ContextDB;
using CmOutReachPortal.Infra.IoC;
using CmOutReachPortal.Infra.LoggerService;
using CmOutReachPortal.MVC.Services;
using LoggerService;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Session;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;


namespace CmOutReachPortal.MVC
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
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            services.AddDbContext<CmOutReachPortalDbContext>(options =>
            {
                options.UseSqlServer(GetDecryptedData(Configuration.GetConnectionString("ClientDatabase")));
            });
          
            services.Configure<MyConfiguration>(Configuration.GetSection("myConfiguration"));

            var v = Configuration.GetSection("myConfiguration").Get<MyConfiguration>();
            int timeout = v.ExpireMinutes;
            int timeoutsec = timeout * 60;

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromSeconds(timeoutsec);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            
            // Add DI Containers
            RegisterServices(services);
            // Add Distributed Memory Cache
            services.AddDistributedMemoryCache();
            // Add MVC and enable session state temp data provider and Razor runtime compilation
            services.AddMvc().AddSessionStateTempDataProvider().AddRazorRuntimeCompilation();
            // Set MVC compatibility version
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_3_0);
            // Add HttpContextAccessor
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //Cookie with Insecure or Improper or Missing SameSite attribute - VAPT
            //Added by anand Make all cookie strict and secure
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.Strict;
                options.Secure = CookieSecurePolicy.SameAsRequest; // This ensures cookies are only sent over HTTPS
            });
            //Added by anand cookie .AspNetCore.Session set to  strict
            services.AddAntiforgery(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Strict;
            });
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add(typeof(ErrorFilter));
            });

        }
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerManager logger)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                // app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.ConfigureExceptionHandler(logger);

            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                    context.Response.Headers["Cross-Origin-Embedder-Policy"] = "require-corp";  // COEP header
                    context.Response.Headers["Cross-Origin-Opener-Policy"] = "same-origin";  // COOP header
                    context.Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";  // CORP header
                    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                    return Task.CompletedTask;
                });
                await next();
            });

            app.UseCookiePolicy(
                new CookiePolicyOptions
                {
                    //chnage from Always to SameAsRequest so that both htttp/https will work but for prod deploymnet always set to "Always"
                    Secure = CookieSecurePolicy.Always  //Missing Secure Attribute in Encrypted Session (SSL) Cookie - VAPT

                });


            /*=====================================================START: MISSING CSP FROM Static Files (JS/Css files)================================================*/
            //24 June 2024  By Anand Tiwari
           
            var nonce = GenerateNonce();

            var formattedCsps = string.Format(
                "default-src 'self' gap: https://elmcoreoutreachdemo.eclerx.com/ ;" +// https://elmcoreoutreachdemo.eclerx.com/
                "font-src 'self' data:;" +
                "style-src 'self' 'unsafe-inline' ;" +
                "script-src 'nonce-{0}' 'strict-dynamic' http: https: https://elmcoreoutreachdemo.eclerx.com/;" +//'unsafe-inline'
                "img-src 'self' https://elmcoreoutreachdemo.eclerx.com/ data:;" +
                "object-src 'none';" +
                "base-uri 'none';" +
                "frame-ancestors 'none';", nonce
                );
            app.UseStaticFiles(new StaticFileOptions
            {

                OnPrepareResponse = ctx =>
                {
                    ctx.Context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                    // Content-Security-Policy for static files
                    ctx.Context.Response.Headers["Content-Security-Policy"] =
                        "default-src 'self';" +
                        "font-src 'self' data:;" +
                        "style-src 'self' 'unsafe-inline';" +
                        "script-src 'self';" +
                        "img-src 'self' data:;" +
                        "object-src 'none';" +
                        "base-uri 'self';" +
                        "frame-ancestors 'none';";
                    //ctx.Context.Response.Headers.Append("Content-Security-Policy", formattedCsps);
                    ctx.Context.Response.Headers.Append("Cache-Control", "no-store, no-cache");
                    ctx.Context.Response.Headers["Cross-Origin-Resource-Policy"] = "same-origin";
                    //ctx.Context.Response.Headers.Remove("Server");

                }
            });

            /*===========================================================================END==========================================================================*/
            app.UseSession();
            app.UseAuthentication();

            app.UseMiddleware<ContentSecurityPolicyMiddleware>();
            app.UseMiddleware<RefererValidationMiddleware>();
            app.Use(async (context, next) =>
            {
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers.Remove("Server");
                    context.Response.Headers.Remove("X-Powered-By");
                    return Task.CompletedTask;
                });

                await next();
            });
            app.UseRouting();
            app.UseAuthorization();
           // app.UseHttpsRedirection();           

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Login}/{action=Index}/{id?}");
            });

            
        }

        private static void RegisterServices(IServiceCollection services)
        {
            DependencyContainer.RegisterServices(services);
            services.AddScoped<IDocuSignService, DocuSignService>();
        }
        public string GetDecryptedData(string DecryptString)
        {
            Byte[] b = Convert.FromBase64String(DecryptString);
            return System.Text.ASCIIEncoding.ASCII.GetString(b);
        }
        public string GenerateNonce(int length = 16)
        {
            byte[] bytes = new byte[length];
            using (var random = RandomNumberGenerator.Create())
            {
                random.GetBytes(bytes);
            }
            return Convert.ToBase64String(bytes)
                .Replace("-", "") // Remove hyphens from base64 string
                .Replace("=", ""); // Remove padding equals signs
        }

    }
}

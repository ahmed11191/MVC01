using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace MVC01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // CreateHostBuilder(args).Build().Run();
            var webApplicationBuilder = WebApplication.CreateBuilder();
            #region ConfigureServices

            webApplicationBuilder.Services.AddControllersWithViews();
            #endregion
            #region Configure
            var app = webApplicationBuilder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Hello World!");
                });
            app.UseRouting();
            app.MapGet("/Ahmed", async context =>
            {
                await context.Response.WriteAsync("Hello Ahmed!");
            }); 
            #endregion

            app.Run(); 

            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapGet("/", async context =>
            //    {
            //        await context.Response.WriteAsync("Hello World!");
            //    });
            //});
        }

    }

        //public static IHostBuilder CreateHostBuilder(string[] args) =>
        //    Host.CreateDefaultBuilder(args)
        //        .ConfigureWebHostDefaults(webBuilder =>
        //        {
        //            webBuilder.UseStartup<Startup>();
        //        });
   // }
}

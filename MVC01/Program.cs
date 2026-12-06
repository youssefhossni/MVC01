using MVC01.MiddleWare;

namespace MVC01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //add built in razor pages
            //builder.Services.AddRazorPages();
            // add built in web apis services 
            // builder.Services.AddControllers();
            var app = builder.Build();

            app.UseMiddleware< RequestTimeMiddleWare>();
         //   app.Use(async (context, next)=>
         //   {
         //       Console.WriteLine("Hello youssef");
         //       await next.Invoke(context);
         //       Console.WriteLine( "Bye Bye" );
         //   }


                //);
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            // bto3 el login we register
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id:alpha:length(5)?}") //dh goz2 mn routing constraint 
                .WithStaticAssets();

            app.Run();
        }
    }
}

using Microsoft.AspNetCore.Builder;

namespace BackendInto1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //Service container
            builder.Services.AddControllersWithViews();


            var app = builder.Build();

            app.MapDefaultControllerRoute();

            app.Run();
        }
    }
}



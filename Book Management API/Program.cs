using Book_Management_API.midelware;
using Book_Management_API.model;
using Microsoft.OpenApi.Models;

namespace Book_Management_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Services.AddControllers();

           
            builder.Services.AddEndpointsApiExplorer();

           
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

          
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Book Management API V1");
                    c.RoutePrefix = string.Empty; 
                });
            }

           


            app.UseMiddleware<Exceptionmidelware>();

            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}

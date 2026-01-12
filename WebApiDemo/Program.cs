
namespace WebApiDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            //-----------------------------------------------------------------
            app.MapGet("/ping", () =>
            {
                string message = "Pong via GET";

                return message;
            });

            app.MapGet("/GetMessage", () =>
            {
                var message = new Message();
                message.Text = "hello from new message";

                return message;
            });

            app.MapPost("/PostMessage", (Message message) => 
            {
                string response = $"You sent: {message.Text}";

                return response;
            });

            app.Run();
        }
    }
}

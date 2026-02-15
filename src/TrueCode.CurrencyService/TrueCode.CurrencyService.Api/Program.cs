using System.Reflection;
using System.Text;

namespace TrueCode.CurrencyService.Api;

public class Program
{
    public static AssemblyName ServiceName = Assembly.GetExecutingAssembly().GetName();
        
    public static async Task Main(string[] args)
        => await CreateHostBuilder(args).Build().RunAsync();

    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host
            .CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder
                    .UseStartup<Startup>();
            });
    }
}
using ProductImporter.Interfaces;
using ProductImporter.Servicos;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder(args);

        builder.ConfigureServices(services =>
        {
            services.AddTransient<ILeitorDeProdutos, LeitorDeProdutosFalso>();
            services.AddTransient<IEscritorDeProdutos, EscritorDeProdutosNoConsole>();
            services.AddTransient<ProcessadorDeProdutos>();
        });

        var host = builder.Build();
        var importer = host.Services.GetRequiredService<ProcessadorDeProdutos>();
        importer.Processar();
    }
}
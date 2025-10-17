using ProductImporter.Interfaces;
using ProductImporter.Models;

namespace ProductImporter.Servicos
{
    public class EscritorDeProdutosNoConsole: IEscritorDeProdutos
    {
        public void Escrever(Produto produto)
        {
            Console.WriteLine($"ID: {produto.Id}, Nome: {produto.Nome}");
        }
    }
}

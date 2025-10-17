using ProductImporter.Models;

namespace ProductImporter.Interfaces
{
    public interface ILeitorDeProdutos
    {
        List<Produto> Ler();
    }
}

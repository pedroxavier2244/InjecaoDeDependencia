using ProductImporter.Interfaces;
using ProductImporter.Models;

public class LeitorDeProdutosFalso : ILeitorDeProdutos
    {
    public List<Produto> Ler()
    {         return new List<Produto>
        {
            new Produto { Id = 1, Nome = "Produto A" },
            new Produto { Id = 2, Nome = "Produto B" },
            new Produto { Id = 3, Nome = "Produto C" }
        };
    }
}


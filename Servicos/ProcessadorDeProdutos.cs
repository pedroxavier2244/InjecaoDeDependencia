using ProductImporter.Interfaces;

namespace ProductImporter.Servicos
{
    public class ProcessadorDeProdutos
    {
        private readonly ILeitorDeProdutos _leitor;
        private readonly IEscritorDeProdutos _escritor;
        public ProcessadorDeProdutos(ILeitorDeProdutos leitor,IEscritorDeProdutos escritor)
        {
            _leitor = leitor;
            _escritor = escritor;
        }

        public void Processar()
        {
            var produtos = _leitor.Ler();
            foreach (var produto in produtos)
            {
                _escritor.Escrever(produto);
            }
        }
    }
}

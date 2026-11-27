namespace LojaControle
{
    public class ProdutoVestuario : Produto
    {
        private string tamanho;
        private bool foraDeColecao;

        public string Tamanho { get => tamanho; set => tamanho = value; }
        public bool ForaDeColecao { get => foraDeColecao; set => foraDeColecao = value; }

        public ProdutoVestuario(string nome, double preco, int quantidade, string tamanho, bool foraDeColecao)
            : base(nome, preco, quantidade)
        {
            this.tamanho = tamanho;
            this.foraDeColecao = foraDeColecao;
        }

        public override string ObterTipo()
        {
            return "Vestuário";
        }

        public override string ObterDetalhes()
        {
            if (ForaDeColecao)
            {
                return $"Tamanho: {Tamanho} (fora de coleção)";
            }
            return $"Tamanho: {Tamanho}";
        }

        // fora de colecao = 40%, colecao atual = 10%
        public override double CalcularDesconto()
        {
            if (ForaDeColecao)
            {
                return Math.Round(Preco * 0.40, 2);
            }
            else
            {
                return Math.Round(Preco * 0.10, 2);
            }
        }
    }
}

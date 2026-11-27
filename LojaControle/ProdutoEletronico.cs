namespace LojaControle
{
    public class ProdutoEletronico : Produto
    {
        private int garantia;

        public int Garantia { get => garantia; set => garantia = value; }

        public ProdutoEletronico(string nome, double preco, int quantidade, int garantia)
            : base(nome, preco, quantidade)
        {
            this.garantia = garantia;
        }

        public override string ObterTipo()
        {
            return "Eletrônico";
        }

        public override string ObterDetalhes()
        {
            return $"Garantia: {Garantia} meses";
        }

        // 1000 reais ou mais = 15%, abaixo disso = 10%
        public override double CalcularDesconto()
        {
            if (Preco >= 1000)
            {
                return Math.Round(Preco * 0.15, 2);
            }
            else
            {
                return Math.Round(Preco * 0.10, 2);
            }
        }
    }
}

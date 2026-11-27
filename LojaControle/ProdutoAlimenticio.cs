namespace LojaControle
{
    public class ProdutoAlimenticio : Produto
    {
        private DateTime validade;

        public DateTime Validade { get => validade; set => validade = value; }

        public ProdutoAlimenticio(string nome, double preco, int quantidade, DateTime validade)
            : base(nome, preco, quantidade)
        {
            this.validade = validade.Date;
        }

        public int DiasParaVencer()
        {
            int dias = (Validade - DateTime.Today).Days;
            return dias;
        }

        public override bool Vencido()
        {
            return DiasParaVencer() < 0;
        }

        public override string ObterTipo()
        {
            return "Alimentício";
        }

        public override string ObterDetalhes()
        {
            return $"Validade: {Validade:dd/MM/yyyy} ({DiasParaVencer()} dias)";
        }

        // ate 7 dias = 30%, de 8 ate 30 dias = 15%, depois disso sem desconto
        public override double CalcularDesconto()
        {
            int dias = DiasParaVencer();

            if (dias >= 0 && dias <= 7)
            {
                return Math.Round(Preco * 0.30, 2);
            }
            else if (dias >= 8 && dias <= 30)
            {
                return Math.Round(Preco * 0.15, 2);
            }
            else
            {
                return 0;
            }
        }
    }
}

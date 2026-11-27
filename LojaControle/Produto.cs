namespace LojaControle
{
    // classe pai dos produtos
    public class Produto : IDesconto
    {
        private int codigo;
        private string nome;
        private double preco;
        private int quantidade;

        public int Codigo { get => codigo; set => codigo = value; }
        public string Nome { get => nome; set => nome = value; }
        public double Preco { get => preco; set => preco = value; }
        public int Quantidade { get => quantidade; set => quantidade = value; }

        public Produto(string nome, double preco, int quantidade)
        {
            this.nome = nome;
            this.preco = preco;
            this.quantidade = quantidade;
        }

        public virtual string ObterTipo()
        {
            return "Produto";
        }

        public virtual string ObterDetalhes()
        {
            return "";
        }

        // as classes filhas mudam esse metodo
        public virtual double CalcularDesconto()
        {
            return 0;
        }

        // so o alimento pode vencer
        public virtual bool Vencido()
        {
            return false;
        }

        public double PrecoComDesconto()
        {
            return Preco - CalcularDesconto();
        }
    }
}

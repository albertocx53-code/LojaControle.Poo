namespace LojaControle
{
    // guarda os produtos e faz o cadastro, a busca, a remocao e a venda
    public class Loja
    {
        private List<Produto> produtos = new List<Produto>();
        private int proximoCodigo = 1;
        private double totalVendido = 0;

        public double TotalVendido { get => totalVendido; }

        public List<Produto> Todos()
        {
            return produtos;
        }

        public void Adicionar(Produto produto)
        {
            if (produto.Nome == "")
            {
                throw new Exception("Digite o nome do produto.");
            }
            if (produto.Preco <= 0)
            {
                throw new Exception("O preço tem que ser maior que zero.");
            }
            if (produto.Quantidade < 0)
            {
                throw new Exception("A quantidade não pode ser negativa.");
            }
            if (produto.Vencido())
            {
                throw new Exception("Não pode cadastrar produto vencido.");
            }

            produto.Codigo = proximoCodigo;
            proximoCodigo++;
            produtos.Add(produto);
        }

        public Produto Buscar(int codigo)
        {
            foreach (Produto produto in produtos)
            {
                if (produto.Codigo == codigo)
                {
                    return produto;
                }
            }
            throw new Exception("Produto não encontrado.");
        }

        public void Remover(int codigo)
        {
            Produto produto = Buscar(codigo);
            produtos.Remove(produto);
        }

        public double Vender(int codigo, int quantidade)
        {
            Produto produto = Buscar(codigo);

            if (quantidade <= 0)
            {
                throw new Exception("A quantidade da venda tem que ser maior que zero.");
            }
            if (produto.Vencido())
            {
                throw new Exception("Esse produto está vencido e não pode ser vendido.");
            }
            if (quantidade > produto.Quantidade)
            {
                throw new Exception($"Estoque insuficiente. Tem só {produto.Quantidade} unidades.");
            }

            double total = produto.PrecoComDesconto() * quantidade;
            produto.Quantidade = produto.Quantidade - quantidade;
            totalVendido = totalVendido + total;
            return total;
        }

        public int ItensEmEstoque()
        {
            int total = 0;
            foreach (Produto produto in produtos)
            {
                total = total + produto.Quantidade;
            }
            return total;
        }

        public double ValorEmEstoque()
        {
            double total = 0;
            foreach (Produto produto in produtos)
            {
                total = total + produto.Preco * produto.Quantidade;
            }
            return total;
        }

        // produtos para testar o sistema
        public void CarregarExemplos()
        {
            Adicionar(new ProdutoAlimenticio("Leite Integral 1L", 6.50, 40, DateTime.Today.AddDays(5)));
            Adicionar(new ProdutoAlimenticio("Arroz Tipo 1 5kg", 28.90, 25, DateTime.Today.AddDays(20)));
            Adicionar(new ProdutoAlimenticio("Biscoito Recheado", 4.20, 60, DateTime.Today.AddDays(120)));
            Adicionar(new ProdutoEletronico("Fone Bluetooth", 189.90, 15, 12));
            Adicionar(new ProdutoEletronico("Smart TV 50 polegadas", 2599.00, 5, 24));
            Adicionar(new ProdutoVestuario("Camiseta Básica", 49.90, 30, "M", false));
            Adicionar(new ProdutoVestuario("Jaqueta de Inverno", 249.90, 8, "G", true));
        }
    }
}

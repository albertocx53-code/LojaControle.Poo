namespace LojaControle
{
    public partial class TelaPrincipal : Form
    {
        private Loja loja = new Loja();

        public TelaPrincipal()
        {
            InitializeComponent();

            cmbTipo.SelectedIndex = 0;
            cmbTamanho.SelectedIndex = 2;
            dtpValidade.Value = DateTime.Today.AddDays(30);

            AtualizarTela();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            try
            {
                Produto produto = CriarProduto();
                loja.Adicionar(produto);
                LimparCampos();
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Atenção");
            }
            finally
            {
                AtualizarTela();
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = CodigoSelecionado();
                Produto produto = loja.Buscar(codigo);

                DialogResult resposta = MessageBox.Show($"Deseja remover {produto.Nome}?", "Remover", MessageBoxButtons.YesNo);

                if (resposta == DialogResult.Yes)
                {
                    loja.Remover(codigo);
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Atenção");
            }
            finally
            {
                AtualizarTela();
            }
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = CodigoSelecionado();
                int quantidade;

                if (!int.TryParse(txtQtdVenda.Text, out quantidade))
                {
                    throw new Exception("Digite uma quantidade válida para a venda.");
                }

                double total = loja.Vender(codigo, quantidade);
                MessageBox.Show($"Venda feita!\nTotal com desconto: {total:C2}", "Venda");
            }
            catch (Exception erro)
            {
                MessageBox.Show(erro.Message, "Atenção");
            }
            finally
            {
                AtualizarTela();
            }
        }

        private void btnExemplos_Click(object sender, EventArgs e)
        {
            loja.CarregarExemplos();
            btnExemplos.Enabled = false;
            AtualizarTela();
        }

        // libera so os campos do tipo escolhido
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            dtpValidade.Enabled = cmbTipo.SelectedIndex == 0;
            txtGarantia.Enabled = cmbTipo.SelectedIndex == 1;
            cmbTamanho.Enabled = cmbTipo.SelectedIndex == 2;
            chkForaColecao.Enabled = cmbTipo.SelectedIndex == 2;
        }

        // cria o produto de acordo com o tipo escolhido
        private Produto CriarProduto()
        {
            string nome = txtNome.Text.Trim();
            double preco;
            int quantidade;

            if (!double.TryParse(txtPreco.Text, out preco))
            {
                throw new Exception("Digite um preço válido.");
            }

            if (!int.TryParse(txtQuantidade.Text, out quantidade))
            {
                throw new Exception("Digite uma quantidade válida.");
            }

            if (cmbTipo.SelectedIndex == 0)
            {
                return new ProdutoAlimenticio(nome, preco, quantidade, dtpValidade.Value);
            }
            else if (cmbTipo.SelectedIndex == 1)
            {
                int garantia;
                if (!int.TryParse(txtGarantia.Text, out garantia))
                {
                    throw new Exception("Digite a garantia em meses.");
                }
                return new ProdutoEletronico(nome, preco, quantidade, garantia);
            }
            else
            {
                return new ProdutoVestuario(nome, preco, quantidade, cmbTamanho.Text, chkForaColecao.Checked);
            }
        }

        private int CodigoSelecionado()
        {
            if (dgvProdutos.CurrentRow == null)
            {
                throw new Exception("Selecione um produto na tabela.");
            }

            return Convert.ToInt32(dgvProdutos.CurrentRow.Cells[0].Value);
        }

        private void LimparCampos()
        {
            txtNome.Text = "";
            txtPreco.Text = "";
            txtQuantidade.Text = "";
            chkForaColecao.Checked = false;
            txtNome.Focus();
        }

        // mostra os produtos na tabela e o resumo embaixo
        private void AtualizarTela()
        {
            dgvProdutos.Rows.Clear();

            foreach (Produto produto in loja.Todos())
            {
                dgvProdutos.Rows.Add(
                    produto.Codigo,
                    produto.ObterTipo(),
                    produto.Nome,
                    produto.Preco.ToString("C2"),
                    produto.Quantidade,
                    produto.CalcularDesconto().ToString("C2"),
                    produto.PrecoComDesconto().ToString("C2"),
                    produto.ObterDetalhes());
            }

            lblResumo.Text = $"Produtos: {loja.Todos().Count}   |   Itens em estoque: {loja.ItensEmEstoque()}   |   "
                + $"Valor em estoque: {loja.ValorEmEstoque():C2}   |   Total vendido: {loja.TotalVendido:C2}";
        }
    }
}

using System.Drawing.Text;

namespace MongoCRUDApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private ProdutoService _service = new ProdutoService();

        private void Form1_Load(object sender, EventArgs e)
        {
            ListarProdutos();
        }
        private void ListarProdutos()
        {
            var produtos = _service.ListarTodos();
            dataGridView1.DataSource = produtos;
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            try { } catch { }
            var produto = new Produto
            {
                Nome = txtNome.Text,
                Preco = decimal.Parse(txtPreco.Text),
                Quantidade = int.Parse(txtQuantidade.Text)
            };
            _service.Inserir(produto);
            ListarProdutos();
            LimparCampos();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            try { } catch { }
            ListarProdutos();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            try { } catch { }
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Selecione um produto para atualizar.");
                return;
            }
            var produto = new Produto
            {
                Nome = txtNome.Text,
                Preco = decimal.Parse(txtPreco.Text),
                Quantidade = int.Parse(txtQuantidade.Text)
            };
            _service.Atualizar(txtId.Text, produto);
            ListarProdutos();
            LimparCampos();
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            try { } catch { }
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Selecione um produto para deletar.");
                return;
            }
            if (MessageBox.Show("Deseja deletar este produto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _service.Deletar(txtId.Text);
                ListarProdutos();
                LimparCampos();
            }
        }
        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtPreco.Clear();
            txtQuantidade.Clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            { 
                var row = dataGridView1.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtNome.Text = row.Cells["Nome"].Value.ToString();
                txtPreco.Text = row.Cells["Preco"].Value.ToString();
                txtQuantidade.Text = row.Cells["Quantidade"].Value.ToString();
            }
        }
    }
}
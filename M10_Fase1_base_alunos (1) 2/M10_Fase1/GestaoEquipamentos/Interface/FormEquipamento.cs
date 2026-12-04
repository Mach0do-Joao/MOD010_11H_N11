using System;
using System.Windows.Forms;
using GestaoEquipamentos.Modelo;

namespace GestaoEquipamentos.Interface
{
    public partial class FormEquipamento : Form
    {
        // O equipamento criado no modo adicionar (o FormPrincipal vai buscá-lo aqui)
        public Equipamento EquipamentoCriado;

        // No modo editar aponta para o equipamento a alterar; no modo adicionar fica null
        private Equipamento equipamentoEmEdicao;

        // Construtor para ADICIONAR
        public FormEquipamento()
        {
            InitializeComponent();
            Text = "Adicionar equipamento";
            nudAno.Minimum = Equipamento.ANO_MINIMO_AQUISICAO;
            nudAno.Maximum = DateTime.Today.Year;
            nudAno.Value = DateTime.Today.Year;
        }

        // Construtor para EDITAR: recebe o equipamento que está selecionado na lista
        public FormEquipamento(Equipamento equipamento)
        {
            InitializeComponent();
            Text = "Editar equipamento";
            nudAno.Minimum = Equipamento.ANO_MINIMO_AQUISICAO;
            nudAno.Maximum = DateTime.Today.Year;

            equipamentoEmEdicao = equipamento;
            txtMarca.Text = equipamento.marca;
            txtModelo.Text = equipamento.modelo;
            txtSala.Text = equipamento.sala;
            nudAno.Value = equipamento.anoAquisicao;
            nudPreco.Value = equipamento.ObterPrecoCompra();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string marca = txtMarca.Text.Trim();
            string modelo = txtModelo.Text.Trim();
            string sala = txtSala.Text.Trim();
            int anoAquisicao = (int)nudAno.Value;           // conversão explícita (cast): decimal -> int
            decimal precoCompra = nudPreco.Value;

            // Validar TUDO antes de criar ou alterar o objeto
            if (marca == "" || modelo == "" || sala == "")
            {
                MessageBox.Show("Preencha a marca, o modelo e a sala.", "Dados em falta",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (precoCompra <= 0)
            {
                MessageBox.Show("O preço tem de ser maior do que zero.", "Dados inválidos",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (equipamentoEmEdicao == null)
            {
                // Modo ADICIONAR: cria um objeto NOVO
                EquipamentoCriado = new Equipamento(marca, modelo, sala, anoAquisicao, precoCompra);
            }
            else
            {
                // Modo EDITAR: altera o objeto que já existe (não cria nenhum objeto novo)
                equipamentoEmEdicao.marca = marca;
                equipamentoEmEdicao.modelo = modelo;
                equipamentoEmEdicao.sala = sala;
                equipamentoEmEdicao.anoAquisicao = anoAquisicao;
                equipamentoEmEdicao.AlterarPrecoCompra(precoCompra);
            }

            DialogResult = DialogResult.OK;     // fecha o formulário e devolve OK a quem o abriu
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO Fase 6: ativar só o grupo do tipo escolhido (grpComputador, grpImpressora, grpProjetor)
        }
    }
}

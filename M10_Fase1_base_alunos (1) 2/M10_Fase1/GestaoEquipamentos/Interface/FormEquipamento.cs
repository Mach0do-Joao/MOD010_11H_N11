using System;
using System.Windows.Forms;
using GestaoEquipamentos.Modelo;

namespace GestaoEquipamentos.Interface
{
    public partial class FormEquipamento : Form
    {
        // Propriedade automática: leitura pública e escrita apenas dentro de FormEquipamento
        public Equipamento EquipamentoCriado { get; private set; }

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
            txtMarca.Text = equipamento.Marca;
            txtModelo.Text = equipamento.Modelo;
            txtNumeroSerie.Text = equipamento.NumeroSerie;
            txtSala.Text = equipamento.Sala;
            nudAno.Value = equipamento.AnoAquisicao;
            nudPreco.Value = equipamento.PrecoCompra;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string marca = txtMarca.Text.Trim();
            string modelo = txtModelo.Text.Trim();
            string numeroSerie = txtNumeroSerie.Text.Trim();
            string sala = txtSala.Text.Trim();
            int anoAquisicao = (int)nudAno.Value;
            decimal precoCompra = nudPreco.Value;

            // Acumular todos os erros antes de criar ou alterar o objeto
            string erros = "";

            if (!Equipamento.TextoValido(marca))
            {
                erros += "- Marca inválida (mínimo 2 caracteres)." + Environment.NewLine;
            }

            if (!Equipamento.TextoValido(modelo))
            {
                erros += "- Modelo inválido (mínimo 2 caracteres)." + Environment.NewLine;
            }

            if (!Equipamento.NumeroSerieValido(numeroSerie))
            {
                erros += "- Número de série inválido (mínimo 5 caracteres)." + Environment.NewLine;
            }

            if (!Equipamento.TextoValido(sala))
            {
                erros += "- Sala inválida (mínimo 2 caracteres)." + Environment.NewLine;
            }

            if (!Equipamento.AnoValido(anoAquisicao))
            {
                erros += $"- Ano de aquisição inválido ({Equipamento.ANO_MINIMO_AQUISICAO} a {DateTime.Today.Year})." + Environment.NewLine;
            }

            if (!Equipamento.PrecoValido(precoCompra))
            {
                erros += "- Preço de compra inválido (tem de ser maior que 0)." + Environment.NewLine;
            }

            if (erros != "")
            {
                MessageBox.Show(erros, "Dados inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (equipamentoEmEdicao == null)
            {
                // Modo ADICIONAR: cria um objeto NOVO
                EquipamentoCriado = new Equipamento(marca, modelo, numeroSerie, sala, anoAquisicao, precoCompra);
            }
            else
            {
                // Modo EDITAR: altera o objeto que já existe (não cria nenhum objeto novo)
                equipamentoEmEdicao.Marca = marca;
                equipamentoEmEdicao.Modelo = modelo;
                equipamentoEmEdicao.NumeroSerie = numeroSerie;
                equipamentoEmEdicao.Sala = sala;
                equipamentoEmEdicao.AnoAquisicao = anoAquisicao;
                equipamentoEmEdicao.PrecoCompra = precoCompra;
            }

            DialogResult = DialogResult.OK;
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

//porque é que AnosDeUso não tem um campo para guardar o valor? O que aconteceria no ano seguinte se tivesse? 

/*AnosDeUso não tem um campo privado porque o valor depende da data atual (DateTime.Today.Year - AnoAquisicao) e não é um dado fixo do equipamento. 
 * Se guardasse o resultado num campo no momento em que o objeto é criado, no ano seguinte continuava a mostrar o valor antigo 
 * (por exemplo, 3 anos em vez de 4 anos) até o equipamento ser editado ou a aplicação ser reiniciada com nova 
 * criação — ou nem sequer atualizava sozinho com a mudança de ano. Ao calcular sempre na leitura (get), devolve 
 * sempre o número de anos atualizado em relação ao ano corrente.*/

// com { get; private set; }, quem pode ler o EquipamentoCriado? Quem o pode alterar? Experimenta escrever form.EquipamentoCriado = null; no FormPrincipal.

/*Com public Equipamento EquipamentoCriado { get; private set; }, qualquer classe (como o FormPrincipal) pode ler a propriedade porque o get é público,
 * mas apenas o próprio FormEquipamento a pode alterar porque o set é private. Se escreveres form.EquipamentoCriado = null; no FormPrincipal, o compilador 
 * dá erro (CS0272) porque o acessor de escrita não é acessível fora do FormEquipamento.*/
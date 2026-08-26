using System;
using System.Data;
using System.Windows.Forms;
using WfaVendas.VendasDataSetTableAdapters;

namespace WfaVendas
{
    public partial class FrmCadClientes : Form
    {
        // Controla se estamos em modo de inclusão (true) ou edição (false)
        bool incluir;

        public FrmCadClientes()
        {
            InitializeComponent();
        }

        // ─── Carregamento ─────────────────────────────────────────────────────
        private void FrmCadClientes_Load(object sender, EventArgs e)
        {
            // Carrega todos os clientes na grade ao abrir o formulário
            pc_clientesTableAdapter.Fill(this.vendasDataSet.pc_clientes);
        }

        // ─── Métodos auxiliares (padrão do professor — iteração por Controls) ──
        private void HabilitaCampos(Control componente, bool hab)
        {
            foreach (Control control in componente.Controls)
            {
                if (control is TextBox)
                    ((TextBox)control).Enabled = hab;
                else if (control is MaskedTextBox)
                    ((MaskedTextBox)control).Enabled = hab;
                else if (control is DateTimePicker)
                    ((DateTimePicker)control).Enabled = hab;
            }
        }

        private void HabilitaBotoes(Control componente, bool hab)
        {
            foreach (Control control in componente.Controls)
            {
                if (control is Button)
                {
                    ((Button)control).Enabled = hab;
                    // Gravar e Cancelar ficam invertidos em relação aos demais
                    if (control.Name == "btnGravar" || control.Name == "btnCancelar")
                        control.Enabled = !hab;
                }
            }
        }

        private void LimpaCampos(Control componente)
        {
            foreach (Control control in componente.Controls)
            {
                if (control is TextBox)
                    ((TextBox)control).Clear();
                else if (control is MaskedTextBox)
                    ((MaskedTextBox)control).Clear();
                else if (control is DateTimePicker)
                    ((DateTimePicker)control).Value = DateTime.Now;
            }
        }

        // ─── Sair ─────────────────────────────────────────────────────────────
        // (nome mantido igual ao original para compatibilidade com o Designer)
        private void btnSair_Click_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ─── Cancelar ─────────────────────────────────────────────────────────
        private void btnCancelar_Click_Click(object sender, EventArgs e)
        {
            HabilitaBotoes(this, true);
            HabilitaCampos(this, false);
            LimpaCampos(this);
            incluir = false;
        }

        // ─── Incluir ──────────────────────────────────────────────────────────
        private void btnIncluir_Click_Click(object sender, EventArgs e)
        {
            HabilitaBotoes(this, false);
            HabilitaCampos(this, true);
            LimpaCampos(this);
            // cod_cli é gerado automaticamente pelo banco (IDENTITY); nunca editável
            txtCod_cli.Enabled = false;
            incluir = true;
            txtNome.Focus();
        }

        // ─── Editar ───────────────────────────────────────────────────────────
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (pc_clientesBindingSource.Current == null)
            {
                MessageBox.Show("Selecione um cliente primeiro!", "Erro:",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Lê os dados da linha selecionada via BindingSource (padrão do professor)
            DataRowView linhaAtual = (DataRowView)pc_clientesBindingSource.Current;

            HabilitaCampos(this, true);
            txtCod_cli.Enabled = false;   // código não pode ser alterado
            HabilitaBotoes(this, false);

            txtCod_cli.Text  = linhaAtual["cod_cli"].ToString();
            txtNome.Text     = linhaAtual["nome"].ToString();
            txtEndereco.Text = linhaAtual["endereco"].ToString();
            txtCidade.Text   = linhaAtual["cidade"].ToString();
            txtBairro.Text   = linhaAtual["bairro"].ToString();
            mskUf.Text       = linhaAtual["uf"].ToString();
            mskCep.Text      = linhaAtual["cep"].ToString();
            mskTelefone.Text = linhaAtual["telefone"].ToString();
            dtpDatanasc.Value = Convert.ToDateTime(linhaAtual["datanasc"].ToString());

            incluir = false;
            txtNome.Focus();
        }

        // ─── Gravar ───────────────────────────────────────────────────────────
        private void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                if (incluir)
                {
                    // INSERT — cod_cli não é enviado (gerado pelo banco via IDENTITY)
                    pc_clientesTableAdapter.Insert(
                        txtNome.Text,
                        txtEndereco.Text,
                        txtCidade.Text,
                        txtBairro.Text,
                        mskUf.Text,
                        mskCep.Text,
                        mskTelefone.Text,   // ← bug corrigido: era mskCep.Text no projeto original
                        dtpDatanasc.Value);

                    MessageBox.Show("Incluído com sucesso!", "Aviso:",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // UPDATE — usa cod_cli como chave WHERE
                    pc_clientesTableAdapter.Update(
                        txtNome.Text,
                        txtEndereco.Text,
                        txtCidade.Text,
                        txtBairro.Text,
                        mskUf.Text,
                        mskCep.Text,
                        mskTelefone.Text,   // ← bug corrigido: era mskCep.Text no projeto original
                        dtpDatanasc.Value,
                        int.Parse(txtCod_cli.Text));

                    MessageBox.Show("Alterado com sucesso!", "Aviso:",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Recarrega a grade e volta ao modo consulta (padrão do professor)
                FrmCadClientes_Load(null, null);
                btnCancelar_Click_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro:\n{ex.Message}", "Erro:",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Excluir ──────────────────────────────────────────────────────────
        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (pc_clientesBindingSource.Current == null)
            {
                MessageBox.Show("Selecione um cliente primeiro!", "Erro ao excluir:",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string id = ((DataRowView)pc_clientesBindingSource.Current)["cod_cli"].ToString();

            if (MessageBox.Show($"Deseja mesmo excluir o cliente de código {id}?",
                "Atenção:", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                try
                {
                    pc_clientesTableAdapter.Delete(int.Parse(id));
                    FrmCadClientes_Load(null, null);
                    MessageBox.Show("Excluído com sucesso!", "Exclusão:",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ocorreu um erro:\n{ex.Message}", "Erro:",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ─── Pesquisar (padrão de dois cliques do professor) ──────────────────
        // Primeiro clique: habilita txtNome para o usuário digitar o termo
        // Segundo clique: executa a busca usando FillByNome
        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (txtNome.Enabled == false)
            {
                // Primeiro clique: avisa e habilita o campo Nome para digitação
                txtNome.Enabled = true;
                txtNome.Focus();
                HabilitaBotoes(this, false);
                btnPesquisar.Enabled = true;
                btnGravar.Enabled = false;
                btnCancelar.Enabled = false;
                MessageBox.Show("Digite o nome desejado ou parte dele.", "Pesquisa",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Segundo clique: executa a busca e volta ao modo consulta
                pc_clientesTableAdapter.FillByNome(
                    this.vendasDataSet.pc_clientes, "%" + txtNome.Text + "%");
                btnCancelar_Click_Click(null, null);
            }
        }

        // ─── Stubs de eventos gerados pelo Designer (mantidos para compilação) ─
        private void pc_clientesBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.pc_clientesBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vendasDataSet);
        }

        private void datanascLabel_Click(object sender, EventArgs e) { }
        private void mskUf_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void txtCod_cli_TextChanged(object sender, EventArgs e) { }
        private void nomeLabel_Click(object sender, EventArgs e) { }
        private void txtNome_TextChanged(object sender, EventArgs e) { }
        private void enderecoLabel_Click(object sender, EventArgs e) { }
        private void txtEndereco_TextChanged(object sender, EventArgs e) { }
        private void cidadeLabel_Click(object sender, EventArgs e) { }
        private void txtCidade_TextChanged(object sender, EventArgs e) { }
        private void bairroLabel_Click(object sender, EventArgs e) { }
        private void txtBairro_TextChanged(object sender, EventArgs e) { }
        private void ufLabel_Click(object sender, EventArgs e) { }
        private void mskCep_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void cepLabel_Click(object sender, EventArgs e) { }
        private void cod_cliLabel_Click(object sender, EventArgs e) { }
        private void telefoneLabel_Click(object sender, EventArgs e) { }
        private void mskTelefone_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void dtpDatanasc_ValueChanged(object sender, EventArgs e) { }
        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvClientes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
    }
}

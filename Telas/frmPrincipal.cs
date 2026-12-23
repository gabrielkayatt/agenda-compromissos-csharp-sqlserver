using Calendario.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calendario
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }


        // Dicionário para guardar os compromissos
        private Dictionary<DateTime, string> compromissos = new Dictionary<DateTime, string>();

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            atualizarCalendario();

            // Posicionar os botões
            btnCadastrar.Enabled = true;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        private void Calendario_DateChanged(object sender, DateRangeEventArgs e)
        {
            // Mostrar a data selecionada no textBox
            txbData.Text = Calendario.SelectionStart.ToShortDateString();

            DataTable compromissos = Compromisso.buscar(txbData.Text);

            // Limpar o listBox
            lstCompromissos.Items.Clear();

            foreach(DataRow linha in compromissos.Rows)
            {
                lstCompromissos.Items.Add(
                    $"{linha["id_compromisso"]} - " +
                    $"{linha["nome"]} - " +
                    $"{Convert.ToDateTime(linha["data_inicio"]).ToString("dd/MM/yyyy")} - " +
                    $"{Convert.ToDateTime(linha["data_fim"]).ToString("dd/MM/yyyy")} - " +
                    $"{linha["hora_inicio"]} - " +
                    $"{linha["hora_fim"]} - " +
                    $"{linha["local"]}"
                    );
            }
        }

        private void lstCompromissos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Separar as informações pelo caractere '-'
            string[] dados = lstCompromissos.SelectedItem.ToString().Split('-'); 
            
            txbId.Text = dados[0];
            txbCompromisso.Text = dados[1];
            txbDtInicio.Text = dados[2];
            txbDtFim.Text = dados[3];
            txbHrInicio.Text = dados[4];
            txbHrFim.Text = dados[5];
            txbLocal.Text = dados[6];

            btnCadastrar.Enabled = false;
            btnAlterar.Enabled = true;
            btnExcluir.Enabled = true;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            limpar();
        }



        public void limpar()
        {
            txbId.Clear();
            txbCompromisso.Clear();
            txbDtInicio.Clear();
            txbDtFim.Clear();
            txbHrInicio.Clear();
            txbHrFim.Clear();
            txbLocal.Clear();

            lstCompromissos.Items.Clear();

            btnCadastrar.Enabled = true;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (verifica())
            {
                Compromisso novo = new Compromisso(txbCompromisso.Text, txbDtInicio.Text,
                    txbDtFim.Text, txbHrInicio.Text, txbHrFim.Text, txbLocal.Text);
                novo.insere();
                MessageBox.Show("Compromisso cadastrado", "Aviso", MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
                limpar();
                atualizarCalendario();
            }
        }


        private bool verifica()
        {
            if(txbCompromisso.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txbCompromisso.Focus();
                return false;
            }

            if (txbDtInicio.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txbDtInicio.Focus();
                return false;
            }

            if (txbDtFim.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txbDtFim.Focus();
                return false;
            }

            if (txbHrInicio.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txbHrInicio.Focus();
                return false;
            }

            if (txbHrFim.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txbHrFim.Focus();
                return false;
            }

            if (txbLocal.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txbLocal.Focus();
                return false;
            }

            return true;
        }




        private void atualizarCalendario()
        {
            // Buscar os dados no banco
            List<(DateTime, string)> dadosCompromisso = Compromisso.buscarInicio();

            // Adicionar ao dicionário
            foreach (var (data, nome) in dadosCompromisso)
            {
                // Associa a data ao nome do compromisso
                compromissos[data] = nome;
            }

            // Destacar as datas no calendário
            Calendario.BoldedDates = compromissos.Keys.ToArray();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (verifica())
            {
                Compromisso altera = new Compromisso(int.Parse(txbId.Text), txbCompromisso.Text, txbDtInicio.Text,
                    txbDtFim.Text, txbHrInicio.Text, txbHrFim.Text, txbLocal.Text);
                altera.altera();
                MessageBox.Show("Compromisso alterado", "Aviso", MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);
                limpar();
                atualizarCalendario();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            DialogResult pergunta = MessageBox.Show("Deseja excluir este compromisso?",
                "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(pergunta == DialogResult.Yes)
            {
                Compromisso remove = new Compromisso(int.Parse(txbId.Text));
                remove.excluir();
                MessageBox.Show("Compromisso excluído", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                limpar();
                atualizarCalendario();
            }
        }
    }
}

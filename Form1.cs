using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EX7
{
    public partial class Form1 : Form
    {
        List<Funcionario> funcionarios = new List<Funcionario>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnFuncFabrica_Click(object sender, EventArgs e)
        {
            try
            {
                FuncionarioFabrica f = new FuncionarioFabrica();

                f.Codigo = Convert.ToInt32(txtCodigo.Text);
                f.Nome = txtNome.Text;
                f.Salario = Convert.ToDouble(txtSalario.Text);
                f.HoraExtra = Convert.ToDouble(txtHoraExtra.Text);

                funcionarios.Add(f);

                MessageBox.Show("Funcionário de Fábrica cadastrado com sucesso!");
                txtCodigo.Clear();
                txtNome.Clear();
                txtSalario.Clear();
                txtHoraExtra.Clear();
                txtCodigo.Focus();

            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFuncVendedor_Click(object sender, EventArgs e)
        {
            try
            {
                FuncionarioVendedor f = new FuncionarioVendedor();

                f.Codigo = Convert.ToInt32(txtCodigo.Text);
                f.Nome = txtNome.Text;
                f.Salario = Convert.ToDouble(txtSalario.Text);
                f.MetaVendaMes = Convert.ToDouble(txtMetaVenda.Text);
                f.VendaMes = Convert.ToDouble(txtVenda.Text);
                f.PorcentagemSobreVendas = Convert.ToInt32(txtPorcentagem.Text);

                funcionarios.Add(f);

                MessageBox.Show("Funcionário Vendedor cadastrado com sucesso!");
                txtCodigo.Clear();
                txtNome.Clear();
                txtSalario.Clear();
                txtMetaVenda.Clear();
                txtVenda.Clear();
                txtPorcentagem.Clear();
                txtCodigo.Focus();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnFuncGerente_Click(object sender, EventArgs e)
        {
            try
            {
                FuncionarioGerente f = new FuncionarioGerente();

                f.Codigo = Convert.ToInt32(txtCodigo.Text);
                f.Nome = txtNome.Text;
                f.Salario = Convert.ToDouble(txtSalario.Text);
                f.Bonus = Convert.ToDouble(txtBonus.Text);
                f.Area = txtArea.Text;

                funcionarios.Add(f);

                MessageBox.Show("Funcionário Gerente cadastrado com sucesso!");
                txtCodigo.Clear();
                txtNome.Clear();
                txtSalario.Clear();
                txtBonus.Clear();
                txtArea.Clear();
                txtCodigo.Focus();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            txtExibir.Clear();

            foreach(Funcionario f in funcionarios)
            {
                txtExibir.Text += f.ToString() + Environment.NewLine;
            }
        }
    }
}

namespace EX7
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtSalario = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txtHoraExtra = new System.Windows.Forms.TextBox();
            this.txtBonus = new System.Windows.Forms.TextBox();
            this.txtArea = new System.Windows.Forms.TextBox();
            this.txtMetaVenda = new System.Windows.Forms.TextBox();
            this.txtVenda = new System.Windows.Forms.TextBox();
            this.txtPorcentagem = new System.Windows.Forms.TextBox();
            this.btnFuncFabrica = new System.Windows.Forms.Button();
            this.btnFuncGerente = new System.Windows.Forms.Button();
            this.btnFuncVendedor = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtExibir = new System.Windows.Forms.TextBox();
            this.btnListar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Location = new System.Drawing.Point(631, 146);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Funcionário Gerente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(34, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(198, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Funcionário Fábrica";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(316, 146);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(221, 24);
            this.label4.TabIndex = 3;
            this.label4.Text = "Funcionário Vendedor";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(249, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(410, 37);
            this.label5.TabIndex = 4;
            this.label5.Text = "Cadastro de Funcionários";
            // 
            // label6
            // 
            this.label6.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label6.ForeColor = System.Drawing.Color.Red;
            this.label6.Location = new System.Drawing.Point(13, 38);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(392, 24);
            this.label6.TabIndex = 5;
            this.label6.Text = "* Esses campos devem ser preenchidos não importa o tipo de funcionário ";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(36, 65);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 20);
            this.label7.TabIndex = 6;
            this.label7.Text = "- Código";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(339, 65);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 20);
            this.label8.TabIndex = 7;
            this.label8.Text = "- Nome";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(34, 182);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(146, 20);
            this.label9.TabIndex = 8;
            this.label9.Text = "- Hora Extra (R$)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(641, 65);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(76, 20);
            this.label10.TabIndex = 9;
            this.label10.Text = "- Salário";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(38, 88);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(173, 20);
            this.txtCodigo.TabIndex = 10;
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(343, 88);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(173, 20);
            this.txtNome.TabIndex = 11;
            // 
            // txtSalario
            // 
            this.txtSalario.Location = new System.Drawing.Point(645, 88);
            this.txtSalario.Name = "txtSalario";
            this.txtSalario.Size = new System.Drawing.Size(173, 20);
            this.txtSalario.TabIndex = 12;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(316, 296);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(254, 20);
            this.label11.TabIndex = 13;
            this.label11.Text = "- Porcentagem sob vendas (%)";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(316, 239);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(184, 20);
            this.label12.TabIndex = 14;
            this.label12.Text = "- Vendas do Mês (R$)";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(631, 182);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(111, 20);
            this.label13.TabIndex = 15;
            this.label13.Text = "- Bônus (R$)";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(316, 182);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(245, 20);
            this.label14.TabIndex = 16;
            this.label14.Text = "- Meta de Venda do Mês (R$)";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(631, 239);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(58, 20);
            this.label15.TabIndex = 17;
            this.label15.Text = "- Área";
            // 
            // txtHoraExtra
            // 
            this.txtHoraExtra.Location = new System.Drawing.Point(38, 214);
            this.txtHoraExtra.Name = "txtHoraExtra";
            this.txtHoraExtra.Size = new System.Drawing.Size(173, 20);
            this.txtHoraExtra.TabIndex = 18;
            // 
            // txtBonus
            // 
            this.txtBonus.Location = new System.Drawing.Point(635, 214);
            this.txtBonus.Name = "txtBonus";
            this.txtBonus.Size = new System.Drawing.Size(173, 20);
            this.txtBonus.TabIndex = 19;
            // 
            // txtArea
            // 
            this.txtArea.Location = new System.Drawing.Point(635, 262);
            this.txtArea.Name = "txtArea";
            this.txtArea.Size = new System.Drawing.Size(173, 20);
            this.txtArea.TabIndex = 20;
            // 
            // txtMetaVenda
            // 
            this.txtMetaVenda.Location = new System.Drawing.Point(320, 214);
            this.txtMetaVenda.Name = "txtMetaVenda";
            this.txtMetaVenda.Size = new System.Drawing.Size(241, 20);
            this.txtMetaVenda.TabIndex = 21;
            // 
            // txtVenda
            // 
            this.txtVenda.Location = new System.Drawing.Point(320, 262);
            this.txtVenda.Name = "txtVenda";
            this.txtVenda.Size = new System.Drawing.Size(241, 20);
            this.txtVenda.TabIndex = 22;
            // 
            // txtPorcentagem
            // 
            this.txtPorcentagem.Location = new System.Drawing.Point(320, 331);
            this.txtPorcentagem.Name = "txtPorcentagem";
            this.txtPorcentagem.Size = new System.Drawing.Size(241, 20);
            this.txtPorcentagem.TabIndex = 23;
            // 
            // btnFuncFabrica
            // 
            this.btnFuncFabrica.BackColor = System.Drawing.Color.CadetBlue;
            this.btnFuncFabrica.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFuncFabrica.Location = new System.Drawing.Point(65, 247);
            this.btnFuncFabrica.Name = "btnFuncFabrica";
            this.btnFuncFabrica.Size = new System.Drawing.Size(115, 45);
            this.btnFuncFabrica.TabIndex = 24;
            this.btnFuncFabrica.Text = "Cadastrar";
            this.btnFuncFabrica.UseVisualStyleBackColor = false;
            this.btnFuncFabrica.Click += new System.EventHandler(this.btnFuncFabrica_Click);
            // 
            // btnFuncGerente
            // 
            this.btnFuncGerente.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnFuncGerente.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFuncGerente.Location = new System.Drawing.Point(667, 296);
            this.btnFuncGerente.Name = "btnFuncGerente";
            this.btnFuncGerente.Size = new System.Drawing.Size(115, 45);
            this.btnFuncGerente.TabIndex = 25;
            this.btnFuncGerente.Text = "Cadastrar";
            this.btnFuncGerente.UseVisualStyleBackColor = false;
            this.btnFuncGerente.Click += new System.EventHandler(this.btnFuncGerente_Click);
            // 
            // btnFuncVendedor
            // 
            this.btnFuncVendedor.BackColor = System.Drawing.Color.DarkBlue;
            this.btnFuncVendedor.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFuncVendedor.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnFuncVendedor.Location = new System.Drawing.Point(364, 360);
            this.btnFuncVendedor.Name = "btnFuncVendedor";
            this.btnFuncVendedor.Size = new System.Drawing.Size(115, 45);
            this.btnFuncVendedor.TabIndex = 26;
            this.btnFuncVendedor.Text = "Cadastrar";
            this.btnFuncVendedor.UseVisualStyleBackColor = false;
            this.btnFuncVendedor.Click += new System.EventHandler(this.btnFuncVendedor_Click);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(35, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(796, 23);
            this.label3.TabIndex = 27;
            this.label3.Text = resources.GetString("label3.Text");
            // 
            // txtExibir
            // 
            this.txtExibir.Location = new System.Drawing.Point(12, 459);
            this.txtExibir.Multiline = true;
            this.txtExibir.Name = "txtExibir";
            this.txtExibir.ReadOnly = true;
            this.txtExibir.Size = new System.Drawing.Size(865, 276);
            this.txtExibir.TabIndex = 28;
            // 
            // btnListar
            // 
            this.btnListar.Location = new System.Drawing.Point(12, 430);
            this.btnListar.Name = "btnListar";
            this.btnListar.Size = new System.Drawing.Size(145, 23);
            this.btnListar.TabIndex = 29;
            this.btnListar.Text = "Listar Funcionários";
            this.btnListar.UseVisualStyleBackColor = true;
            this.btnListar.Click += new System.EventHandler(this.btnListar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(889, 765);
            this.Controls.Add(this.btnListar);
            this.Controls.Add(this.txtExibir);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnFuncVendedor);
            this.Controls.Add(this.btnFuncGerente);
            this.Controls.Add(this.btnFuncFabrica);
            this.Controls.Add(this.txtPorcentagem);
            this.Controls.Add(this.txtVenda);
            this.Controls.Add(this.txtMetaVenda);
            this.Controls.Add(this.txtArea);
            this.Controls.Add(this.txtBonus);
            this.Controls.Add(this.txtHoraExtra);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtSalario);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtSalario;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtHoraExtra;
        private System.Windows.Forms.TextBox txtBonus;
        private System.Windows.Forms.TextBox txtArea;
        private System.Windows.Forms.TextBox txtMetaVenda;
        private System.Windows.Forms.TextBox txtVenda;
        private System.Windows.Forms.TextBox txtPorcentagem;
        private System.Windows.Forms.Button btnFuncFabrica;
        private System.Windows.Forms.Button btnFuncGerente;
        private System.Windows.Forms.Button btnFuncVendedor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtExibir;
        private System.Windows.Forms.Button btnListar;
    }
}


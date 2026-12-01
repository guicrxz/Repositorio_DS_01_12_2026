namespace SistemaMecanica_MNR
{
    partial class CadCliente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txt_codigo = new TextBox();
            radio_masculino = new RadioButton();
            combo_estado = new ComboBox();
            txt_nome = new TextBox();
            label2 = new Label();
            label3 = new Label();
            dateTimePicker1 = new DateTimePicker();
            txt_telefone = new TextBox();
            label4 = new Label();
            txt_email = new TextBox();
            label5 = new Label();
            label6 = new Label();
            radio_feminino = new RadioButton();
            label7 = new Label();
            txt_cep = new TextBox();
            txt_rua = new TextBox();
            label8 = new Label();
            txt_numero = new TextBox();
            label9 = new Label();
            txt_bairro = new TextBox();
            label10 = new Label();
            txt_cidade = new TextBox();
            label11 = new Label();
            label12 = new Label();
            txt_pais = new TextBox();
            label13 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            radio_outro = new RadioButton();
            label14 = new Label();
            txt_complemento = new TextBox();
            label15 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 86);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 0;
            label1.Text = "Código:";
            // 
            // txt_codigo
            // 
            txt_codigo.Location = new Point(77, 83);
            txt_codigo.Name = "txt_codigo";
            txt_codigo.Size = new Size(100, 23);
            txt_codigo.TabIndex = 1;
            txt_codigo.TextChanged += textBox1_TextChanged;
            // 
            // radio_masculino
            // 
            radio_masculino.AutoSize = true;
            radio_masculino.Location = new Point(74, 230);
            radio_masculino.Name = "radio_masculino";
            radio_masculino.Size = new Size(80, 19);
            radio_masculino.TabIndex = 2;
            radio_masculino.TabStop = true;
            radio_masculino.Text = "Masculino";
            radio_masculino.UseVisualStyleBackColor = true;
            // 
            // combo_estado
            // 
            combo_estado.FormattingEnabled = true;
            combo_estado.Items.AddRange(new object[] { "Acre", "", "Alagoas", "", "Amapá", "", "Amazonas", "", "Bahia", "", "Ceará", "", "Distrito Federal", "", "Espírito Santo", "", "Goiás", "", "Maranhão", "", "Mato Grosso", "", "Mato Grosso do Sul", "", "Minas Gerais", "", "Pará", "", "Paraíba", "", "Paraná", "", "Pernambuco", "", "Piauí", "", "Rio de Janeiro", "", "Rio Grande do Norte", "", "Rio Grande do Sul", "", "Rondônia", "", "Roraima", "", "Santa Catarina", "", "São Paulo", "", "Sergipe", "", "Tocantins" });
            combo_estado.Location = new Point(517, 231);
            combo_estado.Name = "combo_estado";
            combo_estado.Size = new Size(115, 23);
            combo_estado.TabIndex = 3;
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(71, 112);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(371, 23);
            txt_nome.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 115);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 4;
            label2.Text = "Nome:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 147);
            label3.Name = "label3";
            label3.Size = new Size(115, 15);
            label3.TabIndex = 6;
            label3.Text = "Data de nascimento:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(142, 142);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 7;
            // 
            // txt_telefone
            // 
            txt_telefone.Location = new Point(83, 170);
            txt_telefone.Name = "txt_telefone";
            txt_telefone.Size = new Size(100, 23);
            txt_telefone.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 173);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 8;
            label4.Text = "Telefone:";
            // 
            // txt_email
            // 
            txt_email.Location = new Point(72, 197);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(270, 23);
            txt_email.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 202);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 10;
            label5.Text = "E-mail:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 232);
            label6.Name = "label6";
            label6.Size = new Size(48, 15);
            label6.TabIndex = 12;
            label6.Text = "Gênero:";
            // 
            // radio_feminino
            // 
            radio_feminino.AutoSize = true;
            radio_feminino.Location = new Point(74, 259);
            radio_feminino.Name = "radio_feminino";
            radio_feminino.Size = new Size(75, 19);
            radio_feminino.TabIndex = 13;
            radio_feminino.TabStop = true;
            radio_feminino.Text = "Feminino";
            radio_feminino.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(473, 89);
            label7.Name = "label7";
            label7.Size = new Size(31, 15);
            label7.TabIndex = 14;
            label7.Text = "CEP:";
            // 
            // txt_cep
            // 
            txt_cep.Location = new Point(517, 86);
            txt_cep.Name = "txt_cep";
            txt_cep.Size = new Size(100, 23);
            txt_cep.TabIndex = 15;
            // 
            // txt_rua
            // 
            txt_rua.Location = new Point(516, 115);
            txt_rua.Name = "txt_rua";
            txt_rua.Size = new Size(348, 23);
            txt_rua.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(472, 118);
            label8.Name = "label8";
            label8.Size = new Size(30, 15);
            label8.TabIndex = 16;
            label8.Text = "Rua:";
            // 
            // txt_numero
            // 
            txt_numero.Location = new Point(517, 144);
            txt_numero.Name = "txt_numero";
            txt_numero.Size = new Size(44, 23);
            txt_numero.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(473, 147);
            label9.Name = "label9";
            label9.Size = new Size(24, 15);
            label9.TabIndex = 18;
            label9.Text = "Nº:";
            // 
            // txt_bairro
            // 
            txt_bairro.Location = new Point(516, 173);
            txt_bairro.Name = "txt_bairro";
            txt_bairro.Size = new Size(167, 23);
            txt_bairro.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(472, 176);
            label10.Name = "label10";
            label10.Size = new Size(41, 15);
            label10.TabIndex = 20;
            label10.Text = "Bairro:";
            // 
            // txt_cidade
            // 
            txt_cidade.Location = new Point(517, 202);
            txt_cidade.Name = "txt_cidade";
            txt_cidade.Size = new Size(221, 23);
            txt_cidade.TabIndex = 23;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(464, 205);
            label11.Name = "label11";
            label11.Size = new Size(47, 15);
            label11.TabIndex = 22;
            label11.Text = "Cidade:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(466, 234);
            label12.Name = "label12";
            label12.Size = new Size(45, 15);
            label12.TabIndex = 24;
            label12.Text = "Estado:";
            // 
            // txt_pais
            // 
            txt_pais.Location = new Point(517, 260);
            txt_pais.Name = "txt_pais";
            txt_pais.Size = new Size(100, 23);
            txt_pais.TabIndex = 26;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(473, 263);
            label13.Name = "label13";
            label13.Size = new Size(31, 15);
            label13.TabIndex = 25;
            label13.Text = "País:";
            // 
            // button1
            // 
            button1.BackColor = Color.PaleGreen;
            button1.Location = new Point(363, 334);
            button1.Name = "button1";
            button1.Size = new Size(134, 44);
            button1.TabIndex = 27;
            button1.Text = "Cadastrar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightYellow;
            button2.Location = new Point(12, 334);
            button2.Name = "button2";
            button2.Size = new Size(134, 44);
            button2.TabIndex = 28;
            button2.Text = "Limpar";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Salmon;
            button3.Location = new Point(730, 334);
            button3.Name = "button3";
            button3.Size = new Size(134, 44);
            button3.TabIndex = 29;
            button3.Text = "Cancelar";
            button3.UseVisualStyleBackColor = false;
            // 
            // radio_outro
            // 
            radio_outro.AutoSize = true;
            radio_outro.Location = new Point(74, 286);
            radio_outro.Name = "radio_outro";
            radio_outro.Size = new Size(56, 19);
            radio_outro.TabIndex = 30;
            radio_outro.TabStop = true;
            radio_outro.Text = "Outro";
            radio_outro.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(317, 9);
            label14.Name = "label14";
            label14.Size = new Size(244, 32);
            label14.TabIndex = 31;
            label14.Text = "Cadastro de clientes";
            // 
            // txt_complemento
            // 
            txt_complemento.Location = new Point(676, 145);
            txt_complemento.Name = "txt_complemento";
            txt_complemento.Size = new Size(188, 23);
            txt_complemento.TabIndex = 33;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(583, 147);
            label15.Name = "label15";
            label15.Size = new Size(87, 15);
            label15.TabIndex = 32;
            label15.Text = "Complemento:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.artworks_cGZzsSI3LHT0NyfC_CV1j9Q_t500x500_removebg_preview;
            pictureBox1.Location = new Point(764, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 34;
            pictureBox1.TabStop = false;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(876, 386);
            Controls.Add(pictureBox1);
            Controls.Add(txt_complemento);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(radio_outro);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txt_pais);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(txt_cidade);
            Controls.Add(label11);
            Controls.Add(txt_bairro);
            Controls.Add(label10);
            Controls.Add(txt_numero);
            Controls.Add(label9);
            Controls.Add(txt_rua);
            Controls.Add(label8);
            Controls.Add(txt_cep);
            Controls.Add(label7);
            Controls.Add(radio_feminino);
            Controls.Add(label6);
            Controls.Add(txt_email);
            Controls.Add(label5);
            Controls.Add(txt_telefone);
            Controls.Add(label4);
            Controls.Add(dateTimePicker1);
            Controls.Add(label3);
            Controls.Add(txt_nome);
            Controls.Add(label2);
            Controls.Add(combo_estado);
            Controls.Add(radio_masculino);
            Controls.Add(txt_codigo);
            Controls.Add(label1);
            Name = "CadCliente";
            Text = "CadCliente";
            Load += CadCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_codigo;
        private RadioButton radio_masculino;
        private ComboBox combo_estado;
        private TextBox txt_nome;
        private Label label2;
        private Label label3;
        private DateTimePicker dateTimePicker1;
        private TextBox txt_telefone;
        private Label label4;
        private TextBox txt_email;
        private Label label5;
        private Label label6;
        private RadioButton radio_feminino;
        private Label label7;
        private TextBox txt_cep;
        private TextBox txt_rua;
        private Label label8;
        private TextBox txt_numero;
        private Label label9;
        private TextBox txt_bairro;
        private Label label10;
        private TextBox txt_cidade;
        private Label label11;
        private Label label12;
        private TextBox txt_pais;
        private Label label13;
        private Button button1;
        private Button button2;
        private Button button3;
        private RadioButton radio_outro;
        private Label label14;
        private TextBox txt_complemento;
        private Label label15;
        private PictureBox pictureBox1;
    }
}
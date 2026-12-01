namespace ProjetinhoCabalistico
{
    partial class FormPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.lbl_fraseefeito = new System.Windows.Forms.Label();
            this.timerDataHora = new System.Windows.Forms.Timer(this.components);
            this.lbl_nome2 = new System.Windows.Forms.Label();
            this.lbl_data = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_fraseefeito
            // 
            this.lbl_fraseefeito.AutoSize = true;
            this.lbl_fraseefeito.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fraseefeito.Location = new System.Drawing.Point(75, 18);
            this.lbl_fraseefeito.MaximumSize = new System.Drawing.Size(600, 0);
            this.lbl_fraseefeito.Name = "lbl_fraseefeito";
            this.lbl_fraseefeito.Size = new System.Drawing.Size(598, 62);
            this.lbl_fraseefeito.TabIndex = 1;
            this.lbl_fraseefeito.Text = "sla mano mó preguiçinha, passei o dia todo aqui e agr mais 2 horas de reposição é" +
    " bad :/";
            this.lbl_fraseefeito.Click += new System.EventHandler(this.lbl_fraseefeito_Click);
            // 
            // timerDataHora
            // 
            this.timerDataHora.Enabled = true;
            this.timerDataHora.Interval = 1000;
            // 
            // lbl_nome2
            // 
            this.lbl_nome2.AutoSize = true;
            this.lbl_nome2.Location = new System.Drawing.Point(150, 143);
            this.lbl_nome2.Name = "lbl_nome2";
            this.lbl_nome2.Size = new System.Drawing.Size(35, 13);
            this.lbl_nome2.TabIndex = 2;
            this.lbl_nome2.Text = "Nome";
            this.lbl_nome2.Click += new System.EventHandler(this.lbl_nome2_Click);
            // 
            // lbl_data
            // 
            this.lbl_data.AutoSize = true;
            this.lbl_data.Location = new System.Drawing.Point(150, 216);
            this.lbl_data.Name = "lbl_data";
            this.lbl_data.Size = new System.Drawing.Size(30, 13);
            this.lbl_data.TabIndex = 3;
            this.lbl_data.Text = "Data";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(545, 359);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "num deu certo :(";
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_data);
            this.Controls.Add(this.lbl_nome2);
            this.Controls.Add(this.lbl_fraseefeito);
            this.Name = "FormPrincipal";
            this.Text = "FormPrincipal";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_fraseefeito;
        private System.Windows.Forms.Timer timerDataHora;
        private System.Windows.Forms.Label lbl_nome2;
        private System.Windows.Forms.Label lbl_data;
        private System.Windows.Forms.Label label1;
    }
}
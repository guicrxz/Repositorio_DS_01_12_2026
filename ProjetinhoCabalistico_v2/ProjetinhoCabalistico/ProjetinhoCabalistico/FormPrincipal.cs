using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetinhoCabalistico
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void lbl_fraseefeito_Click(object sender, EventArgs e)
        { }
        public FormPrincipal(string lbl_nome2)
        {
            InitializeComponent();
            lbl_nome2.Text = "Bem Vindo, " + lbl_nome2
        }
private void lbl_nome2_Click(object sender, EventArgs e)
        {

        }
    }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Elena_López_Raymundo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ingresar_Click(object sender, EventArgs e)
        {
            if (textusuario.Text == "López" && texcontra.Text == "24")
            {
                this.Hide();
              Form2 app = new Form2();
        app.Show();
    }
    else
            {
                MessageBox.Show("Datos Incorectos");

            }
        }
    }
}





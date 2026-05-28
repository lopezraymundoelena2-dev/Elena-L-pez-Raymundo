using System;
using System.Windows.Forms;

namespace Elena_López_Raymundo
{
    public partial class Form2 : Form
    {
        private readonly object Textnota3;
        private object Textnota2;
        private object Textnota4;
        private string Promedio;

        public Form2()
        {
            InitializeComponent();
        }

        public object Textnota1 { get; private set; }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nota1 = byte.Parse(nt1.Text);
            byte nota2 = byte.Parse(nt2.Text);
            byte nota3 = byte.Parse(nt3.Text);
            byte nota4 = byte.Parse(nt4.Text);
            float promedio = ((nota1 + nota2 + nota3 + nota4) / 4);
            MessageBox.Show("El resultado es" + promedio);
        }
    }
}

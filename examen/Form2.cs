using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void calcular_Click(object sender, EventArgs e)
        {
            int Nota1 = int.Parse(textNota1.Text);
            int Nota2 = int.Parse(textNota2.Text);
            int Nota3 = int.Parse(textNota3.Text);
            int Nota4 = int.Parse(textNota4.Text);
            int promedio = ((Nota1 + Nota2 + Nota3 + Nota4) / 4);
            MessageBox.Show("el R// es"+promedio);
        }
    }
}

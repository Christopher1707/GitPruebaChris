using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinPrueba
{
    public partial class Form1: Form
    {
        //instanciar la clase
        Operaciones op = new Operaciones();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            try
            {
                decimal num1 = decimal.Parse(tnum1.Text);
                decimal num2 = decimal.Parse(tnum2.Text);
                if (cbooperacion.SelectedItem.ToString() == "Suma")
                {
                    trespuesta.Text = op.Sumar(num1, num2).ToString();
                }
                if (cbooperacion.SelectedItem.ToString() == "Resta")
                {
                    trespuesta.Text = op.Restar(num1, num2).ToString();
                }   

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            float x, y, res;
            bool b = float.TryParse(textBox1.Text, out x);
            if (b == false)
            {
                MessageBox.Show("ошибка" + textBox1.Text);
                return;
            }

            bool b1 = float.TryParse(textBox2.Text, out y);
            if (b1 == false)
            {
                MessageBox.Show("ошибка" + textBox2.Text);
                return;
            }

            string operation = listBox1.SelectedItem.ToString();

            switch (operation)
            {
                case "+":
                    res = x + y;
                    textBox3.Text = res.ToString();
                    break;
                case "-": 
                    res = x - y;
                    textBox3.Text = res.ToString();
                    break;
                case "*": 
                    res = x * y;
                    textBox3.Text = res.ToString();
                    break;
                case "/": 
                    if (y == 0)
                    {
                        MessageBox.Show("деление на ноль!");
                        break;                        
                    }
                    else
                    {
                        res = x / y;
                        textBox3.Text = res.ToString();
                    }
                    break;
            }           
          
        }
    }
}

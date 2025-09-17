using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2023ECommerceProgram
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double balance = 0.00;

        private void buttonLogin(object sender, EventArgs e)
        {

            bool checkAccNum = int.TryParse(tbxNum.Text, out int accNum);

            if (tbxNum.Text.Length != 0 && !checkAccNum)
            {
                MessageBox.Show("Your account number is invalid. Please enter an entry with digits only!");
                return;

            }

            tabControl1.SelectedIndex = 1;



        }

        private void btnNumsClick(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn != null)
            {
                textBox1.Text += btn.Text;
            }
        }

        private void btnDepoClick(object sender, EventArgs e)
        {
            balance = balance + double.Parse(textBox1.Text);
        }

        private void btnWithDrawClick(object sender, EventArgs e)
        {
            if (double.Parse(textBox1.Text) > balance)
            {
                MessageBox.Show("You have insufficient funds. Sorry");
                return;

            }

            balance = balance - double.Parse(textBox1.Text);
        }

        private void btnViewClick(object sender, EventArgs e)
        {
            MessageBox.Show($"Your current balance is: R{balance}");
        }

        private void btnClearClick(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }
    }





}

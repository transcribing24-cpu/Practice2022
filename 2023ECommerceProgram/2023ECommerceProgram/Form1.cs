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

        

        private void buttonLogin(object sender, EventArgs e)
        {

            bool checkAccNum = int.TryParse(tbxNum.Text, out int accNum);

            if(tbxNum.Text.Length != 0 && !checkAccNum)
            {
                    MessageBox.Show("Your account number is invalid. Please enter an entry with digits only!");
                return;

            }

            tabControl1.SelectedIndex = 1;


            
        }
    }


    public class Customer
    {

    }
}

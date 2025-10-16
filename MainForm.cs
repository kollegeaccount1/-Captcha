using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _354734.Models;

namespace _354734
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(new Model1().Users.Any(x=>x.Login==textBox1.Text &&
            x.Password==textBox2.Text))
            {
                MessageBox.Show("Пользователь найден");
                return;
            }
            MessageBox.Show("Пользователь не найден. пройдите проверку Captcha! ");
            new CaptchForm().ShowDialog();
        }
    }
}

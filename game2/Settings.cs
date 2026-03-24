using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game2
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
            imageList1.ImageSize = new Size(32, 32);
        }

        private void Settings_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void startGame_Click(object sender, EventArgs e)
        {
            Form1 game = new Form1(comboBox1);
          
            game.ShowDialog();   this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _15DataForm
{
    public partial class Form1 : Form
    {
        string[] data = new string[15];
        int index = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            string input = textBoxInput.Text.Trim();

            if (input == "")
            {
                MessageBox.Show("Data tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (index < 15)
            {
                data[index] = input;
                listBoxData.Items.Add($"Data ke-{index + 1}: {input}");
                index++;
                textBoxInput.Clear();
                textBoxInput.Focus();
            }
            else
            {
                MessageBox.Show("Sudah mencapai 15 data!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

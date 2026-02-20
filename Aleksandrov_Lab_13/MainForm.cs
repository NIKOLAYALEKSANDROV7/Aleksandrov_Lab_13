using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aleksandrov_Lab_13.DBContext;

namespace Aleksandrov_Lab_13
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        Model1 model1 = new Model1();
        private void MainForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = model1.Users.ToList();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddUsers form = new FormAddUsers();
            form.ShowDialog();
            dataGridView1.DataSource = model1.Users.ToList();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Management
{
    public partial class Top : Form
    {
        public Top()
        {
            InitializeComponent();
            var db = new DBUtil();
            this.Text += $" - 店舗コード：{db.StoreCode}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var salesDataForm = new SalesData();
            salesDataForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var transMissionFrom = new Transmission();
            transMissionFrom.Show();
        }
    }
}

using quan_ly_hieu_thuoc.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quan_ly_hieu_thuoc.Views
{
    public partial class FormKhoHang : Form
    {
        public FormKhoHang()
        {
            InitializeComponent();
        }

        private void dataGridViewKhoHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //DataGridView dataGridView = (DataGridView)sender;
            //var currentRow = dataGridView.CurrentRow.Index;

            //var maThuoc = int.Parse(dataGridView.Rows[currentRow].Cells[0].Value.ToString());
            //textMaThuoc.Text = maThuoc.ToString();
            //Thuoc thuoc = ThuocDAO.Find(maThuoc);
            //var congTyThuoc = CongTyThuocDAO.Find(thuoc.maCongTy);
            //comboBoxCongTy.SelectedValue = congTyThuoc.maCongTy;


            //textMaThuoc.Text = dataGridView.Rows[currentRow].Cells["maThuoc"].Value.ToString();
            //textTenThuoc.Text = dataGridView.Rows[currentRow].Cells["tenThuoc"].Value.ToString();

            //textGia.Text = dataGridView.Rows[currentRow].Cells["gia"].Value.ToString();



        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridViewKhoHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

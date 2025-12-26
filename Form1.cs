using LAB4.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
            txtMSSV.Text = row.Cells[0].Value.ToString();
            txtHoTen.Text = row.Cells[1].Value.ToString();
            if (row.Cells[2].Value != null)
            {
                cmbKhoa.Text = row.Cells[2].Value.ToString();
            }
            if (row.Cells[3].Value != null)
            {
                txtDTB.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                StudentContextDB context = new StudentContextDB();
                Student s = new Student();
                s.StudentID = txtMSSV.Text;
                s.FullName = txtHoTen.Text;
                s.AverageScore = float.Parse(txtDTB.Text);
                s.FacultyID = int.Parse(cmbKhoa.SelectedValue.ToString());
                context.Students.Add(s);
                context.SaveChanges();
                LayDanhSachSinhVien();
                MessageBox.Show("Thêm mới thành công", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            StudentContextDB db = new StudentContextDB();
            Student dbUpdate = db.Students.FirstOrDefault(p => p.StudentID == txtMSSV.Text);

            if (dbUpdate != null)
            {
                dbUpdate.FullName = txtHoTen.Text;
                dbUpdate.AverageScore = float.Parse(txtDTB.Text);
                dbUpdate.FacultyID = int.Parse(cmbKhoa.SelectedValue.ToString());
                db.SaveChanges();
                MessageBox.Show("Cập nhật thông tin thành công", "Thông báo");
            }
            else
            {
                MessageBox.Show("Không tìm thấy MSSV " + txtMSSV.Text, "Thông báo");
            }
            LayDanhSachSinhVien();
         }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            StudentContextDB db = new StudentContextDB();
            Student dbDelete = db.Students.FirstOrDefault(p => p.StudentID == txtMSSV.Text);

            if (dbDelete != null)
            {
                db.Students.Remove(dbDelete);
                db.SaveChanges();
            }
            else
            {
                MessageBox.Show("Không tìm thấy MSSV " + txtMSSV.Text, "Thông báo");
            }
            LayDanhSachSinhVien();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StudentContextDB db = new StudentContextDB();
            List<Faculty> listFalcultys = db.Faculties.ToList();
            cmbKhoa.DataSource = listFalcultys;
            cmbKhoa.DisplayMember = "FacultyName";
            cmbKhoa.ValueMember = "FacultyID";
            LayDanhSachSinhVien();
        }
        private void LayDanhSachSinhVien()
        {
            StudentContextDB db = new StudentContextDB();
            List<Student> listStudent = db.Students.Include("Faculty").ToList();
            dgvSinhVien.Rows.Clear();
            foreach (var item in listStudent)
            {
                int index = dgvSinhVien.Rows.Add();
                dgvSinhVien.Rows[index].Cells[0].Value = item.StudentID;
                dgvSinhVien.Rows[index].Cells[1].Value = item.FullName;
                dgvSinhVien.Rows[index].Cells[2].Value = item.Faculty.FacultyName;
                dgvSinhVien.Rows[index].Cells[3].Value = item.AverageScore;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}

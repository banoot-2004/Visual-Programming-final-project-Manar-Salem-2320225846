using System;
using System.Windows.Forms;

namespace Gym
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cbSearch.SelectedIndex = 1;
            txtSearch.Focus();
        }

        void ShowMembers()
        {
            string query = "select [الرقم],[الاسم],[الجوال],[الاشتراك],[البداية],[النهاية],[الرسوم],[الحالة] from Members";
            if (txtSearch.Text != "")
                query += " where [" + cbSearch.Text + "] like ?";

            DatabaseHelper.fill_DGV(dgvMembers, query, txtSearch.Text);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ShowMembers();
        }

        private void cbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowMembers();
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
        }

        private void btnActive_Click(object sender, EventArgs e)
        {
            cbSearch.SelectedIndex = 4;
            txtSearch.Text = "فعال";
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            MessageBox.Show("عدد المشتركين في الجدول: " + dgvMembers.Rows.Count);
        }

        void NewMember()
        {
            AddMemberForm frm = new AddMemberForm();
            frm.ShowDialog();
            txtSearch.Clear();
            ShowMembers();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewMember();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
                NewMember();
        }

        private void dgvMembers_DoubleClick(object sender, EventArgs e)
        {
            if (dgvMembers.CurrentRow == null) return;

            EditMemberForm frm = new EditMemberForm();
            frm.row = dgvMembers.CurrentRow;
            frm.ShowDialog();
            ShowMembers();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

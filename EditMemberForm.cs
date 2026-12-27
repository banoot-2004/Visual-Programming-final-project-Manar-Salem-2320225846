using System;
using System.Globalization;
using System.Windows.Forms;

namespace Gym
{
    public partial class EditMemberForm : Form
    {
        public EditMemberForm()
        {
            InitializeComponent();
        }

        public DataGridViewRow row;

        private void EditMemberForm_Load(object sender, EventArgs e)
        {
            txtMemberNum.Text = row.Cells["الرقم"].Value.ToString();
            txtName.Text = row.Cells["الاسم"].Value.ToString();
            txtPhone.Text = row.Cells["الجوال"].Value.ToString();
            cbType.Text = row.Cells["الاشتراك"].Value.ToString();
            txtStart.Text = row.Cells["البداية"].Value.ToString();
            txtEnd.Text = row.Cells["النهاية"].Value.ToString();
            nudFee.Value = decimal.Parse(row.Cells["الرسوم"].Value.ToString());
            cbStatus.Text = row.Cells["الحالة"].Value.ToString();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            cbStatus.SelectedIndex = 0;
            txtStart.Clear();
            txtEnd.Clear();
            txtStart.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("هل تريد حذف العضوية نهائياً؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                string query = "delete from Members where [الرقم]='{0}'";
                DatabaseHelper.Execute_command(string.Format(query, txtMemberNum.Text));
                Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (!txtName.MaskCompleted)
            {
                MessageBox.Show("أدخل اسم المشترك");
                txtName.Focus();
                return;
            }
            if (!txtPhone.MaskCompleted)
            {
                MessageBox.Show("أدخل رقم الجوال من عشرة أرقام");
                txtPhone.Focus();
                return;
            }
            if (cbType.SelectedIndex == -1)
            {
                MessageBox.Show("اختر نوع الاشتراك");
                cbType.Focus();
                return;
            }

            DateTime startDate, endDate;
            if (!DateTime.TryParseExact(txtStart.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out startDate))
            {
                MessageBox.Show("أدخل تاريخ بداية صحيحاً");
                txtStart.Focus();
                return;
            }
            if (!DateTime.TryParseExact(txtEnd.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out endDate) || endDate <= startDate)
            {
                MessageBox.Show("أدخل تاريخ نهاية صحيحاً بعد تاريخ البداية");
                txtEnd.Focus();
                return;
            }
            if (nudFee.Value == 0)
            {
                MessageBox.Show("أدخل رسوم الاشتراك");
                nudFee.Focus();
                return;
            }
            if (cbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("اختر حالة العضوية");
                cbStatus.Focus();
                return;
            }

            string query = "update Members set [الاسم]='{1}',[الجوال]='{2}',[الاشتراك]='{3}'," +
                "[البداية]='{4}',[النهاية]='{5}',[الرسوم]={6},[الحالة]='{7}' where [الرقم]='{0}'";

            query = string.Format(query, txtMemberNum.Text, txtName.Text, txtPhone.Text,
                cbType.Text, txtStart.Text, txtEnd.Text, nudFee.Value, cbStatus.Text);
            DatabaseHelper.Execute_command(query);
            Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

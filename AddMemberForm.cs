using System;
using System.Globalization;
using System.Windows.Forms;

namespace Gym
{
    public partial class AddMemberForm : Form
    {
        public AddMemberForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (!txtMemberNum.MaskCompleted)
            {
                MessageBox.Show("رقم العضوية أربعة أرقام");
                txtMemberNum.Focus();
                return;
            }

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

            if (DatabaseHelper.MemberExists(txtMemberNum.Text))
            {
                MessageBox.Show("رقم العضوية مستخدم");
                txtMemberNum.Focus();
                return;
            }

            string query = "insert into Members ([الرقم],[الاسم],[الجوال],[الاشتراك],[البداية],[النهاية],[الرسوم],[الحالة]) " +
                "values ('{0}','{1}','{2}','{3}','{4}','{5}',{6},'{7}')";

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

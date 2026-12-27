using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Gym
{
    class DatabaseHelper
    {
        private static OleDbConnection connection = new OleDbConnection();

        public static void open_DB()
        {
            connection.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Application.StartupPath + @"\Gym.accdb";
            connection.Open();
        }

        public static void fill_DGV(DataGridView dataGridView, string query, string search)
        {
            OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
            DataTable table = new DataTable();
            if (search != "")
                adapter.SelectCommand.Parameters.AddWithValue("?", "%" + search + "%");
            adapter.Fill(table);
            dataGridView.DataSource = table;
        }

        public static void Execute_command(string query)
        {
            OleDbCommand command = new OleDbCommand(query, connection);
            command.ExecuteNonQuery();
        }

        public static bool MemberExists(string num)
        {
            string query = string.Format("select * from Members where [الرقم]='{0}'", num);
            OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table.Rows.Count > 0;
        }

        public static void Close_DB()
        {
            connection.Close();
        }
    }
}


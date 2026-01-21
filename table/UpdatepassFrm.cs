using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace table
{
    public partial class UpdatepassFrm : Form
    {
        DataTable _dt = new DataTable();
        System.Data.SqlClient.SqlCommandBuilder _cmdBuilder;
        SqlDataAdapter _da;
        public UpdatepassFrm()
        {
            InitializeComponent();
        }
        void GenerateCommands(string SqlSelectCommand)
        {
            _da = new SqlDataAdapter(SqlSelectCommand, ("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Library;Data Source=(local)\r\n"));
            _cmdBuilder = new System.Data.SqlClient.SqlCommandBuilder(_da);
            _da.DeleteCommand = _cmdBuilder.GetDeleteCommand();
            _da.UpdateCommand = _cmdBuilder.GetUpdateCommand();
            _da.InsertCommand = _cmdBuilder.GetInsertCommand();
        }
        private void updpassbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Library;Data Source=(local)\r\n"))
            {
                string query = "INSERT INTO Users(Password)" +
                    "VALUES(@Password)";
                using (SqlCommand command = new SqlCommand(query, con))
                {
                    con.Open();


                }
            }

            MessageBox.Show("Password update");
            Loginfrm _loginfrm = new Loginfrm();
            _loginfrm.ShowDialog();
        }
    }
}

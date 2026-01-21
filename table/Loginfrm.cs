using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace table
{
    public partial class Loginfrm : Form
    {

        public Loginfrm()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Library;Data Source=(local)\r\n"))
            {

                string login = logintxt.Text;
                string password = passtxt.Text;
                string username = LoginUser(login, password);
                if (username != null)
                {
                    MessageBox.Show($"Авторизация успешна {username}");
                    return;
                }
                if (login.Trim() == "" || password.Trim() == "")
                {
                    MessageBox.Show("Введите логин и пароль");
                    return;
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                    return;
                }
            }
        }   

        private string LoginUser(string login, string password)
        {
            using (SqlConnection con = new SqlConnection("Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=Library;Data Source=(local)\r\n"))
            { 
                con.Open();
                string query = "SELECT Username FROM Users WHERE Login = @Login AND Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Login", login);
                    cmd.Parameters.AddWithValue("@Password", password);
                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        return result.ToString();
                    }
                    else
                    {
                        return null;
                    }
                }

            }
        }

        private void regbtn_Click(object sender, EventArgs e)
        {
            Frmreg _frmreg = new Frmreg();
            _frmreg.ShowDialog();
        }

        private void forgetbtn_Click(object sender, EventArgs e)
        {
            Frmcode _frmcode = new Frmcode();
            _frmcode.ShowDialog();
        }
    }
}

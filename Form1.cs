using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;

namespace Демовремя
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static String connectionString = @"Data Source=LAB-405-ST-3\MSLR1REG;Initial Catalog=ДЕМО2605;User ID=sa;Password=***********";
        SqlConnection sqlConnection = new SqlConnection(connectionString);
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string sql = @"select top 1 [Роль сотрудника] as RoleName, ltrim(rtrim(isnull([Фамилия], '')))+ ' ' + 
                    ltrim(rtrim(isnull([Имя], '')))+ ' ' ltrim(rtrim(isnull([Отчество], ''))) 
                    as FIO from [Пользователи] where [Логин] =@login and [Пароль] = @password";
                    using (SqlCommand cmd = new SqlCommand(sql, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);
                        using(var r = cmd.ExecuteReader())
                        {
                            if(r.Read())
                            {
                                string rolename = Convert.ToString(r["Rolename"]);
                                string fio = Convert.ToString(r["FIO"]);
                                MessageBox.Show("Успех");
                                var tovar = new Tovar();
                                tovar.Show();
                            }
                        }
                        else {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
    }
}

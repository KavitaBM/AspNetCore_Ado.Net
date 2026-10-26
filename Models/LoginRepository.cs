using Microsoft.Data.SqlClient;
using System.Data;


namespace AspNetCore_Ado.Net.Models
{
    public class LoginRepository
    {
        public bool CheckUser(string tusername, string tpassword)
        {
            var dbconfig=new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string s = dbconfig["con1:dc"];
            bool flag= false;
            SqlConnection conn=new SqlConnection(s);
            SqlCommand cmd =new  SqlCommand("pr_users", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@v_uname", tusername);
            cmd.Parameters.AddWithValue("@v_upwd", tpassword);
            conn.Open();
            flag=Convert.ToBoolean(cmd.ExecuteScalar());  
            conn.Close();
            return flag;

        }
    }
}

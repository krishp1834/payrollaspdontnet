using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Web.UI;

namespace payrollweb
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please enter username and password!');", true);
                return;
            }

            // convert entered password to SHA256
            string hashedPassword = GetSha256Hash(password);

            string conStr = ConfigurationManager.ConnectionStrings["PayrollSystemDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string qry = "SELECT Role FROM Users WHERE Username = @Username AND PasswordHash = @Password";
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", hashedPassword);

                con.Open();
                object roleObj = cmd.ExecuteScalar();

                if (roleObj == null)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invalid Username or Password');", true);
                }
                else
                {
                    string role = roleObj.ToString();
                    Session["UserName"] = username;
                    Session["UserRole"] = role;

                    // redirect based on role
                    if (role == "Administrator")
                    {
                        Response.Redirect("~/Admin/adminhome.aspx");
                    }
                    else if (role == "Employee")
                    {
                        Response.Redirect("EmployeeDashboard.aspx");
                    }
                    else
                    {
                        Response.Redirect("DefaultDashboard.aspx");
                    }
                }
            }
        }

        // function to hash password with SHA-256
        private static string GetSha256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}

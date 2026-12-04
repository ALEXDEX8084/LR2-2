using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace LR2_2.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string hash = FormsAuthentication.HashPasswordForStoringInConfigFile(
                txtPass.Text.Trim(), "SHA1");

            string cs = ConfigurationManager.ConnectionStrings["DocsConnection"].ConnectionString;
            int userId = 0;
            using (var con = new SqlConnection(cs))
            using (var cmd = new SqlCommand(
                "SELECT Id FROM AppUsers WHERE Login=@l AND PasswordHash=@h", con))
            {
                cmd.Parameters.AddWithValue("@l", txtLogin.Text.Trim());
                cmd.Parameters.AddWithValue("@h", hash);
                con.Open();
                var obj = cmd.ExecuteScalar();
                if (obj == null)
                {
                    lblMsg.Text = "Неверный логин или пароль";
                    return;
                }
                userId = (int)obj;
            }

            // зашифрованный cookie-набор (Encr из System.Web.Security.FormAuthentication)
            FormsAuthentication.SetAuthCookie(userId.ToString(), false);
            Response.Redirect("~/LR2-2Form.aspx");
        }
    }
}
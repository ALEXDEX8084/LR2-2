using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Principal;
using System.Web;
using System.Web.Security;

public class Global : System.Web.HttpApplication
{
    protected void Application_AuthenticateRequest(object sender, EventArgs e)
    {
        if (Request.IsAuthenticated)
        {
            string roles = "";
            using (var con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["DocsDb"].ConnectionString))
            using (var cmd = new SqlCommand(
                "SELECT RoleName FROM AppUserRoles WHERE UserId=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", User.Identity.Name);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) roles += r.GetString(0) + ",";
            }
            roles = roles.TrimEnd(',');
            Context.User = new GenericPrincipal(
                new GenericIdentity(User.Identity.Name), roles.Split(','));
        }
    }
}
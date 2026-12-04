using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LR2_2.Pages
{
    public partial class Details : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(Request.QueryString["id"], out id))
                Response.Redirect("LR2-2Form.aspx");

            try
            {
                var svc = new localhost.Documents();
                localhost.DocumentItem doc = svc.GetDocument(id);
                if (doc == null)
                {
                    Response.Redirect("LR2-2Form.aspx");
                    return;
                }
                lblTitle.Text = doc.Title;
                lblAuthor.Text = doc.Author;
                lblDocType.Text = doc.DocType;
                lblDays.Text = doc.DaysToComplete.ToString();
                lblEmail.Text = doc.Email;
            }
            catch (Exception ex)
            {
                lblTitle.Text = "Ошибка сервиса: " + ex.Message;
            }
        }
    }
}
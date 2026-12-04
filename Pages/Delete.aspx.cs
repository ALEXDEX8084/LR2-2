using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LR2_2.Pages
{
    public partial class Delete : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id;
                if (!int.TryParse(Request.QueryString["id"], out id))
                    Response.Redirect("LR2-2Form.aspx");

                var svc = new localhost.Documents();
                localhost.DocumentItem doc = svc.GetDocument(id);
                if (doc == null)
                {
                    Response.Redirect("LR2-2Form.aspx");
                    return;
                }
                hfId.Value = doc.ID.ToString();   // HiddenField добавьте в разметку
                lblTitle.Text = doc.Title;
                lblAuthor.Text = doc.Author;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                var svc = new localhost.Documents();
                svc.DeleteDocument(int.Parse(hfId.Value));
                Response.Redirect("LR2-2Form.aspx");
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Ошибка сервиса: " + ex.Message;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("LR2-2Form.aspx");
        }
    }
}
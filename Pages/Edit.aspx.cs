using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LR2_2.Pages
{
    public partial class Edit : System.Web.UI.Page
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
                hfId.Value = doc.ID.ToString();
                txtTitle.Text = doc.Title;
                txtAuthor.Text = doc.Author;
                txtDays.Text = doc.DaysToComplete.ToString();
                txtEmail.Text = doc.Email;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfId.Value);
            int days;
            if (!int.TryParse(txtDays.Text.Trim(), out days))
            {
                lblMsg.Text = "Срок исполнения должен быть целым числом!";
                return;
            }

            try
            {
                var svc = new localhost.Documents();
                if (svc.UpdateDocument(id, txtTitle.Text.Trim(), txtAuthor.Text.Trim(),
                                       "Документ", days, txtEmail.Text.Trim()))
                    Response.Redirect("LR2-2Form.aspx");
                else
                    lblMsg.Text = "Не удалось сохранить запись.";
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Ошибка сервиса: " + ex.Message;
            }
        }
    }
}
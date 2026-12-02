using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace LR2_2
{
    public partial class LR2_2Form : System.Web.UI.Page
    {
        public class DocumentItem
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string DocType { get; set; }
            public int DaysToComplete { get; set; }
            public string Email { get; set; }

            public DocumentItem(string title, string author, string docType,
                                int days, string email)
            {
                Title = title; Author = author; DocType = docType;
                DaysToComplete = days; Email = email;
            }
        }   

        protected List<DocumentItem> docsList;

        protected void Page_Load(object sender, EventArgs e)
        {

            ScriptManager.ScriptResourceMapping.AddDefinition("jquery",
                new ScriptResourceDefinition { Path = "~/scripts/jquery-3.7.1.min.js" });
            docsList = new List<DocumentItem>();

            if (!IsPostBack)
            {
                docsList.Add(new DocumentItem("Приказ №1", "Иванов И.И.", "Приказ", 5, "ivanov@firm.ru"));
                docsList.Add(new DocumentItem("Счёт на оплату", "Петрова А.С.", "Счёт", 3, "petrova@firm.ru"));
                docsList.Add(new DocumentItem("Договор поставки", "Сидоров К.П.", "Договор", 30, "sidorov@firm.ru"));
            }

            grvDocs.DataSource = docsList;
            grvDocs.DataBind();
        }
        private void ShowError(string message)
        {
            lblMsg.ForeColor = System.Drawing.Color.Red;
            lblMsg.Text = message;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int days;

            if (!int.TryParse(txtDays.Text.Trim(), out days))
            {
                ShowError("Ошибка: срок исполнения должен быть целым числом.");
                return;
            }

            docsList.Add(new DocumentItem(
                txtTitle.Text.Trim(), txtAuthor.Text.Trim(),
                "Документ", days, txtEmail.Text.Trim()));
            lblMsg.Text = string.Empty;
            grvDocs.DataSource = docsList;
            grvDocs.DataBind();
        }
    }   
}   
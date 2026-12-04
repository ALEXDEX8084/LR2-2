using LR2_2.localhost;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LR2_2
{
    public partial class LR2_2Form : System.Web.UI.Page
    {
        private string connectionString =
    ConfigurationManager.ConnectionStrings["DocsConnection"].ConnectionString;
        //Удалить если не пригодиться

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
                var svc = new localhost.Documents();
                grvDocs.DataSource = svc.GetDocuments();
                grvDocs.DataBind();
            }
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


            try
            {
                var svc = new localhost.Documents();
                svc.AddDocument(txtTitle.Text.Trim(), txtAuthor.Text.Trim(), "Документ",
                                days, txtEmail.Text.Trim());

                
                grvDocs.DataSource = svc.GetDocuments();
                grvDocs.DataBind();

                lblMsg.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ShowError("Ошибка сервиса: " + ex.Message);
            }

        }
        protected void But_Click(object sender, EventArgs e)
        {
            try
            {
                System.Net.ServicePointManager.SecurityProtocol |=
                    System.Net.SecurityProtocolType.Tls12;

                string url = "https://www.cbr.ru/scripts/XML_daily.asp";

                using (var wc = new System.Net.WebClient())
                {
                    wc.Encoding = System.Text.Encoding.UTF8;
                    string xml = wc.DownloadString(url);

                    var doc = new System.Xml.XmlDocument();
                    doc.LoadXml(xml);

                    string date = doc.SelectSingleNode("//ValCurs/@Date").Value;
                    string usd = GetRate(doc, "USD");
                    string eur = GetRate(doc, "EUR");

                    lblMsg.Text = string.Format(
                        "Курсы ЦБ РФ на {0}: доллар США — {1} руб., евро — {2} руб.",
                        date, usd, eur);
                }
            }
            catch (Exception ex)
            {
                ShowError("Не удалось получить курс ЦБ: " + ex.Message);
            }
        }

        private string GetRate(System.Xml.XmlDocument doc, string charCode)
        {
            foreach (System.Xml.XmlNode valute in doc.SelectNodes("//Valute"))
            {
                if (valute["CharCode"].InnerText == charCode)
                    return valute["Value"].InnerText;
            }
            return "нет данных";
        }
        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("~/Login.aspx");
        }

    }
}


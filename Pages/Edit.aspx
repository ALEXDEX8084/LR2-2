<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Edit.aspx.cs" Inherits="LR2_2.Pages.Edit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Редактирование документа</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
<h2>Редактирование документа</h2>
<asp:HiddenField ID="hfId" runat="server" />
<p>Заголовок: <asp:TextBox ID="txtTitle" runat="server" /></p>
<p>Исполнитель (ФИО): <asp:TextBox ID="txtAuthor" runat="server" /></p>
<p>Срок исполнения (дней): <asp:TextBox ID="txtDays" runat="server" /></p>
<p>E-mail исполнителя: <asp:TextBox ID="txtEmail" runat="server" /></p>
<asp:Button ID="btnSave" runat="server" Text="Сохранить" OnClick="btnSave_Click" />
<asp:Label ID="lblMsg" runat="server" ForeColor="Red" />
<br /><asp:HyperLink runat="server" NavigateUrl="~/LR2-2Form.aspx">Назад к списку</asp:HyperLink>
        </div>
    </form>
</body>
</html>

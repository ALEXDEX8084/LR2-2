<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Details.aspx.cs" Inherits="LR2_2.Pages.Details" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Просмотр документа</title>
</head>
<body>
<h2>Просмотр документа</h2>
<p>Заголовок: <asp:Label ID="lblTitle" runat="server" /></p>
<p>Исполнитель: <asp:Label ID="lblAuthor" runat="server" /></p>
<p>Тип: <asp:Label ID="lblDocType" runat="server" /></p>
<p>Срок (дней): <asp:Label ID="lblDays" runat="server" /></p>
<p>E-mail: <asp:Label ID="lblEmail" runat="server" /></p>
<asp:HyperLink ID="lnkBack" runat="server" NavigateUrl="~/LR2-2Form.aspx">Назад к списку</asp:HyperLink>
</body>
</html>

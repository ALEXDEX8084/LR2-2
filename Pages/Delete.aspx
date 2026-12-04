<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Delete.aspx.cs" Inherits="LR2_2.Pages.Delete" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Удаление документа</title>
</head>
<body>
        <form id="form1" runat="server">
        <div>
<h2>Удаление документа</h2>
<h3>Вы уверены, что хотите удалить эту запись?</h3>
<asp:HiddenField ID="hfId" runat="server" />
<p>Заголовок: <asp:Label ID="lblTitle" runat="server" /></p>
<p>Исполнитель: <asp:Label ID="lblAuthor" runat="server" /></p>
<asp:Button ID="btnDelete" runat="server" Text="Удалить" OnClick="btnDelete_Click" />
<asp:Button ID="btnCancel" runat="server" Text="Отмена" OnClick="btnCancel_Click" />
<asp:Label ID="lblMsg" runat="server" ForeColor="Red" />
                    </div>
    </form>
</body>
</html>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LR2_2.Pages.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Авторизация</title>
</head>
<body>
<form id="form1" runat="server">
  <h3>Вход</h3>
        <p>Логин: <asp:TextBox ID="txtLogin" runat="server" /></p>
        <p>Пароль: <asp:TextBox ID="txtPass" runat="server" TextMode="Password" /></p>
        <p><asp:Button ID="btnLogin" runat="server" Text="Войти" OnClick="btnLogin_Click" />
           <asp:Label ID="lblMsg" runat="server" ForeColor="Red" /></p>
</form>
</body>
</html>

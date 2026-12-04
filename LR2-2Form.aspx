<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LR2-2Form.aspx.cs" Inherits="LR2_2.LR2_2Form" %>

<!-- <appSettings>
  <add key="ValidationSettings:UnobtrusiveValidationMode" value="None" />
</appSettings>-->

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Документооборот</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3>Список документов</h3>
            <asp:GridView ID="grvDocs" runat="server" AutoGenerateColumns="false">
    <Columns>
        <asp:BoundField DataField="ID" HeaderText="ID" />
        <asp:BoundField DataField="Title" HeaderText="Заголовок" />
        <asp:BoundField DataField="Author" HeaderText="Исполнитель" />
        <asp:BoundField DataField="DocType" HeaderText="Тип" />
        <asp:BoundField DataField="DaysToComplete" HeaderText="Срок, дней" />
        <asp:BoundField DataField="Email" HeaderText="E-mail" />
        <asp:TemplateField HeaderText="Действия">
            <ItemTemplate>
                <asp:HyperLink runat="server" CssClass="btn-action"
                    NavigateUrl='<%# Eval("ID", "Pages/Details.aspx?id={0}") %>' Text="Просмотр" />
                <asp:HyperLink runat="server" CssClass="btn-action"
                    NavigateUrl='<%# Eval("ID", "Pages/Edit.aspx?id={0}") %>' Text="Правка" />
                <asp:HyperLink runat="server" CssClass="btn-action"
                    NavigateUrl='<%# Eval("ID", "Pages/Delete.aspx?id={0}") %>' Text="Удалить" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

            <h3>Добавить документ</h3>
            <table>
                <tr>
                    <td>Заголовок:</td>
                    <td>
                        <asp:TextBox ID="txtTitle" runat="server" />
                        <asp:RequiredFieldValidator ID="valTitle" runat="server"
                            ControlToValidate="txtTitle"
                            ErrorMessage="Заголовок не может быть пустым."
                            ForeColor="Red" Text="*" />
                    </td>
                </tr>
                <tr>
                    <td>Исполнитель (ФИО):</td>
                    <td>
                        <asp:TextBox ID="txtAuthor" runat="server" />
                        <asp:RequiredFieldValidator ID="valAuthor" runat="server"
                            ControlToValidate="txtAuthor"
                            ErrorMessage="Укажите исполнителя."
                            ForeColor="Red" Text="*" />
                    </td>
                </tr>
                <tr>
                    <td>Срок исполнения (дней):</td>
                    <td>
                        <asp:TextBox ID="txtDays" runat="server" />
                        <asp:RangeValidator ID="valDays" runat="server"
                            ControlToValidate="txtDays" Type="Integer"
                            MinimumValue="1" MaximumValue="365"
                            ErrorMessage="Срок: целое число от 1 до 365."
                            ForeColor="Red" Text="*" />
                    </td>
                </tr>
                <tr>
                    <td>E-mail исполнителя:</td>
                    <td>
                        <asp:TextBox ID="txtEmail" runat="server" />
                        <asp:RegularExpressionValidator ID="valEmail" runat="server"
                            ControlToValidate="txtEmail"
                            ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                            ErrorMessage="Некорректный e-mail."
                            ForeColor="Red" Text="*" />
                    </td>
                </tr>
            </table>
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red" />
            <asp:RequiredFieldValidator ID="valDaysReq" runat="server" ControlToValidate="txtDays" ErrorMessage="Укажите срок исполнения." ForeColor="Red" Text="*" />

            <asp:ValidationSummary ID="valSummary" runat="server" ForeColor="Red" />
            <asp:Button ID="btnAdd" runat="server" Text="Добавить документ" OnClick="btnAdd_Click" />
            <asp:Button ID="But" runat="server" Text="Курс ЦБ" OnClick="But_Click" />
            <asp:LinkButton ID = "lnkLogout" runat="server" OnClick="lnkLogout_Click" Text="Выйти" />
        </div>
    </form>
</body>
</html>
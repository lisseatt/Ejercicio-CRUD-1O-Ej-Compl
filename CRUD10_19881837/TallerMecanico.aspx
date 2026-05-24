<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TallerMecanico.aspx.cs" Inherits="CRUD10_19881837.TallerMecanico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 70%;
        }
        .auto-style2 {
            width: 199px;
        }
        .auto-style3 {
            width: 70px;
        }
        .auto-style4 {
            width: 741px;
        }
        .auto-style5 {
            width: 199px;
            height: 26px;
        }
        .auto-style6 {
            width: 70px;
            height: 26px;
        }
        .auto-style7 {
            width: 741px;
            height: 26px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
                <h1>Taller Mecanico Liss</h1>
                <table class="auto-style1">
                    <tr>
                        <td class="auto-style2">Id</td>
                        <td class="auto-style3">:</td>
                        <td class="auto-style4">
                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            <asp:Button ID="Button6" runat="server" Height="23px" OnClick="Button6_Click" Text="Search" Width="80px" />
                            <br />
                            <asp:Label ID="Label1" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Placa Vehiculo</td>
                        <td class="auto-style3">:</td>
                        <td class="auto-style4">
                            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Id Mecanico</td>
                        <td class="auto-style3">:</td>
                        <td class="auto-style4">
                            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style5">Id Producto</td>
                        <td class="auto-style6">:</td>
                        <td class="auto-style7">
                            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Descripcion</td>
                        <td class="auto-style3">:</td>
                        <td class="auto-style4">
                            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Fecha reparacon</td>
                        <td class="auto-style3">:</td>
                        <td class="auto-style4">
                            <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Costo Total</td>
                        <td class="auto-style3">:</td>
                        <td class="auto-style4">
                            <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <asp:Button ID="Button1" runat="server" Height="39px" OnClick="Button1_Click" Text="New" Width="80px" />
&nbsp;
                <asp:Button ID="Button2" runat="server" Height="39px" OnClick="Button2_Click" Text="Save" Width="80px" />
&nbsp;
                <asp:Button ID="Button3" runat="server" Height="39px" OnClick="Button3_Click" Text="Update" Width="80px" />
&nbsp;
                <asp:Button ID="Button4" runat="server" Height="39px" OnClick="Button4_Click" Text="Delete" Width="80px" />
&nbsp;
                <asp:Button ID="Button5" runat="server" Height="39px" OnClick="Button5_Click" Text="Show" Width="80px" />
                <br />
                <br />
                <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Height="125px" Width="441px">
                    <AlternatingRowStyle BackColor="White" />
                    <FooterStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#FFCC66" ForeColor="#333333" HorizontalAlign="Center" />
                    <RowStyle BackColor="#FFFBD6" ForeColor="#333333" />
                    <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="Navy" />
                    <SortedAscendingCellStyle BackColor="#FDF5AC" />
                    <SortedAscendingHeaderStyle BackColor="#4D0000" />
                    <SortedDescendingCellStyle BackColor="#FCF6C0" />
                    <SortedDescendingHeaderStyle BackColor="#820000" />
                </asp:GridView>
            </center>
        </div>
    </form>
</body>
</html>

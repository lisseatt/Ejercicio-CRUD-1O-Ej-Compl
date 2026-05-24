<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm_Product.aspx.cs" Inherits="CRUD10_19881837.WebForm_Product" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 63%;
        }
        .auto-style2 {
            width: 186px;
            font-weight: 700;
        }
        .auto-style3 {
            width: 48px;
        }
    </style>
</head>
<body style="height: 340px">
    <form id="form1" runat="server">
        <div>
            <center>
                <h1>Product</h1>
                <table class="auto-style1">
                    <tr>
                        <td class="auto-style2">ProductID</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                            <asp:Button ID="Button6" runat="server" Height="21px" Text="Search" Width="85px" OnClick="Button6_Click" />
                            <br />
                            <asp:Label ID="Label1" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">CategoryID</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">SupplierID</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Product</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Description</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Image</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox6" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">Price</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">NumberInStock</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox8" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">NumberOnOrder</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox9" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="auto-style2">ReorderLevel</td>
                        <td class="auto-style3">:</td>
                        <td>
                            <asp:TextBox ID="TextBox10" runat="server"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <asp:Button ID="Button1" runat="server" Height="40px" OnClick="Button1_Click" Text="New" Width="86px" />
&nbsp;
                <asp:Button ID="Button2" runat="server" Height="40px" Text="Save" Width="86px" OnClick="Button2_Click" />
&nbsp;
                <asp:Button ID="Button3" runat="server" Height="40px" Text="Update" Width="86px" OnClick="Button3_Click" />
&nbsp;
                <asp:Button ID="Button4" runat="server" Height="40px" Text="Delete" Width="86px" OnClick="Button4_Click" />
&nbsp;
                <asp:Button ID="Button5" runat="server" Height="40px" Text="Show" Width="86px" OnClick="Button5_Click" />
&nbsp;
                <br />
                <br />
                <asp:GridView ID="GridView1" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Height="149px" Width="449px">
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

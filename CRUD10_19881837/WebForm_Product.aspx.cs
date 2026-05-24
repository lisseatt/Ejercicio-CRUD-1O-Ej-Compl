using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OleDb;

namespace CRUD10_19881837
{
    public partial class WebForm_Product : System.Web.UI.Page
    {
        OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\MINEDUCYT\Music\CRUD 10\Taller19881837.accdb");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";
            TextBox5.Text = "";
            TextBox6.Text = "";
            TextBox7.Text = "";
            TextBox8.Text = "";
            TextBox9.Text = "";
            TextBox10.Text = "";
            Label1.Text = "";

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int idProductoValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idProductoValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El ProductID debe ser un número entero válido.')", true);
                return;
            }

            int idCategoriaValido;
            if (!int.TryParse(TextBox2.Text.Trim(), out idCategoriaValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El CategoryID debe ser un número entero válido.')", true);
                return;
            }

            int idProveedorValido;
            if (!int.TryParse(TextBox3.Text.Trim(), out idProveedorValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El SupplierID debe ser un número entero válido.')", true);
                return;
            }

            double precioValido;
            if (!double.TryParse(TextBox7.Text.Trim(), out precioValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El Price debe ser un número decimal válido.')", true);
                return;
            }

            int stockValido;
            if (!int.TryParse(TextBox8.Text.Trim(), out stockValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El NumberInStock debe ser un número entero válido.')", true);
                return;
            }

            int ordenValido;
            if (!int.TryParse(TextBox9.Text.Trim(), out ordenValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El NumberOnOrder debe ser un número entero válido.')", true);
                return;
            }

            int reordenValido;
            if (!int.TryParse(TextBox10.Text.Trim(), out reordenValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El ReorderLevel debe ser un número entero válido.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("insert into [Product] values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','" + TextBox8.Text + "','" + TextBox9.Text + "','" + TextBox10.Text + "')", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Datos Guardados')", true);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            int idProductoValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idProductoValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El ProductID debe ser numérico.')", true);
                return;
            }

            int idCategoriaValido;
            if (!int.TryParse(TextBox2.Text.Trim(), out idCategoriaValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El CategoryID debe ser numérico.')", true);
                return;
            }

            int idProveedorValido;
            if (!int.TryParse(TextBox3.Text.Trim(), out idProveedorValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El SupplierID debe ser numérico.')", true);
                return;
            }

            double precioValido;
            if (!double.TryParse(TextBox7.Text.Trim(), out precioValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El Price debe ser un número decimal.')", true);
                return;
            }

            int stockValido;
            if (!int.TryParse(TextBox8.Text.Trim(), out stockValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El NumberInStock debe ser numérico.')", true);
                return;
            }

            int ordenValido;
            if (!int.TryParse(TextBox9.Text.Trim(), out ordenValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El NumberOnOrder debe ser numérico.')", true);
                return;
            }

            int reordenValido;
            if (!int.TryParse(TextBox10.Text.Trim(), out reordenValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El ReorderLevel debe ser numérico.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("update [Product] set [CategoryID]='" + TextBox2.Text + "',[SupplierID]='" + TextBox3.Text + "',[Product]='" + TextBox4.Text + "',[Description]='" + TextBox5.Text + "',[Image]='" + TextBox6.Text + "',[Price]='" + TextBox7.Text + "',[NumberInStock]='" + TextBox8.Text + "',[NumberOnOrder]='" + TextBox9.Text + "',[ReorderLevel]='" + TextBox10.Text + "' where [ProductID]='" + TextBox1.Text + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Datos Actualizados')", true);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            int idProductoValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idProductoValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al eliminar. Ingrese un ProductID numérico válido.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("delete from [Product] Where [ProductID]='" + TextBox1.Text + "'", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Product Deleted')", true);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("select * from Product", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            int idProductoValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idProductoValido))
            {
                Label1.Text = "Por favor, digite un ProductID numérico válido para buscar.";
                return;
            }

            bool temp = false;
            con.Open();
            OleDbCommand cmd = new OleDbCommand("select * from [Product] Where [ProductID]='" + TextBox1.Text.Trim() + "'", con);
            OleDbDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TextBox2.Text = dr.GetValue(1).ToString();
                TextBox3.Text = dr.GetValue(2).ToString();
                TextBox4.Text = dr.GetValue(3).ToString();
                TextBox5.Text = dr.GetValue(4).ToString();
                TextBox6.Text = dr.GetValue(5).ToString();
                TextBox7.Text = dr.GetValue(6).ToString();
                TextBox8.Text = dr.GetValue(7).ToString();
                TextBox9.Text = dr.GetValue(8).ToString();
                TextBox10.Text = dr.GetValue(9).ToString();
                temp = true;
            }
            if (temp == false)
            {
                Label1.Text = "Product not found";
            }
            con.Close();
        }
    }
}
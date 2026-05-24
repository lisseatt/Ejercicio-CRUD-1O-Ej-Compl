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
    public partial class TallerMecanico : System.Web.UI.Page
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
            Label1.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int idValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El Id de reparación debe ser un número entero válido.')", true);
                return;
            }

            double costoValido;
            if (!double.TryParse(TextBox7.Text.Trim(), out costoValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El Costo Total debe ser un valor numérico decimal válido.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("insert into [Reparaciones] values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "')", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Datos Guardados correctamente')", true);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            int idValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El Id debe ser un número entero válido.')", true);
                return;
            }

            double costoValido;
            if (!double.TryParse(TextBox7.Text.Trim(), out costoValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El Costo Total debe ser numérico.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("update [Reparaciones] set [PlacaVehiculo]='" + TextBox2.Text + "',[IdMecanico]='" + TextBox3.Text + "',[IdProducto]='" + TextBox4.Text + "',[Descripcion]='" + TextBox5.Text + "',[FechaReparacion]='" + TextBox6.Text + "',[CostoTotal]='" + TextBox7.Text + "' where [Id]=" + TextBox1.Text, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Datos Actualizados correctamente')", true);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            int idValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idValido))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Error al eliminar. Ingrese un Id numérico válido.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("delete from [Reparaciones] Where [Id]=" + TextBox1.Text, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Registro Eliminado')", true);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("select * from [Reparaciones]", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            int idValido;
            if (!int.TryParse(TextBox1.Text.Trim(), out idValido))
            {
                Label1.Text = "Por favor, digite un Id numérico válido para buscar.";
                return;
            }

            bool temp = false;
            con.Open();
            OleDbCommand cmd = new OleDbCommand("select * from [Reparaciones] Where [Id]=" + TextBox1.Text.Trim(), con);
            OleDbDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                TextBox2.Text = dr.GetValue(1).ToString();
                TextBox3.Text = dr.GetValue(2).ToString();
                TextBox4.Text = dr.GetValue(3).ToString();
                TextBox5.Text = dr.GetValue(4).ToString();
                TextBox6.Text = dr.GetValue(5).ToString();
                TextBox7.Text = dr.GetValue(6).ToString();
                temp = true;
            }
            if (temp == false)
            {
                Label1.Text = "La reparación no fue encontrada";
            }
            con.Close();
        }
    }
}
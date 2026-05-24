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
    public partial class WebForm_Employee : System.Web.UI.Page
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
            TextBox11.Text = "";
            TextBox12.Text = "";
            Label1.Text = "";
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int empleadoId;
            if (!int.TryParse(TextBox1.Text.Trim(), out empleadoId))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El EmployeeID debe ser un número entero válido.')", true);
                return; 
            }

            long telefono;
            if (!long.TryParse(TextBox9.Text.Trim(), out telefono))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El campo Phone debe contener splo números sin guiones.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("insert into [Employee] values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "','" + TextBox7.Text + "','" + TextBox8.Text + "','" + TextBox9.Text + "','" + TextBox10.Text + "','" + TextBox11.Text + "','" + TextBox12.Text + "')", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Empleado guardado con éxito')", true);
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            int empleadoId;
            if (!int.TryParse(TextBox1.Text.Trim(), out empleadoId))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('No se puede actualizar. El EmployeeID tiene que ser numérico.')", true);
                return;
            }

            long telefono;
            if (!long.TryParse(TextBox9.Text.Trim(), out telefono))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('El campo Phone debe ser numérico para guardarse.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("update [Employee] set [LastName]='" + TextBox2.Text + "',[FirstName]='" + TextBox3.Text + "',[MiddleInitial]='" + TextBox4.Text + "',[Address]='" + TextBox5.Text + "',[City]='" + TextBox6.Text + "',[State]='" + TextBox7.Text + "',[ZipCode]='" + TextBox8.Text + "',[Phone]=" + TextBox9.Text + ",[EmailAddress]='" + TextBox10.Text + "',[Password]='" + TextBox11.Text + "',[Status]='" + TextBox12.Text + "' where [EmployeeID]=" + TextBox1.Text, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Datos actualizados correctamente')", true);
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            int empleadoId;
            if (!int.TryParse(TextBox1.Text.Trim(), out empleadoId))
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Ingrese un ID numérico válido para eliminarlo.')", true);
                return;
            }

            OleDbDataAdapter da = new OleDbDataAdapter("delete from [Employee] where [EmployeeID]=" + TextBox1.Text, con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "alertMessage", "alert('Empleado eliminado')", true);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            OleDbDataAdapter da = new OleDbDataAdapter("select * from [Employee]", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            int empleadoId;
            if (!int.TryParse(TextBox1.Text.Trim(), out empleadoId))
            {
                Label1.Text = "Por favor, digite un ID numérico válido.";
                return;
            }

            bool temp = false;
            con.Open();
            OleDbCommand cmd = new OleDbCommand("select * from [Employee] where [EmployeeID]=" + TextBox1.Text.Trim(), con);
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
                TextBox11.Text = dr.GetValue(10).ToString(); 
                TextBox12.Text = dr.GetValue(11).ToString(); 
                temp = true;
            }
            if (temp == false)
            {
                Label1.Text = "Empleado no encontrado";
            }
            con.Close();
        }
    }
}
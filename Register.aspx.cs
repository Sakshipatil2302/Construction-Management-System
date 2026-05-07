using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class ruang_admin_Register : System.Web.UI.Page
{
    SqlConnection conn = new SqlConnection("Data Source=DESKTOP-MNVB9CI\\SQLEXPRESS01;Initial Catalog=Polymors;Integrated Security=True");
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (ddlposition.SelectedIndex == 0)
        {
            ScriptManager.RegisterClientScriptBlock(Button1, this.GetType(), "alert", "<script>alert('Please Select Position')</script>", false);
            return;
        }
        SqlCommand cmd = new SqlCommand("insert into new_register(Position_id,Position_nm,F_nm,L_nm,E_id,U_nm,Pass)values(@pos_id,@pos_nm,@fnm,@lnm,@eid,@unm,@pass)", conn);
        cmd.Parameters.AddWithValue("@pos_id", ddlposition.SelectedValue);
        cmd.Parameters.AddWithValue("@pos_nm", ddlposition.SelectedItem.Text);
        cmd.Parameters.AddWithValue("@fnm", txtfnm.Text);
        cmd.Parameters.AddWithValue("@lnm", txtlnm.Text);
        cmd.Parameters.AddWithValue("@eid", txteid.Text);
        cmd.Parameters.AddWithValue("@unm", txtunm.Text);
        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

        try
        {


            conn.Open();

            int t = cmd.ExecuteNonQuery();

            if (t > 0)
            {

                Response.Write("<Script>alert('Employee Added Successfully...')</script>");
                clear();

            }

            else
            {
                Response.Write("<Script>alert('Employee Detail not saved')</script>");

            }

        }
        catch (Exception ex)
        {
            lblerror.Text = "something went wrong" + ex.Message;

        }

        conn.Close(); 
    }


    void clear()
    {

        txtcpass.Text = "";
        txteid.Text = "";
        txtfnm.Text = "";
        txtlnm.Text = "";
        txtPassword.Text = "";
        txtunm.Text = "";
        ddlposition.SelectedIndex = 0;
      

    }
}
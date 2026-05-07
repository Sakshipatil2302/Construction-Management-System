using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Adminlog : System.Web.UI.Page
{
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
         SqlConnection conn = new SqlConnection(strcon);
         SqlCommand cmd = new SqlCommand("select * from Login_master where  admin_name=@adminnname and password=@password", conn);
           

            cmd.Parameters.AddWithValue("@adminnname", txtname.Text);

            cmd.Parameters.AddWithValue("@password", txtpass.Text);

           SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            if (ds.Tables[0].Rows.Count > 0)
            {

            
                Session["admin"] = txtname.Text;
               
                Response.Redirect("Dashboard.aspx");

            }
            else
            {
                Response.Write("<Script>alert('User Name and Password Does Not Match..')</script>");
            clear();
            }
        }
    
    private void clear()

    {



        txtname.Text = "";
    }
       
    }

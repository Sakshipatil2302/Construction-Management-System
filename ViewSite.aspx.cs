using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class ViewSite : System.Web.UI.Page
{
    String strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            spcorder();
        }

    }

     void spcorder()
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("Select  Sitename, SUM(amt_in) as INn ,SUM(amt_out) as OUT from expencemst group by Sitename", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        GridView.DataSource = ds;
        GridView.DataBind();

    }


     protected void btnaddrec_Click(object sender, EventArgs e)
     {
        Response.Redirect("Add_receipt.aspx"); // ✅ Correct

    }

    protected void btnaddex_Click(object sender, EventArgs e)
     {
         Response.Redirect("Add_expense.aspx");
     }
   

}
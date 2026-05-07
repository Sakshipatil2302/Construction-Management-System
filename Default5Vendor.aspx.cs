using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default5Vendor : System.Web.UI.Page
{
    static string vid;
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

           
          vid= Request.QueryString["vid"];

            // btnupdate.Visible = true;
            // databind();
            gridbind();
        }

    }
    private void gridbind()
    {

        SqlConnection conn = new SqlConnection(strcon);
        
        SqlCommand cmd = new SqlCommand("select Vendorid,VendorNm,SiteName,MaterialName,Amount from Vendormst where Vendorid=@Vendorid", conn);
        cmd.Parameters.AddWithValue("@Vendorid",vid);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        if (ds.Tables[0].Rows.Count > 0)
        {
            txtid.Text = ds.Tables[0].Rows[0][0].ToString();
            txtname.Text = ds.Tables[0].Rows[0][1].ToString();
            txtsite.Text = ds.Tables[0].Rows[0][2].ToString();
            txtmaterial.Text = ds.Tables[0].Rows[0][3].ToString();
            Txtamt.Text = ds.Tables[0].Rows[0][4].ToString();
        }


       // GridVendor.DataSource = ds;
     //   GridVendor.DataBind();
        
         
    }












    protected void Button_Click(object sender, EventArgs e)
    {
        Response.Redirect("Vendor.aspx");
    }

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);
      
        SqlCommand cmd = new SqlCommand("update Vendormst set VendorNm=@vendorname,SiteName=@sitename,MaterialName=@materialname,Amount=@amount where Vendorid=@Vendorid", conn);
        
        cmd.Parameters.AddWithValue("@Vendorid", vid);
        cmd.Parameters.AddWithValue("@vendorname", txtname.Text);
        cmd.Parameters.AddWithValue("@sitename", txtsite.Text);
        cmd.Parameters.AddWithValue("@materialname", txtmaterial.Text);
        cmd.Parameters.AddWithValue("@amount", Txtamt.Text);
       
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
     
        Response.Redirect("ViewVendor.aspx");
      
        


    }

    protected void btndelete_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("delete from Vendormst  where Vendorid=@Vendorid", conn);
        cmd.Parameters.AddWithValue("@Vendorid", vid);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        Response.Write("<script>alert('Category Deleted Successfully')</script>");
        Response.Redirect("ViewVendor.aspx");
    }
}

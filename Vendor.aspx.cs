using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Vendor : System.Web.UI.Page
{
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtdate.Text = DateTime.Now.ToString("yyyy-MM-dd");

           // btnupdate.Visible = false;
            databind();
             work();
        }

    }
   

    private void databind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select  site_name,site_id from sitemst", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        sitename.DataSource = ds;
        sitename.DataTextField = "site_name";
        sitename.DataValueField = "site_id";
        sitename.DataBind();
        sitename.Items.Insert(0, new ListItem("Select a Site"));

    }
    protected void butsub_Click(object sender, EventArgs e)
    {
        if (sitename.SelectedItem.Text == "Select a Site")
        {



            Response.Write("<script>alert('Please select Site')</script>");
        }
        else
        {
            SqlConnection conn = new SqlConnection(strcon);

            SqlCommand cmd = new SqlCommand("insert into Vendormst(VendorNm,SiteName,MaterialName,amt_in,Amount,paymode,paydate,workcat,ER) values (@VendorNm,@SiteName,@MaterialName,@amt_in,@Amount,@paymode,@paydate,@workcat,@ER)", conn);


            cmd.Parameters.AddWithValue("@VendorNm", txtvendor.Text);
            cmd.Parameters.AddWithValue("@SiteName", sitename.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@MaterialName", TxtDesc.Text);
            //cmd.Parameters.AddWithValue("@Rate", txtrate.Text);
            cmd.Parameters.AddWithValue("@amt_in", 0);
            cmd.Parameters.AddWithValue("@Amount", txtamount.Text);
            cmd.Parameters.AddWithValue("@paydate", txtdate.Text);
            cmd.Parameters.AddWithValue("@paymode", ddlpay.Text);
            cmd.Parameters.AddWithValue("@workcat", ddlwork.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@ER", 'E');


            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
          //  gridbind();



            SqlCommand cmd1 = new SqlCommand("insert into expensemst(SiteName,partynm,amt_in,amt_out,paymode,paydate,workcat,descrip,ER) values (@SiteName,@partynm,@amt_in,@amt_out,@paymode,@paydate,@workcat,@descrip,@ER)", conn);

            cmd1.Parameters.AddWithValue("@partynm", txtvendor.Text);
            cmd1.Parameters.AddWithValue("@SiteName", sitename.SelectedItem.Text);
            cmd1.Parameters.AddWithValue("@descrip", TxtDesc.Text);
            //cmd.Parameters.AddWithValue("@Rate", txtrate.Text);
            cmd1.Parameters.AddWithValue("@amt_in", 0);
            cmd1.Parameters.AddWithValue("@amt_out", txtamount.Text);
            cmd1.Parameters.AddWithValue("@paydate", txtdate.Text);
            cmd1.Parameters.AddWithValue("@paymode", ddlpay.Text);
            cmd1.Parameters.AddWithValue("@workcat", ddlwork.SelectedItem.Text);
            cmd1.Parameters.AddWithValue("@ER", 'E');

            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);



            Response.Write("<Script>alert(' Site Added Successfully...')</script>");

            Response.Redirect("ViewVendor.aspx");

        }

    }

    protected void sitename_SelectedIndexChanged(object sender, EventArgs e)
    {
        //SqlConnection conn = new SqlConnection(strcon);

        //SqlCommand cmd = new SqlCommand("select * from Materialsitemst where usiteid=@usiteid", conn);
        //cmd.Parameters.AddWithValue("@usiteid",sitename.SelectedItem.Value);
        //SqlDataAdapter da = new SqlDataAdapter(cmd);
        //DataSet ds = new DataSet();
        //da.Fill(ds);

        //ddlMaterial.DataSource = ds;
        //ddlMaterial.DataTextField = "material";
       
        //ddlMaterial.DataBind();
        //ddlMaterial.Items.Insert(0, new ListItem("-Select a Material-"));

    }
  
    private void clear()

    {

        txtamount.Text = "";
        txtvendor.Text = "";
     


    }
    private void work()
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd1 = new SqlCommand("select * from Category", conn);

        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);

        ddlwork.DataSource = ds1;
        ddlwork.DataTextField = "CategoryNM";
        ddlwork.DataValueField = "CategoryNM";
        ddlwork.DataBind();

        ddlwork.Items.Insert(0, new ListItem("--Select--", "0"));
    }
   

}

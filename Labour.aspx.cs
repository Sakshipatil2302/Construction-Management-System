using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Labour : System.Web.UI.Page
{
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtdate.Text = DateTime.Now.ToString("yyyy-MM-dd");

            databind();
            gridbind();
            work();
        }

    }
    private void gridbind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from sitemst", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        //GridViewLabour.DataSource = ds;
        //GridViewLabour.DataBind();

    }

    private void databind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from sitemst", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        sitename.DataSource = ds;
        sitename.DataTextField = "site_name";
        sitename.DataValueField = "site_id";
        sitename.DataBind();
        sitename.Items.Insert(0, new ListItem("Select a Site"));

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (sitename.SelectedItem.Text == "Select a Site")
        {
            Response.Write("<script>alert('Please select Site')</script>");
        }
        else
        {
            SqlConnection conn = new SqlConnection(strcon);

            SqlCommand cmd = new SqlCommand("insert into Labourmst(SiteName,labournm, workcat,amt_in,amt_out,paydate,paymode,descrip) values (@SiteName,@labournm,@workcat,@amt_in,@amt_out,@paydate,@paymode,@descrip)", conn);

            cmd.Parameters.AddWithValue("@SiteName", sitename.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@labournm", txtLabournm.Text);
            cmd.Parameters.AddWithValue("@workcat", ddlwork.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@amt_in", 0);
            cmd.Parameters.AddWithValue("@amt_out", txtlabpay.Text);
            cmd.Parameters.AddWithValue("@paydate", txtdate.Text);
            cmd.Parameters.AddWithValue("@paymode", ddlpay.Text);
            cmd.Parameters.AddWithValue("@descrip", TxtDesc.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);



            SqlCommand cmd1 = new SqlCommand("insert into expensemst(SiteName,partynm,labournm,paymode,paydate,workcat,amt_in,amt_out,descrip,ER) values(@SiteName,@partynm,@labournm,@paymode,@paydate,@workcat,@amt_in,@amt_out,@descrip,@ER)", conn);
            cmd1.Parameters.AddWithValue("@SiteName", sitename.SelectedItem.Text);
            cmd1.Parameters.AddWithValue("@partynm", txtLabournm.Text);
            cmd1.Parameters.AddWithValue("@labournm", txtLabournm.Text);
            cmd1.Parameters.AddWithValue("@paymode", ddlpay.Text);
            cmd1.Parameters.AddWithValue("@paydate", txtdate.Text);
            cmd1.Parameters.AddWithValue("@workcat", ddlwork.SelectedItem.Text);
            cmd1.Parameters.AddWithValue("@amt_in", 0);
            cmd1.Parameters.AddWithValue("@amt_out", txtlabpay.Text);
            cmd1.Parameters.AddWithValue("@descrip", TxtDesc.Text);
            cmd1.Parameters.AddWithValue("@ER", 'E');
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);

            Response.Write("<Script>alert('Customer Site Labour  Updated Successfully...')</script>");
            Response.Redirect("ViewLabour.aspx");
        }

      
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
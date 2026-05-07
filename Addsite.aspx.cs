using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Addsite : System.Web.UI.Page
{
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            btnupdate.Visible = false;
            databind();
        }

    }

    private void databind()

    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from sitemst", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        GridView1.DataSource = ds;
        GridView1.DataBind();

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("insert into sitemst(site_name,cust_name,mobile_no,email_id,total_construction,total_estimation,advance,Date) values (@site_name,@cust_name,@mobile_no,@email_id,@total_construction,@total_estimation,@advance,@Date)", conn);
       


        cmd.Parameters.AddWithValue("@site_name", txtsitename.Text);
        cmd.Parameters.AddWithValue("@cust_name", txtcustname.Text);
        cmd.Parameters.AddWithValue("@mobile_no", txtmobno.Text);
        cmd.Parameters.AddWithValue("@email_id", txtemail.Text);
        cmd.Parameters.AddWithValue("@total_estimation", txtesitmation.Text);
        cmd.Parameters.AddWithValue("@total_construction", txttotconst.Text);
        cmd.Parameters.AddWithValue("@advance", txtadvance.Text);
        cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToShortDateString());

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);


        //SqlCommand cmd1 = new SqlCommand(" insert into expensemst (Sitename,partynm,amt_in,amt_out,paydate) values (@Sitename,@partynm,@amt_in,@amt_out,@paydate)", conn);


        //cmd1.Parameters.AddWithValue("@Sitename", txtsitename.Text);
        //cmd1.Parameters.AddWithValue("@partynm", txtcustname.Text);
        //cmd1.Parameters.AddWithValue("@amt_in", txtadvance.Text);
        //cmd1.Parameters.AddWithValue("@amt_out", 0);
        //cmd1.Parameters.AddWithValue("@paydate", DateTime.Now.ToShortDateString());


        //SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        //DataSet ds1 = new DataSet();
        //da1.Fill(ds1);

     

          Response.Write("<Script>alert('Customer Site Added Successfully...')</script>");

          Response.Redirect("Dashboard.aspx");
         
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        Button btn = sender as Button;
        GridViewRow r = (GridViewRow)btn.NamingContainer;



        Label l = (Label)r.FindControl("lblregid");
        HiddenField1.Value = l.Text;

        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("delete from sitemst where site_id=@siteid", conn);
        cmd.Parameters.AddWithValue("@siteid", HiddenField1.Value);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        databind();

        Response.Write("<script>alert('Site Deleted successfully')</script>>");



    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        Button1.Visible = true;
        btnupdate.Visible = false;
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("update sitemst set site_name=@sitename,cust_name=@custname,mobile_no=@mobileno,email_id=@email,total_construction=@totalconstruction,total_estimation=@totalestimation,advance=@advance where site_id=@siteid ", conn);
        cmd.Parameters.AddWithValue("@sitename", txtsitename.Text);
        cmd.Parameters.AddWithValue("@custname", txtcustname.Text);
        cmd.Parameters.AddWithValue("@mobileno", txtmobno.Text);
        cmd.Parameters.AddWithValue("@email", txtemail.Text);
        cmd.Parameters.AddWithValue("@totalconstruction", txttotconst.Text);
        cmd.Parameters.AddWithValue("@totalestimation", txtesitmation.Text);
        cmd.Parameters.AddWithValue("@advance", txtadvance.Text);
        cmd.Parameters.AddWithValue("@siteid", HiddenField1.Value);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        databind();

        Response.Write("<script>alert('Site Updated successfully')</script>>");


    }
    protected void btnedit_Click(object sender, EventArgs e)
    {
        Button1.Visible = false;
        btnupdate.Visible = true;
        Button btn = sender as Button;
        GridViewRow r = (GridViewRow)btn.NamingContainer;



        Label l = (Label)r.FindControl("lblregid");
        HiddenField1.Value = l.Text;

        Label l1 = (Label)r.FindControl("lblsitename");
        txtsitename.Text = l1.Text;

        Label l2 = (Label)r.FindControl("lblcustname");
        txtcustname.Text = l2.Text;

        Label l3 = (Label)r.FindControl("lblmobileno");
        txtmobno.Text = l3.Text;

        Label l4 = (Label)r.FindControl("lblEmailid");
        txtemail.Text = l4.Text;


        Label l5 = (Label)r.FindControl("lblconstruction");
        txttotconst.Text = l5.Text;


        Label l6 = (Label)r.FindControl("lblEstimation");
        txtesitmation.Text = l6.Text;

        Label l7 = (Label)r.FindControl("lbladvance");
        txtadvance.Text = l7.Text;
      }
   
}
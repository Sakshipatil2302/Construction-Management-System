using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

public partial class party : System.Web.UI.Page
{
    static string nm;
    static string eid;
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            nm = Request.QueryString["id"];
            eid = Request.QueryString["eid"];
            txtdate.Text = DateTime.Now.AddDays(5).ToString("dd-MM-yyyy");
            bindparty();
        }
    }

    private void bindparty()
    {


        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select exid,Sitename,partynm,paydate,paymode,workcat,amt_in,amt_out,descrip from expensemst where exid= @exid", conn);
        cmd.Parameters.AddWithValue("@exid", eid);
        cmd.Parameters.AddWithValue("@partynm", nm);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        if (ds.Tables[0].Rows.Count > 0)
        {
            txtid.Text = ds.Tables[0].Rows[0][0].ToString();
            txtsite.Text = ds.Tables[0].Rows[0][1].ToString();
            txtparty.Text = ds.Tables[0].Rows[0][2].ToString();
          //  txtdate.Text = ds.Tables[0].Rows[0][3].ToString();
            txtpay.Text = ds.Tables[0].Rows[0][4].ToString();
            txtwork.Text = ds.Tables[0].Rows[0][5].ToString();
            Txtamt.Text = ds.Tables[0].Rows[0][6].ToString();
            txtout.Text = ds.Tables[0].Rows[0][7].ToString();
            txtdescrip.Text = ds.Tables[0].Rows[0][8].ToString();
        }
       

    }


    protected void btnupdate_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("update expensemst set Sitename=@Sitename,partynm=@partynm,amt_out=@amt_out,amt_in=@amt_in,paymode=@paymode,paydate=@paydate,workcat=@workcat,descrip=@descrip where exid=@exid ", conn);

        cmd.Parameters.AddWithValue("@exid", eid);
        cmd.Parameters.AddWithValue("@Sitename",txtsite.Text);
        cmd.Parameters.AddWithValue("@partynm",txtparty.Text);
        cmd.Parameters.AddWithValue("@amt_out",txtout.Text);
        cmd.Parameters.AddWithValue("@amt_in",Txtamt.Text);
        cmd.Parameters.AddWithValue("@paymode",txtpay.Text);
        cmd.Parameters.AddWithValue("@paydate",Convert.ToDateTime(txtdate.Text));
        cmd.Parameters.AddWithValue("@workcat", txtwork.Text);
        cmd.Parameters.AddWithValue("@descrip",txtdescrip.Text);


        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        Response.Redirect("Default3.aspx?ID=Fortune");

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {

               SqlConnection conn = new SqlConnection(strcon);
         SqlCommand cmd = new SqlCommand("delete from expensemst where exid=@exid",conn);
         cmd.Parameters.AddWithValue("@exid", eid); 
         SqlDataAdapter da = new SqlDataAdapter(cmd);
         DataSet ds = new DataSet();
         da.Fill(ds);

         Response.Write("<script>alert('Category Deleted Successfully  ')</script>");
    }
}


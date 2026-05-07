using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Default4 : System.Web.UI.Page
{
    static string lid;
  
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lid = Request.QueryString["ID"];
            
            //databind();
            gridbind();
        }

    }
    private void gridbind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from Labourmst where id_lb=@id_lb", conn);

        cmd.Parameters.AddWithValue("@id_lb", lid);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        if (ds.Tables[0].Rows.Count > 0)
        {

            txtid.Text = ds.Tables[0].Rows[0][0].ToString();
            txtsite.Text = ds.Tables[0].Rows[0][1].ToString();
            txtlabour.Text = ds.Tables[0].Rows[0][2].ToString();
            txtwork.Text = ds.Tables[0].Rows[0][3].ToString();
            txtout.Text = ds.Tables[0].Rows[0][4].ToString();
        
        
        
        }

        GridViewLabour.DataSource = ds;
        GridViewLabour.DataBind();

    }










    protected void Button2_Click(object sender, EventArgs e)
    {
        Response.Redirect("Labour.aspx");
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("update Labourmst set sitename=@sitename ,labournm=@labournm,workcat=@workcat,amt_out=@amt_out where id_lb=@id_lb", conn);
        cmd.Parameters.AddWithValue("@id_lb", lid);
        cmd.Parameters.AddWithValue("@sitename", txtsite.Text);
        cmd.Parameters.AddWithValue("@labournm", txtlabour.Text);
        cmd.Parameters.AddWithValue("@workcat", txtwork.Text);
        cmd.Parameters.AddWithValue("@amt_out", txtout.Text);


        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        Response.Write("<script>alert('Labour details Updated Successfully  ')</script>");

        Response.Redirect("ViewLabour.aspx");

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("delete from Labourmst where id_lb=@id_lb", conn);
        cmd.Parameters.AddWithValue("@id_lb", txtid.Text);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        Response.Write("<script>alert('Labour details Deleted Successfully  ')</script>");

        Response.Redirect("ViewLabour.aspx");

    }
}
   

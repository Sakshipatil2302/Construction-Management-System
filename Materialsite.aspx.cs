using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Materialsite : System.Web.UI.Page
{
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            btnupdate.Visible = false;
            databind();
            gridbind();
        }

    }
    private void gridbind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select *  from Materialsitemst", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        //GridMaterial.DataSource = ds;
        //GridMaterial.DataBind();

    }

    private void databind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from sitemst", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        ddlsitename.DataSource = ds;
        ddlsitename.DataTextField = "site_name";
        ddlsitename.DataValueField = "site_id";
        ddlsitename.DataBind();
        ddlsitename.Items.Insert(0, new ListItem("Select a Site"));

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (ddlsitename.SelectedItem.Text == "Select a Site")
        {



            Response.Write("<script>alert('Please select Site')</script>");
        }
        else
        { 
            SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("insert into Materialsitemst(sitename,material,Rate,date,usiteid) values (@site_name,@material,@Rate,@date,@usiteid)", conn);



        cmd.Parameters.AddWithValue("@site_name", ddlsitename.SelectedItem.Text);
        cmd.Parameters.AddWithValue("@material", txtmaterial.Text);
        cmd.Parameters.AddWithValue("@Rate", txtrate.Text);
        cmd.Parameters.AddWithValue("@date", txtdate.Text);
        cmd.Parameters.AddWithValue("@usiteid", ddlsitename.SelectedValue);


        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);



        Response.Write("<Script>alert('Customer Site material  Updated Successfully...')</script>");

    }
}

        
        protected void btndelete_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            GridViewRow r = (GridViewRow)btn.NamingContainer;
            Label l = (Label)r.FindControl("lblsiteid");
           // VendorHiddenField1.Value = l.Text;

            SqlConnection conn1 = new SqlConnection(strcon);
            SqlCommand cmd1 = new SqlCommand("delete from Materialsitemst where usiteid=@usiteid", conn1);
           // cmd1.Parameters.AddWithValue("@usiteid", VendorHiddenField1.Value);
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);
            databind();
            gridbind();


            Response.Write("<script>alert('Site Deleted successfully')</script>>");



        }
        protected void btnupdate_Click(object sender, EventArgs e)
        {
        Button1.Visible = true;
        btnupdate.Visible = false;
            SqlConnection conn1 = new SqlConnection(strcon);
            SqlCommand cmd1 = new SqlCommand("update Materialsitemst set sitename=@sitename,material=@material,Rate=@Rate,date=@date where siteid=@usiteid ", conn1);
            cmd1.Parameters.AddWithValue("@sitename", ddlsitename.SelectedItem.Text);
            
            cmd1.Parameters.AddWithValue("@material", txtmaterial.Text);
            cmd1.Parameters.AddWithValue("@Rate", txtrate.Text);
        cmd1.Parameters.AddWithValue("@date", txtdate.Text);
        //cmd.Parameters.AddWithValue("@totalconstruction", txttotconst.Text);
        //cmd.Parameters.AddWithValue("@totalestimation", txtesitmation.Text);
        //cmd.Parameters.AddWithValue("@advance", txtadvance.Text);
       // cmd1.Parameters.AddWithValue("@usiteid", VendorHiddenField1.Value);
        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);
            databind();
            gridbind();
            clear();

            Response.Write("<script>alert('Site Updated successfully')</script>>");


        }

        private void clear()

        {

            txtrate.Text = "";
            txtdate.Text = "";
            databind();


        }
        protected void btnedit_Click(object sender, EventArgs e)
        {
        Button1.Visible = false;
            btnupdate.Visible = true;
            Button btn = sender as Button;
            GridViewRow r = (GridViewRow)btn.NamingContainer;



            Label l = (Label)r.FindControl("lblsiteid");
          //  VendorHiddenField1.Value = l.Text;

            Label l1 = (Label)r.FindControl("lblmaterialnm");
        txtmaterial.Text = l1.Text;

            Label l2 = (Label)r.FindControl("lblsitename");
        ddlsitename.SelectedItem.Text = l2.Text;

            Label l3 = (Label)r.FindControl("lblmaterialnm");
            txtmaterial.Text = l3.Text;


            Label l4 = (Label)r.FindControl("lblrate");
            txtrate.Text = l4.Text;

        Label l5 = (Label)r.FindControl("lbldate");
        txtdate.Text = l5.Text;

    }


    protected void btnview_Click(object sender, EventArgs e)
    {
        Response.Redirect("ViewSite.aspx");
    }
}
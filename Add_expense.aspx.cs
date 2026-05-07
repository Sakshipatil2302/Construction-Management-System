using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Add_expense : System.Web.UI.Page
{
    static string a;
    static string nm;
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Set today's date in the TextBox
            txtdate.Text = DateTime.Now.ToString("yyyy-MM-dd");

            databind();
          // work();
        }

    }

    private void databind()
    {

        nm = Request.QueryString["id"];

        SqlConnection conn = new SqlConnection(strcon);

        if (nm == null)
        {
            SqlCommand cmd1 = new SqlCommand("select * from sitemst", conn);
            SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);

            ddlsitename.DataSource = ds1;
            ddlsitename.DataTextField = "site_name";
            ddlsitename.DataValueField = "site_id";
            ddlsitename.DataBind();
        }
        else
        {


            SqlCommand cmd = new SqlCommand("select * from sitemst where site_name=@sitenm ", conn);
            cmd.Parameters.AddWithValue("@sitenm", nm);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ddlsitename.DataSource = ds;
            ddlsitename.DataTextField = "site_name";
            ddlsitename.DataValueField = "site_id";
            ddlsitename.DataBind();

        }
    }


    //private void work()
    //{
    //    SqlConnection conn = new SqlConnection(strcon);

    //    SqlCommand cmd1 = new SqlCommand("select * from Category", conn);

    //    SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
    //    DataSet ds1 = new DataSet();
    //    da1.Fill(ds1);

    //    ddlwork.DataSource = ds1;
    //    ddlwork.DataTextField = "CategoryNM";
    //    ddlwork.DataValueField = "CategoryNM";
    //    ddlwork.DataBind();

    //    ddlwork.Items.Insert(0, new ListItem("--Select--", "0"));
    //}

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (ddlsitename.SelectedItem.Text == "Select a Site")
        {
            Response.Write("<script>alert('Please select Site')</script>");
        }
        else
        {
            SqlConnection conn = new SqlConnection(strcon);

            SqlCommand cmd = new SqlCommand("insert into expensemst(Sitename,partynm,amt_in,amt_out,paymode,paydate,workcat,ex_on,descrip,ER) values (@Sitename,@partynm,@amt_in,@amt_out,@paymode,@paydate,@workcat,@ex_on,@descrip,@ER)", conn);

            cmd.Parameters.AddWithValue("@Sitename", ddlsitename.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@partynm", txtparty.Text);
            cmd.Parameters.AddWithValue("@amt_in", 0);
            cmd.Parameters.AddWithValue("@amt_out", txtamt.Text);
            cmd.Parameters.AddWithValue("@paymode", ddlpay.Text);
            cmd.Parameters.AddWithValue("@paydate", txtdate.Text);
            cmd.Parameters.AddWithValue("@workcat", txtcat.Text);
            cmd.Parameters.AddWithValue("@ex_on", ddlexon.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@descrip", txtmaterial.Text);
            cmd.Parameters.AddWithValue("@ER", 'E');



            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);



            Response.Write("<Script>alert('Expense Add successfully')</script>");
            Response.Redirect("ViewSite.aspx");
        }
    }
    protected void btncat_Click(object sender, EventArgs e)
    {
         SqlConnection conn = new SqlConnection(strcon);

       SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Category WHERE CategoryNM = @em", conn);
        checkCmd.Parameters.AddWithValue("@em", txtcat.Text);

        conn.Open(); 

        int categoryCount = (int)checkCmd.ExecuteScalar(); 

        if (categoryCount == 0) 
        {
           
            SqlCommand cmd = new SqlCommand("INSERT INTO Category (CategoryNM) VALUES (@em)", conn);
            cmd.Parameters.AddWithValue("@em", txtcat.Text);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            
            Response.Write("Category added successfully.");
        }
        else
        {
            Response.Write("Category already exists.");
        }
    }


    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchcity(string prefixText)
    {
        string strconnection = System.Configuration.ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
        SqlConnection con = new SqlConnection(strconnection);
        SqlDataAdapter da;
        DataTable dt;
        DataTable Result = new DataTable();
        string str = "SELECT CategoryNM FROM Category WHERE CategoryNM LIKE '" + prefixText + "%'";

        da = new SqlDataAdapter(str, con);
        dt = new DataTable();
        da.Fill(dt);


        List<string> Output = new List<string>();
        for (int i = 0; i < dt.Rows.Count; i++)
            Output.Add(dt.Rows[i][0].ToString());

        con.Close();
        a = Convert.ToString(Output);
        return Output;

    }
}
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class ViewLabour : System.Web.UI.Page
{
    static string a;
    static string lid;
    String strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            spcorder();
            lid = Request.QueryString["lid"];
        }

    }

    void spcorder()
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("Select  id_lb,SiteName,labournm, SUM(amt_out) as amt_out from Labourmst group by SiteName, labournm,id_lb", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        GridViewLabour.DataSource = ds;
        GridViewLabour.DataBind();

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Response.Redirect("Labour.aspx");
    }
    protected void imgbtn_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from Labourmst where labournm=@em OR SiteName=@em", conn);
        cmd.Parameters.AddWithValue("@em", txtsearch.Text);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);


        GridViewLabour.DataSource = ds;
        GridViewLabour.DataBind();

        ViewState["global_cityy"] = txtsearch.Text;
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
        string str = "SELECT DISTINCT labournm FROM Labourmst WHERE labournm LIKE '" + prefixText + "%' UNION SELECT DISTINCT SiteName FROM Labourmst WHERE SiteName LIKE '" + prefixText + "%'";
        ;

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
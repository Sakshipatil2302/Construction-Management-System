using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;

public partial class ViewVendor : System.Web.UI.Page
{
    static string a;
    static string vid;
    String strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            spcorder();
            vid = Request.QueryString["vid"];
        }

    }

    void spcorder()
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("Select Vendorid,  SiteName,VendorNm,Workcat,amt_in, SUM(Amount) as Amount,paydate from Vendormst group by SiteName, VendorNm, Workcat,amt_in,Vendorid,paydate", conn);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        GridView.DataSource = ds;
        GridView.DataBind();

    }
    protected void Button_Click(object sender, EventArgs e)
    {
        Response.Redirect("Vendor.aspx");
    }
    protected void imgbtn_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from vendormst where vendornm=@em OR workcat=@em", conn);
        cmd.Parameters.AddWithValue("@em", txtsearch.Text);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);


        GridView.DataSource = ds;
        GridView.DataBind();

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
        string str = "SELECT DISTINCT vendornm FROM vendormst WHERE vendornm LIKE '" + prefixText + "%' UNION SELECT DISTINCT workcat FROM vendormst WHERE workcat LIKE '" + prefixText + "%'";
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
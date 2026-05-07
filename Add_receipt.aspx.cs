using System;
using System.Activities.Statements;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Add_receipt : System.Web.UI.Page
{
    static string a;
    static string nm;
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtdate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            databind();
        }
    }

    private void databind()
    {
        nm = Request.QueryString["id"];
        using (SqlConnection conn = new SqlConnection(strcon))
        {
            SqlCommand cmd;

            if (string.IsNullOrEmpty(nm))
            {
                cmd = new SqlCommand("SELECT * FROM sitemst", conn);
            }
            else
            {
                cmd = new SqlCommand("SELECT * FROM sitemst WHERE site_name = @sitenm", conn);
                cmd.Parameters.AddWithValue("@sitenm", nm);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ddlpartynm.DataSource = ds;
            ddlpartynm.DataTextField = "site_name";
            ddlpartynm.DataValueField = "site_id";
            ddlpartynm.DataBind();
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (ddlpartynm.SelectedItem == null || ddlpartynm.SelectedItem.Text == "Select a Site")
        {
            Response.Write("<script>alert('Please select Site')</script>");
            return;
        }

        using (SqlConnection conn = new SqlConnection(strcon))
        {
            SqlCommand cmd = new SqlCommand("INSERT INTO expensemst (Sitename, workcat, partynm, amt_in, amt_out, paymode, paydate, descrip, ER) " +
                                            "VALUES (@Sitename, @workcat, @partynm, @amt_in, @amt_out, @paymode, @paydate, @descrip, @ER)", conn);

            cmd.Parameters.AddWithValue("@Sitename", ddlpartynm.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@partynm", txtparty.Text);
            cmd.Parameters.AddWithValue("@amt_in", Txtamt.Text);
            cmd.Parameters.AddWithValue("@amt_out", 0);
            cmd.Parameters.AddWithValue("@workcat", txtcat.Text);
            cmd.Parameters.AddWithValue("@paymode", ddlpay.Text);
            cmd.Parameters.AddWithValue("@paydate", txtdate.Text);
            cmd.Parameters.AddWithValue("@descrip", txtmaterial.Text);
            cmd.Parameters.AddWithValue("@ER", 'R');

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        Response.Write("<script>alert('Receipt added successfully')</script>");
        Response.Redirect("ViewSite.aspx");
    }

    protected void btncat_Click(object sender, EventArgs e)
    {
        using (SqlConnection conn = new SqlConnection(strcon))
        {
            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Category WHERE CategoryNM = @em", conn);
            checkCmd.Parameters.AddWithValue("@em", txtcat.Text);

            conn.Open();
            int categoryCount = (int)checkCmd.ExecuteScalar();

            if (categoryCount == 0)
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Category (CategoryNM) VALUES (@em)", conn);
                cmd.Parameters.AddWithValue("@em", txtcat.Text);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Category added successfully.')</script>");
            }
            else
            {
                Response.Write("<script>alert('Category already exists.')</script>");
            }

            conn.Close();
        }
    }

    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> Searchcity(string prefixText)
    {
        List<string> Output = new List<string>();
        string strconnection = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;

        using (SqlConnection con = new SqlConnection(strconnection))
        {
            string str = "SELECT CategoryNM FROM Category WHERE CategoryNM LIKE @prefixText + '%'";
            SqlCommand cmd = new SqlCommand(str, con);
            cmd.Parameters.AddWithValue("@prefixText", prefixText);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                Output.Add(row["CategoryNM"].ToString());
            }

            a = string.Join(",", Output);
        }

        return Output;
    }
}

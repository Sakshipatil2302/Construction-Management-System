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
using System.Web.Services;
using System.IO;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text;
using iTextSharp.text.pdf;

public partial class Default3 : System.Web.UI.Page
{
    static string nm;
    static string a;

    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)

        {
            nm= Request.QueryString["id"];
            // btnupdate.Visible = false;
            //databind();
            gridbind();
            spcorder();

            Label1.Text = Request.QueryString["id"];

            databind();
            workbind();
            paybind();
            expensebind();
           // BindGridMaterial();
            
        }

    }
    private void gridbind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select *  from expensemst where Sitename =@sitename", conn);
        cmd.Parameters.AddWithValue("@sitename", nm);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        GridMaterial.DataSource = ds;
        GridMaterial.DataBind();
        
    }


    protected void imgbtn_Click(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select * from expensemst where partynm=@em OR workcat=@em", conn);
        cmd.Parameters.AddWithValue("@em", txtsearch.Text);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);


        GridMaterial.DataSource = ds;
        GridMaterial.DataBind();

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
        string str ="SELECT DISTINCT partynm FROM expensemst WHERE partynm LIKE '" + prefixText + "%' UNION SELECT DISTINCT workcat FROM expensemst WHERE workcat LIKE '" + prefixText + "%'";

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
    void spcorder()
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("Select  Sitename, SUM(amt_in) as INn ,SUM(amt_out) as OUT from expensemst where Sitename=@sitename group by Sitename", conn);
        cmd.Parameters.AddWithValue("@sitename", nm);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        GridView.DataSource = ds;
        GridView.DataBind();
        
    }

    private void databind()
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd1 = new SqlCommand("select * from expensemst", conn);

        //SqlCommand cmd1 = new SqlCommand("SELECT DISTINCT partynm FROM expensemst", conn);
        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);

        partyddl.DataSource = ds1;
        partyddl.DataTextField = "partynm";
        partyddl.DataValueField = "partynm";
        partyddl.DataBind();

        partyddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));

        }

    private void workbind()
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd1 = new SqlCommand("select * from expensemst", conn);

        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);

        workddl.DataSource = ds1;
        workddl.DataTextField = "workcat";
        workddl.DataValueField = "workcat";
        workddl.DataBind();

        workddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
    }

    private void paybind()
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd1 = new SqlCommand("select * from expensemst", conn);

        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);

        payddl.DataSource = ds1;
        payddl.DataTextField = "paymode";
        payddl.DataValueField = "paymode";
        payddl.DataBind();

        payddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
        //payddl.Items.Add(new  System.Web.UI.WebControls.ListItem("--Select--", "0"));
    }

    private void expensebind()
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd1 = new SqlCommand("select * from expensemst", conn);

        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);

        expenseddl.DataSource = ds1;
        expenseddl.DataTextField = "ex_on";
        expenseddl.DataValueField = "ex_on";
        expenseddl.DataBind();

        expenseddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
    }





   
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("MaterialSite.aspx?ID=" + nm);
    }


    protected void btnaddrec_Click(object sender, EventArgs e)
    {
        Response.Redirect("Add_receipt%20.aspx?ID=" + nm);
    }

    protected void btnaddex_Click(object sender, EventArgs e)
    {
        Response.Redirect("Add_expense.aspx");
    }


    private void BindGridMaterial()
    {
        string query = "SELECT * FROM expensemst WHERE Sitename = @sitename ";

        
       
        if (!string.IsNullOrEmpty(partyddl.SelectedValue) && partyddl.SelectedValue != "0")
        {
            query += " and PartyNm = @PartyName";
        }
        if (!string.IsNullOrEmpty(workddl.SelectedValue) && workddl.SelectedValue != "0")
        {
            query += " and WorkCat = @WorkCategory";
        }
        if (!string.IsNullOrEmpty(payddl.SelectedValue) && payddl.SelectedValue != "0")
        {
            query += " and PayMode = @PayMode";
        }
        if (!string.IsNullOrEmpty(expenseddl.SelectedValue) && expenseddl.SelectedValue != "0")
        {
            query += " and ex_on = @ExpenseOn";
        }

        using (SqlConnection conn = new SqlConnection(strcon))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
               
            {
                cmd.Parameters.AddWithValue("@sitename", nm);
                if (!string.IsNullOrEmpty(partyddl.SelectedValue) && partyddl.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@PartyName", partyddl.SelectedValue);
                   
                }
                if (!string.IsNullOrEmpty(workddl.SelectedValue) && workddl.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@WorkCategory", workddl.SelectedValue);
                    
                }
                if (!string.IsNullOrEmpty(payddl.SelectedValue) && payddl.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@PayMode", payddl.SelectedValue);
                   
                }
                if (!string.IsNullOrEmpty(expenseddl.SelectedValue) && expenseddl.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@ExpenseOn", expenseddl.SelectedValue);
                    
                }

                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    GridMaterial.DataSource = dt;
                    GridMaterial.DataBind();
                }
            }
        }
    }

    protected void btnapply_Click(object sender, EventArgs e)
    {
        BindGridMaterial();

    }
    protected void partyddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridMaterial();
    }

    protected void workddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridMaterial();
    }

    protected void payddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridMaterial();
    }
    protected void expenseddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridMaterial();
 
    }
    protected string GetRowStyle(object amtInObj, object amtOutObj)
    {
        decimal amtIn = Convert.ToDecimal(amtInObj);
        decimal amtOut = Convert.ToDecimal(amtOutObj);

        if (amtIn > 0 && amtOut > 0)
        {
            return "background-color: grey;";
        }
        else if (amtIn > 0)
        {
            return "background-color: rgb(0,255,0,0.3);";
        }
        else if (amtOut > 0)
        {
            return "background-color: rgb(255,0,0,0.3);";
        }
        else
        {
            return "background-color: transparent;";
        }
    }
}





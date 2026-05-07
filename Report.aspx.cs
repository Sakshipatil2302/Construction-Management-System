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
public partial class Report : System.Web.UI.Page
{
    static string nm;
    static string a;
    

    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!IsPostBack)
        {
            gridbind();
            databind();
            workbind();
            sitebind();
            string captionText = captions();
           
             Label captionLabel = (Label)GridMaterial.FindControl("CaptionLabel");
        if (captionLabel != null)
        {
            captionLabel.Text = captionText;
        }
        }
        
    }

    private string captions()
    {
        List<string> conditions = new List<string>();

        // Check date range
        DateTime startDate = DateTime.MinValue;
        DateTime endDate = DateTime.MinValue;
        bool dates = DateTime.TryParse(TextBox1.Text, out startDate) && DateTime.TryParse(TextBox2.Text, out endDate);
        if (dates)
        {
            conditions.Add(string.Format("Date: {0:dd/MM/yyyy}        To: {1:dd/MM/yyyy}", startDate, endDate));
        }

        if (!string.IsNullOrEmpty(Siteddl.SelectedValue) && Siteddl.SelectedValue != "0")
        {
            conditions.Add(string.Format("Site: {0}", Siteddl.SelectedItem.Text));
        }

        if (!string.IsNullOrEmpty(partyddl.SelectedValue) && partyddl.SelectedValue != "0")
        {
            conditions.Add(string.Format("Party: {0}", partyddl.SelectedItem.Text));
        }

        if (!string.IsNullOrEmpty(workddl.SelectedValue) && workddl.SelectedValue != "0")
        {
            conditions.Add(string.Format("Work Category: {0}", workddl.SelectedItem.Text));
        }

        if (conditions.Count == 0)
        {
            return "General Report";
        }

        return "Report OF " + string.Join(", ", conditions);
    }



    private void gridbind()
    {

        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select *  from expensemst ", conn);
       // cmd.Parameters.AddWithValue("@sitename", nm);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);

        GridMaterial.DataSource = ds;
        GridMaterial.DataBind();

    }


    private void sitebind()
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd1 = new SqlCommand("select distinct Sitename from expensemst", conn);

        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        DataSet ds1 = new DataSet();
        da1.Fill(ds1);

        Siteddl.DataSource = ds1;
        Siteddl.DataTextField = "Sitename";
        Siteddl.DataValueField = "Sitename";
        Siteddl.DataBind();

          Siteddl.Items.Insert(0, new System.Web.UI.WebControls.ListItem("--Select--", "0"));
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

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        BindGridMaterial();
        string captionText = captions();

        // Set the caption text
        Label captionLabel = (Label)GridMaterial.FindControl("CaptionLabel");
        if (captionLabel != null)
        {
            captionLabel.Text = captionText;
        }
    }
    private void BindGridMaterial()
    {
        string query = "SELECT * FROM expensemst";
         bool hasCondition = false;

         DateTime startDate = DateTime.MinValue;
         DateTime endDate = DateTime.MinValue;
         bool dates = DateTime.TryParse(TextBox1.Text, out startDate) && DateTime.TryParse(TextBox2.Text, out endDate);
         

         if (dates)
         {
             query += " WHERE paydate BETWEEN @StartDate AND @EndDate";
             hasCondition = true;
         }

         if (!string.IsNullOrEmpty(Siteddl.SelectedValue) && Siteddl.SelectedValue != "0")
         {
             // query += " and Sitename = @Sitename";
             if (!hasCondition)
             {
                 query += " WHERE Sitename = @Sitename";
                 hasCondition = true;
             }
             else
             {
                 query += " AND Sitename = @Sitename";
             }
         }

         if (!string.IsNullOrEmpty(partyddl.SelectedValue) && partyddl.SelectedValue != "0")
         {
             // query += " and PartyNm = @PartyName";
             if (!hasCondition)
             {
                 query += " WHERE PartyNm = @PartyName";
                 hasCondition = true;
             }
             else
             {
                 query += " AND PartyNm = @PartyName";
             }
         }
        
        if (!string.IsNullOrEmpty(workddl.SelectedValue) && workddl.SelectedValue != "0")
        {
            //query += " and WorkCat = @WorkCategory";
            if (!hasCondition)
            {
                query += " WHERE WorkCat = @WorkCategory";
                hasCondition = true;
            }
            else
            {
                query += " AND WorkCat = @WorkCategory";
            }
        }
        

        using (SqlConnection conn = new SqlConnection(strcon))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {

                if (dates)
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                }
               // cmd.Parameters.AddWithValue("@sitename", nm);
                if (!string.IsNullOrEmpty(Siteddl.SelectedValue) && Siteddl.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@Sitename", Siteddl.SelectedValue);

                }
                if (!string.IsNullOrEmpty(partyddl.SelectedValue) && partyddl.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@PartyName", partyddl.SelectedValue);

                }
                if (!string.IsNullOrEmpty(workddl.SelectedValue) && workddl.SelectedValue != "0")
                {
                    cmd.Parameters.AddWithValue("@WorkCategory", workddl.SelectedValue);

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
        string captionText = captions();

        // Set the caption text
        Label captionLabel = (Label)GridMaterial.FindControl("CaptionLabel");
        if (captionLabel != null)
        {
            captionLabel.Text = captionText;
        }
    }

    protected void workddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridMaterial();
        string captionText = captions();

        // Set the caption text
        Label captionLabel = (Label)GridMaterial.FindControl("CaptionLabel");
        if (captionLabel != null)
        {
            captionLabel.Text = captionText;
        }
    }

    protected void payddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridMaterial();
        string captionText = captions();

        // Set the caption text
        Label captionLabel = (Label)GridMaterial.FindControl("CaptionLabel");
        if (captionLabel != null)
        {
            captionLabel.Text = captionText;
        }


    }

    protected void siteddl_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindGridMaterial();
        string captionText = captions();

        // Set the caption text
        Label captionLabel = (Label)GridMaterial.FindControl("CaptionLabel");
        if (captionLabel != null)
        {
            captionLabel.Text = captionText;
        }
    }
    
 

    protected void btn_report_Click(object sender, EventArgs e)
    {
        Response.ContentType = "application/pdf";
        //Response.AddHeader("content-disposition", "attachment;filename=" +" lbl_q_no.Text" + ".pdf");
        Response.AddHeader("content-disposition", "attachment;filename= Report.pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        Quotation_Panel.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        // Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 0.0f, 0.0f);
        Document pdfDoc = new Document(PageSize.A4.Rotate(), 10f, 10f, 0.0f, 0.0f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
        Response.End();


    }
}
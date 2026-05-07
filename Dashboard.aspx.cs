using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Dashboard : System.Web.UI.Page
{
    string strcon = ConfigurationManager.ConnectionStrings["ConstructionConnectionString"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
      
        bindsite();
        bindlabour();
        bindvendor();


        
      
      
      
    }

    private void bindsite()
    {
      
            SqlConnection conn = new SqlConnection(strcon);
       
        
            SqlCommand cmd = new SqlCommand("select count(site_id) from sitemst", conn);
            try
            {
                conn.Open();
                int i = Convert.ToInt32(cmd.ExecuteScalar());
                lbltotlitems.Text = i.ToString();

            }
            catch (Exception ex)
            {
                panel_index_warning.Visible = true;
                lbl_indexwarning.Text = "Something went wrong. Please try after sometime later</br> Contact you developer for this problem" + ex.Message;
            }
        }
    
   private void bindvendor()
   {

       
          SqlConnection conn = new SqlConnection(strcon);

          SqlCommand cmd = new SqlCommand("select count(vendorid) from vendormst", conn);
          try
          {
              conn.Open();
              int i = Convert.ToInt32(cmd.ExecuteScalar());
              lblvendor.Text = i.ToString();

          }
          catch (Exception ex)
          {
              panel_index_warning.Visible = true;
              lbl_indexwarning.Text = "" + ex.Message;
          }
   }


   private void bindlabour()
   {

       SqlConnection conn = new SqlConnection(strcon);

       SqlCommand cmd = new SqlCommand("select count(id_lb) from Labourmst", conn);
       try
       {
           conn.Open();
           int i = Convert.ToInt32(cmd.ExecuteScalar());
           lbllbr.Text = i.ToString();

       }
       catch (Exception ex)
       {
           panel_index_warning.Visible = true;
           lbl_indexwarning.Text = "Something went wrong. Please try after sometime later</br> Contact you developer for this problem" + ex.Message;
       }
   }
    
 
  

    protected void lnkcust_Click(object sender, EventArgs e)
    {
       
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("ViewSite.aspx");
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Response.Redirect("ViewVendor.aspx");

    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        Response.Redirect("ViewLabour.aspx");

    }
}
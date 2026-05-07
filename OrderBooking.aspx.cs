using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using AjaxControlToolkit;
using System.Configuration;

public partial class ruang_admin_OrderBooking : System.Web.UI.Page
{
    string strcon = ConfigurationManager.ConnectionStrings["PolymorsConnectionString"].ConnectionString;
  
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

            TXTID.Visible = false;
            txtlen.Visible = false;
            TXTOD.Visible = false;
            txtthk.Visible = false;
            txtweight.Visible = false;
            pnlbooked.Visible = false;
            binditem();
            getApllicationNo();
       
            txtbookdt.Text = DateTime.Now.ToShortDateString();
            }
            }
    [System.Web.Script.Services.ScriptMethod()]
    [System.Web.Services.WebMethod]
    public static List<string> SearchUser(string prefixText)
    {
       
        SqlDataAdapter da;
        DataTable dt;
        DataTable Result = new DataTable();
        string str = "select comp_nm from New_Customer where comp_nm like '" + prefixText + "%' ";

        string strcon = ConfigurationManager.ConnectionStrings["PolymorsConnectionString"].ConnectionString;

      SqlConnection conn=  new SqlConnection(strcon);
        da = new SqlDataAdapter(str, strcon);
        dt = new DataTable();
        da.Fill(dt);
        List<string> Output = new List<string>();
        for (int i = 0; i < dt.Rows.Count; i++)
            Output.Add(dt.Rows[i][0].ToString());

        conn.Close();
        return Output;
    }

    
    void Binddata()
    {

        SqlConnection conn = new SqlConnection(strcon);
       
        SqlCommand cmds = new SqlCommand("select * from ordermst where customerno=@custcode", conn);
        cmds.Parameters.AddWithValue("@custcode", txtcno.Text);
        conn.Open();
        GridView1.DataSource = cmds.ExecuteReader();
        GridView1.DataBind();
        calculateSum();
        conn.Close();
       }
    
    void binditem()
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("select itemid,itemname from additemmst", conn);
        conn.Open();
        ddlitem.DataSource = cmd.ExecuteReader();
        ddlitem.DataTextField = "itemname";
        ddlitem.DataValueField = "itemid";
        ddlitem.DataBind();
        conn.Close();
        ddlitem.Items.Insert(0, new ListItem("--Select Item--"));
           }
   
        private void getApllicationNo()
        {
         SqlConnection conn = new SqlConnection(strcon);
        String myquery = "select orderid from ordermst";
        SqlCommand cmd = new SqlCommand();
        cmd.CommandText = myquery;
        cmd.Connection = conn;
        SqlDataAdapter da = new SqlDataAdapter();
        da.SelectCommand = cmd;
        DataSet ds = new DataSet();
        da.Fill(ds);
        conn.Close();
        if (ds.Tables[0].Rows.Count < 1)
        {
           txtorderid.Text = "1001";

        }
        else
        {
            String myquery1 = "select orderid from ordermst";
            SqlCommand cmd1 = new SqlCommand();
            cmd1.CommandText = myquery1;
            cmd1.Connection = conn;
            SqlDataAdapter da1 = new SqlDataAdapter();
            da1.SelectCommand = cmd1;
            DataSet ds1 = new DataSet();
            da1.Fill(ds1);
            conn.Close();
            int maxsno = 1001;

            foreach (DataRow dr in ds.Tables[0].Rows)
            {

                var sno = dr["orderid"].ToString();

                maxsno = maxsno + 1;

               txtorderid.Text = maxsno.ToString();



            }
        }
    }
    void spcorder()
    {
        SqlConnection conn = new SqlConnection(strcon);
       
        SqlCommand cmd = new SqlCommand("select * from ordermst where customerno=@custno", conn);
        cmd.Parameters.AddWithValue("@custno", txtcno.Text);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
        GridView1.DataSource = ds;
        GridView1.DataBind();
        

    }
    void bindcust()
    {
        SqlConnection conn = new SqlConnection(strcon);
        SqlCommand cmd = new SqlCommand("select * from  New_Customer", conn);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        da.Fill(ds);
           }
    private void calculateSum()
    {
        decimal grandtotal = 0;
        decimal grandquan = 0;

        foreach (GridViewRow row in GridView1.Rows)
        {

            grandtotal = grandtotal + Convert.ToDecimal(row.Cells[10].Text); //Where Cells is the column. Just changed the index of cells

            grandquan = grandquan + Convert.ToDecimal(row.Cells[7].Text); //Where Cells is the column. Just changed the index of cells


        }
        GridView1.FooterRow.Cells[8].Text = "Grand Total";
        GridView1.FooterRow.Cells[10].Text = grandtotal.ToString();
        GridView1.FooterRow.Cells[7].Text = grandquan.ToString();
       lblsubtot.Text = grandtotal.ToString();
        hdnquantity.Value = grandquan.ToString();

        decimal OriginalCost = Convert.ToDecimal(grandtotal.ToString());
        decimal a = 18;
  

        decimal GSTAmount = (OriginalCost + (OriginalCost * a) / 100);
        txttotbook.Text = GSTAmount.ToString();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        pnlbooked.Visible = true;
        if (ddlitem.SelectedIndex == 0)
        {
            ScriptManager.RegisterClientScriptBlock(btnadd, this.GetType(), "alert", "<script>alert('Please Select Item')</script>", false);
            return;
        }
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("insert into ordermst (orderid,pono,customernm,customerno,orderitem,ID,OD,LENGTH,THK,WEIGHT,itemrate,ratetotal,orderdate,grade,qty,Discount,status,ordst)values(@orderid,@pono,@customernm,@custno,@orderitem,@ID,@OD,@LENGTH,@THK,@WEIGHT,@itemrate,@ratetot,@orderdt,@grd,@qty,@Discount,@status,@ordst)", conn);

        cmd.Parameters.AddWithValue("@orderid", txtorderid.Text);
        cmd.Parameters.AddWithValue("@pono", txtopno.Text);
        cmd.Parameters.AddWithValue("@custno", txtcno.Text);
        cmd.Parameters.AddWithValue("@customernm", txtcustnm.Text);
        
        cmd.Parameters.AddWithValue("@orderitem", ddlitem.SelectedItem.Text);
         cmd.Parameters.AddWithValue("@ID", TXTID.Text);
        cmd.Parameters.AddWithValue("@OD", TXTOD.Text);
        cmd.Parameters.AddWithValue("@LENGTH", txtlen.Text);
        cmd.Parameters.AddWithValue("@THK", txtthk.Text);
        cmd.Parameters.AddWithValue("@WEIGHT", txtweight.Text);
        cmd.Parameters.AddWithValue("@itemrate", txtrate.Text);
        cmd.Parameters.AddWithValue("@ratetot", txttot.Text);
        cmd.Parameters.AddWithValue("@orderdt", txtbookdt.Text);
        cmd.Parameters.AddWithValue("@grd", txtgrd.Text);
        cmd.Parameters.AddWithValue("@qty", txtqun.Text);
        cmd.Parameters.AddWithValue("@Discount", txtdis.Text);
        cmd.Parameters.AddWithValue("@status", "pending");
        cmd.Parameters.AddWithValue("@ordst", "Loading..");
        conn.Open();
        cmd.ExecuteNonQuery();
        conn.Close();
        Binddata();
        
        Response.Write("<script>alert('Order Item Add...')</script>");
        clear();
 }

    void clear()
    {
        //getApllicationNo();
        txtgrd.Text = "";
        txtqun.Text = "";
        txtrate.Text = "";
        TXTID.Visible = false;
        txtlen.Visible = false;
        TXTOD.Visible = false;
        txtthk.Visible = false;
        txtweight.Visible = false;
        txttot.Text = "";
        ddlitem.SelectedIndex = 0;
     }

    protected void txtcustnm_TextChanged(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection(strcon);

        SqlCommand cmd = new SqlCommand("select *  from  New_Customer where comp_nm=@comp_nm", conn);

        cmd.Parameters.AddWithValue("@comp_nm", txtcustnm.Text);
        conn.Open();

        SqlDataReader dr = cmd.ExecuteReader();

        if (dr.Read())
        {
            txtcno.Text = dr["custcode"].ToString();
         }

        conn.Close();

    }

 protected void ddlitem_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (ddlitem.SelectedItem.Text == "PTFE bush")
        {
            TXTOD.Visible = true;
            TXTID.Visible = true;
            txtlen.Visible = true;
            txtthk.Visible = false;
            txtweight.Visible = false;
        }
        else if (ddlitem.SelectedItem.Text == "PTFE Rod")
        {
            TXTOD.Visible = true;
            txtlen.Visible = true;
            TXTID.Visible = false;
            txtthk.Visible = false;
            txtweight.Visible = false;
        }
        else if (ddlitem.SelectedItem.Text == "PTFE Molded sheel")
        {
            txtweight.Visible = true;
            txtlen.Visible = true;
            txtthk.Visible = true;
            TXTID.Visible = false;
            TXTOD.Visible = false;
        }
        else if (ddlitem.SelectedItem.Text == "PTFE Skivel sheel")
        {
            txtweight.Visible = true;
            txtthk.Visible = true;
            txtlen.Visible = false;
            TXTID.Visible = false;
            TXTOD.Visible = false;
        }
        else if (ddlitem.SelectedItem.Text == "PTFE Gaskets")
        {
            TXTOD.Visible = true;
            TXTID.Visible = true;
            txtthk.Visible = true;
            txtweight.Visible = false;
            txtlen.Visible = false;

        }
        else if (ddlitem.SelectedItem.Text == "PTFE Envelops")
        {
            TXTOD.Visible = true;
            TXTID.Visible = true;
            txtthk.Visible = true;
            txtweight.Visible = false;
            txtlen.Visible = false;

        }
        else if (ddlitem.SelectedItem.Text == "PTFE Ring")
        {
            TXTOD.Visible = true;
            TXTID.Visible = true;
            txtthk.Visible = true;
            txtweight.Visible = false;
            txtlen.Visible = false;

        }
        else if (ddlitem.SelectedItem.Text == "PTFE-O-Ring")
        {
            TXTOD.Visible = true;
            TXTID.Visible = true;
            txtthk.Visible = true;
            txtweight.Visible = false;
            txtlen.Visible = false;

        }
        else if (ddlitem.SelectedItem.Text == "PTFE Square Block")
        {
            txtlen.Visible = true;
            txtweight.Visible = true;
            txtthk.Visible = true;
            TXTOD.Visible = false;
            TXTID.Visible = false;
        }
        else if (ddlitem.SelectedItem.Text == "PTFE Circle")
        {
            TXTOD.Visible = true;
            TXTID.Visible = true;
            txtthk.Visible = true;

            txtweight.Visible = false;
            txtlen.Visible = false;
        }
    }

    protected void txtdiscount_TextChanged(object sender, EventArgs e)
    {


    }

    protected void btnapply_Click(object sender, EventArgs e)
    {
        

    }
    protected void txtrate_TextChanged(object sender, EventArgs e)
    {



        int quan = int.Parse(txtqun.Text);
        int rt = int.Parse(txtrate.Text);

        int totort = int.Parse(txtrate.Text) * int.Parse(txtqun.Text);

        txttot.Text = Convert.ToString(totort);

    }
    protected void btnbooking_Click(object sender, EventArgs e)
    {
            SqlConnection conn = new SqlConnection(strcon);
       
            SqlCommand cmd2 = new SqlCommand("update ordermst set orderid=@orderid, Fright=@fright,Mode_of_transport=@mode_of_transport,ordst=@ords,subtotal=@subtotal where customerno=@customerno and ordst=@ordst", conn);
            cmd2.Parameters.AddWithValue("@orderid", txtorderid.Text);
            cmd2.Parameters.AddWithValue("@fright", txtfright.Text);
            cmd2.Parameters.AddWithValue("@mode_of_transport", txttrasnport.Text);
            cmd2.Parameters.AddWithValue("@subtotal", lblsubtot.Text);
            cmd2.Parameters.AddWithValue("@customerno", txtcno.Text);
            cmd2.Parameters.AddWithValue("@ords", "Pending..");
            cmd2.Parameters.AddWithValue("@ordst", "Loading..");
            SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
            DataSet ds2 = new DataSet();
            da2.Fill(ds2);
            spcorder();

            Response.Write("<script>alert('Order Booking Successfully...')</script>");

            Response.Redirect("OrderDetails.aspx");
        }
    
   

    protected void lnkapply_Click(object sender, EventArgs e)
    {
        float a, b, c, d, z;

        a = float.Parse(txtdis.Text);
        b = float.Parse(txttot.Text);

        c = b * a / 100;

      

        d = b - c;
        txttot.Text = Convert.ToString(d);

        //decimal OriginalCost = Convert.ToDecimal(lblsubtot.Text);
        //decimal GST = 18;


        //decimal GSTAmount = (OriginalCost + (OriginalCost * GST) / 100);
        //txttotbook.Text = GSTAmount.ToString();
    }
}   

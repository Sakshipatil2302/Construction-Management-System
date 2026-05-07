<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Add_expense.aspx.cs" Inherits="Add_expense" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
    #disinline{
        width:100%;
        display: flex; 
        align-items: center;
    }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
  <div class="row justify-content-center">

    <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5"> 
          <div class="card-body p-0">
            <div class="row">
              <div class="col-lg-12">
                <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4">Add Expense</h1>
                  </div>
                  <div>   
                     
                 <%-- <div class="form-group">
                      <label>Customer Register ID:</label>
                       
    <asp:Label ID="LBL_ApplicationNo" runat="server" Font-Bold="true" class="form-control"></asp:Label>
                    </div>  --%>            
                      
                       <div class="form-group">
                      <label>Site Name</label>
                           <asp:DropDownList ID="ddlsitename" Class="form-control" runat="server"></asp:DropDownList>
                    </div>
                       
                     <div class="form-group">
                      <label> Party Name</label>
                       <asp:TextBox ID="txtparty" runat="server" class="form-control" type="text" ></asp:TextBox>
                    </div>



                    <%--   <div class="form-group">
                      <label>Material Name</label>
                        <asp:TextBox ID="txtmaterial" runat="server" class="form-control" placeholder="Enter Material Name"></asp:TextBox>
                       </div>--%>


<form>
  <div class="row">
       <label>Amount</label>
    <div class="col">
       <asp:TextBox ID="txtamt" runat="server" class="form-control" type="text" ></asp:TextBox>
    </div>

       <label>Payment Mode</label>
    <div class="col">
        <asp:DropDownList ID="ddlpay" runat="server" Class="form-control" >
            <asp:ListItem>CASH</asp:ListItem>
            <asp:ListItem>UPI</asp:ListItem>
            <asp:ListItem>CHEQUE</asp:ListItem>
            <asp:ListItem></asp:ListItem>
        </asp:DropDownList>
    </div>
  </div>
</form>


                    <div class="form-group">
                      <label>Date</label>
                        <asp:TextBox ID="txtdate" runat="server" class="form-control" type="date" ></asp:TextBox>
                    </div>

                       <div class="form-group" id="disinline">
                      <label style="width:20%;"> Work Category</label>
                          
                        <asp:TextBox ID="txtcat" runat="server"  placeholder="Search Here" class="form-control" style="width:50%;"></asp:TextBox> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                 <asp:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="txtitemnm_AutoCompleteExtender"  runat="server" DelimiterCharacters="" ServiceMethod="Searchcity" CompletionInterval="50" MinimumPrefixLength="1" CompletionSetCount="5" TargetControlID="txtcat" >
                    </asp:AutoCompleteExtender>
                            <asp:Button ID="btncat" runat="server" Text="Add Category" CssClass="btn btn-primary" OnClick="btncat_Click" />

                    </div>
                    
                <div class="form-group">
                      <label> expense On </label>
                       <asp:DropDownList ID="ddlexon" Class="form-control" runat="server">
                           <asp:ListItem>Material</asp:ListItem>
                           <asp:ListItem>Labour</asp:ListItem>
                           <asp:ListItem>material + labour</asp:ListItem>
                           <asp:ListItem>Machinery &amp; Equip</asp:ListItem>
                           <asp:ListItem>Service</asp:ListItem>
                           <asp:ListItem>M + L Subcontract</asp:ListItem>
                           <asp:ListItem></asp:ListItem>
                      </asp:DropDownList>
                    </div>
                    
                    <div class="form-group">
                      <label>Description </label>
                        <asp:TextBox ID="txtmaterial" runat="server" class="form-control" placeholder="Enter Description"></asp:TextBox>

                       </div>

                       <div class="form-group">
                      <label>labour</label>
                        <asp:TextBox ID="txtlabour" runat="server" class="form-control" type="text" ></asp:TextBox>
                    </div>
                  
                      
                   
                   
                    
                   
                    <hr>
                   <div class="form-group">
            <asp:Button ID="Button1" runat="server" class="btn btn-primary btn-block" OnClick="Button1_Click" Text="Add Expense" 
                           />

                   

             
             <asp:Label ID="lblerror" runat="server"></asp:Label>
                    </div>
                      <div class="form-group">
                    <%--     <asp:Button ID="btnupdate" runat="server" class="btn btn-primary btn-block" OnClick="btnupdate_Click" Text="Update" 
/>--%>
                      </div>
                  </div>
                  <hr>
                 
                  <div class="text-center">
                      <div class="table table-hover table-bordered table-responsive">
                                  <div class="text-center">
                    
                                     
                

                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
   </div>




</asp:Content>


<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="party.aspx.cs" Inherits="party" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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
                    <h1 class="h4 text-gray-900 mb-4">Party Details</h1>
                  </div>
                  <div>   
                     
                 <%-- <div class="form-group">
                      <label>Customer Register ID:</label>
                       
    <asp:Label ID="LBL_ApplicationNo" runat="server" Font-Bold="true" class="form-control"></asp:Label>
                    </div>  --%>      
                      
                      <div class="form-group">
                      <label>Party Id</label>
                         <asp:TextBox ID="txtid" runat="server" class="form-control" placeholder="Party ID"></asp:TextBox>
                    </div>       
                      <div class="form-group">
                      <label>Site Name</label>
                         <asp:TextBox ID="txtsite" runat="server" class="form-control" placeholder="Site Name"></asp:TextBox>
                    </div>

                     <div class="form-group">
                      <label> Party Name</label>
                      <asp:TextBox ID="txtparty" runat="server" class="form-control" placeholder="Party Name"></asp:TextBox>
                    </div>




<form>
  <div class="row">
       <label>Amount In</label>
    <div class="col">
      <asp:TextBox ID="Txtamt" runat="server" class="form-control" placeholder="add Amount"></asp:TextBox>
    </div>

       <label>Payment Mode</label>
    <div class="col">
        <asp:TextBox ID="txtpay" runat="server" class="form-control" placeholder="Payment Mode"></asp:TextBox>
    </div>
  </div>
</form>
                       <div class="form-group">
                      <label>Amount Out</label>
                        <asp:TextBox ID="txtout" runat="server" class="form-control" type="text" ></asp:TextBox>
                    </div>

                      <div class="form-group">
                      <label>Work Category</label>
                           <asp:TextBox ID="txtwork" runat="server" class="form-control" placeholder="Work Category"></asp:TextBox>
                    </div>
                    

                        <div class="form-group">
                      <label>Date</label>
                     <asp:TextBox ID="txtdate" runat="server" class="form-control"></asp:TextBox>  
                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtdate">
    </asp:CalendarExtender> 
                    </div>
                    
                    <div class="form-group">
                      <label>Description </label>
                        <asp:TextBox ID="txtdescrip" runat="server" class="form-control" placeholder="Enter Description"></asp:TextBox>
                       </div>
                  
                   
                         
                <div class="col-lg-6">
               <asp:Button ID="btnupdate" runat="server" Text="Update"  OnClick="btnupdate_Click"  CssClass="btn btn-primary" />
              <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" CssClass="btn btn-primary" />
             </div>

                    
             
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
   
    

</asp:Content>


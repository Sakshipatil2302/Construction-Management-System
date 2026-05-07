<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Vendor.aspx.cs" Inherits="Vendor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container-login">
    <div class="row justify-content-center">
      <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5">
          <div class="card-body p-0">
            <div class="row">
              <div class="col-lg-12">
                <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4">Vendor</h1>
                  </div>
                  <div>   
                     
                 <%-- <div class="form-group">
                      <label>Customer Register ID:</label>
                       
    <asp:Label ID="LBL_ApplicationNo" runat="server" Font-Bold="true" class="form-control"></asp:Label>
                    </div>  --%>             
                        <div class="form-group">
  <label>Vendor Name</label>
    <asp:TextBox ID="txtvendor" runat="server" class="form-control" placeholder="Enter Vendor Name"></asp:TextBox>
                         <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red"  ControlToValidate="txtvendor" runat="server" ErrorMessage="*"  SetFocusOnError="True"></asp:RequiredFieldValidator>

</div>
                      <div class="form-group">
                      <label>Site Name</label>
                       <asp:DropDownList ID="sitename" Class="form-control" AutoPostBack="true" OnSelectedIndexChanged="sitename_SelectedIndexChanged" runat="server"></asp:DropDownList>
                    </div>

                        <div class="form-group">
  <label>Material Name</label>
   <asp:TextBox ID="TxtDesc" runat="server" class="form-control" placeholder="Enter Description"></asp:TextBox>
   
</div>
              
                        <div class="form-group">
                      <label>Date</label>
                        <asp:TextBox ID="txtdate" runat="server" class="form-control" TextMode="Date" autocomplete="off"></asp:TextBox>

                          
                    </div>

                       <div class="form-group">
                      <label> Work Category</label>
                       <asp:DropDownList ID="ddlwork" Class="form-control" runat="server">
                           </asp:DropDownList>
                    </div>
                      <div class="form-group">
                           <label>Payment Mode</label>
        <asp:DropDownList ID="ddlpay" runat="server" Class="form-control" >
            <asp:ListItem>CASH</asp:ListItem>
            <asp:ListItem>UPI</asp:ListItem>
            <asp:ListItem>CHEQUE</asp:ListItem>
            <asp:ListItem></asp:ListItem>
        </asp:DropDownList>
    </div>
        
                     <div class="form-group">
                      <label>Amount</label>
                        <asp:TextBox ID="txtamount" runat="server" class="form-control" placeholder="Enter Amount"></asp:TextBox>
                  </div>   
                   
                    <hr>
                   <div class="form-group">
             <asp:Button ID="butsub" runat="server" class="btn btn-primary btn-block" OnClick="butsub_Click" Text="Submit" 
                           />

                    </div>

             <asp:Label ID="lblerror" runat="server"></asp:Label>
                   
                  
                  <hr>
                 
                  <div class="text-center">
                     


                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  
</asp:Content>


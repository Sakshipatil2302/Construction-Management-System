<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Materialsite.aspx.cs" Inherits="Materialsite" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container-login">
    <div class="row justify-content-center">
      <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5">
          <div class="card-body p-0">
            <div class="row">
              <div class="col-lg-12">
                <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4">Material Site</h1>
                  </div>
                  <div>   
                     
                 <%-- <div class="form-group">
                      <label>Customer Register ID:</label>
                       
    <asp:Label ID="LBL_ApplicationNo" runat="server" Font-Bold="true" class="form-control"></asp:Label>
                    </div>  --%>             
                     <div class="form-group">
                      <label> Party Name</label>
                       <asp:DropDownList ID="ddlsitename" Class="form-control" runat="server"></asp:DropDownList>
                    </div>
                       <div class="form-group">
                      <label>Material Name</label>
                        <asp:TextBox ID="txtmaterial" runat="server" class="form-control" placeholder="Enter Material Name"></asp:TextBox>

                       </div>
                     <div class="form-group">
                      <label>Rate</label>
                        <asp:TextBox ID="txtrate" runat="server" class="form-control" placeholder="Enter Rate" ></asp:TextBox>

                     </div>

                        <div class="form-group">
                      <label>Date</label>
                        <asp:TextBox ID="txtdate" runat="server" class="form-control" type="date" ></asp:TextBox>
                    </div>


                    
               
                    
                  
                   
                   
                    
                   
                    <hr>
                   <div class="form-group">
             <asp:Button ID="Button1" runat="server" class="btn btn-primary btn-block" OnClick="Button1_Click" Text="Register" 
                           />

                   

             
             <asp:Label ID="lblerror" runat="server"></asp:Label>
                    </div>
                      <div class="form-group">
                         <asp:Button ID="btnupdate" runat="server" class="btn btn-primary btn-block" OnClick="btnupdate_Click" Text="Update" 
/>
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


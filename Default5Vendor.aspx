<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default5Vendor.aspx.cs" Inherits="Default5Vendor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row justify-content-center">

    <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5"> 
          <div class="card-body p-0">
            <div class="row">
     <div class="col-lg-12">

           <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4"> Vendor Details</h1>
                  </div>
           <div> 

             <div class="form-group">
                      <label>Vendor Id</label>
                         <asp:TextBox ID="txtid" runat="server" class="form-control" placeholder="Vendor ID"></asp:TextBox>
                    </div>  
         
               <div class="form-group">
                      <label>Vendor Name</label>
                         <asp:TextBox ID="txtname" runat="server" class="form-control" placeholder="Vendor Name"></asp:TextBox>
                    </div>

               <div class="form-group">
                      <label>Site Name</label>
                         <asp:TextBox ID="txtsite" runat="server" class="form-control" placeholder="Site Name"></asp:TextBox>
                    </div>

               <div class="form-group">
                      <label>Material Name</label>
                        <asp:TextBox ID="txtmaterial" runat="server" class="form-control" placeholder="Material Name"></asp:TextBox>
                       </div>

                <div class="form-group">
                      <label>Amount</label>
                        <div class="col">
                           <asp:TextBox ID="Txtamt" runat="server" class="form-control" placeholder="Amount"></asp:TextBox>
                        </div>

                   <div class="col-lg-6">
               <asp:Button ID="btnupdate" runat="server" Text="Update"  OnClick="btnupdate_Click"  CssClass="btn btn-primary" />
              <asp:Button ID="btndelete" runat="server" Text="Delete" OnClick="btndelete_Click" CssClass="btn btn-primary" />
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


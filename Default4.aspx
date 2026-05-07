<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default4.aspx.cs" Inherits="Default4" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <!--  <div class="container-login">
   <div class="col-lg-12">
       <center>
       <asp:Button ID="Button2" runat="server" Text="Add Labour" onclick="Button2_Click"  CssClass="btn btn-primary" />
        </center>
              <div class="card mb-4">
                <div class="card-header py-3 d-flex flex-row align-items-center justify-content-between">
                  <h6 class="m-0 font-weight-bold text-primary">Labour Details</h6>
                </div>
                  
                <div class="table-responsive p-3">
                <asp:ListView ID="GridViewLabour" runat="server" >
                                        <LayoutTemplate>
                  <table class="table align-items-center table-flush table-hover" id="dataTableHover">
                    <thead class="thead-light">
                      <tr>
                      <tr>
                       
                        <th>SITE NAME</th>
                        <th>Labour Name</th>
                        <th>Labour Payment</th>
                      </tr>
                        
                      </tr>
                    </thead>
                   
                    <tbody>
                     
                        <asp:PlaceHolder runat="server" ID="itemPlaceholder" />

                    </tbody>
                  </table>
                  </LayoutTemplate>
                 <ItemTemplate>
                  <tr>
                        
                        <td><span> <%#Eval("siteName")%></span></td>
                        <td><span> <%#Eval("labournm")%></span></td>
                        <td><span> <%#Eval("amt_out")%></span></td>
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
                </div>
              </div>
            </div>
    </div>  -->

    <div class="row justify-content-center">

    <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5"> 
          <div class="card-body p-0">
            <div class="row">
              <div class="col-lg-12">

                   
                <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4"> Labour Details</h1>
                  </div>
                  <div>   
                     
                      
                      <div class="form-group">
                      <label>Labour Id</label>
                         <asp:TextBox ID="txtid" runat="server" class="form-control" placeholder="Party ID"></asp:TextBox>
                    </div>       
                      <div class="form-group">
                      <label>Site Name</label>
                         <asp:TextBox ID="txtsite" runat="server" class="form-control" placeholder="Site Name"></asp:TextBox>
                    </div>

                     <div class="form-group">
                      <label> Labour Name</label>
                      <asp:TextBox ID="txtlabour" runat="server" class="form-control" placeholder="Party Name"></asp:TextBox>
                    </div>

                      
                      <div class="form-group">
                      <label>Work Category</label>
                           <asp:TextBox ID="txtwork" runat="server" class="form-control" placeholder="Work Category"></asp:TextBox>
                    </div>

                       <div class="form-group">
                      <label>Amount Out</label>
                        <asp:TextBox ID="txtout" runat="server" class="form-control" type="text" ></asp:TextBox>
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


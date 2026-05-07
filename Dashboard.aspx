<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

          <div class="d-sm-flex align-items-center justify-content-between mb-4">
            <h1 class="h3 mb-0 text-gray-800">Dashboard</h1>
            <ol class="breadcrumb">
              <li class="breadcrumb-item"><a href="Dashboard.aspx">Home</a></li>
              <li class="breadcrumb-item active" aria-current="page">Dashboard</li>
            </ol>
          </div>    
          <div class="row">
            
  <div class="col-4">
    <div class="card h-100">
   <div class="card-body">
       
                  <div class="row align-items-center">
                    <div class="col mr-2">
                     
                        <asp:Button ID="Button1" runat="server" Text="View Site" OnClick="Button1_Click" Cssclass="btn btn-primary btn-sm" />
                       
                      <div class="h5 mb-0 font-weight-bold text-gray-800">                      
    <asp:Label ID="lbltotlitems" runat="server" ></asp:Label>
                      </div>
                      
                    </div>
                    <div class="col-auto">
                      <i class="fas fa-calendar fa-2x text-primary"></i>
                    </div>
                  </div>
                </div></div>
                </div>
  <div class="col-4"> 
  <div class="card h-100">
                <div class="card-body">
                  <div class="row align-items-center">
                    <div class="col mr-2">
                     
                        <asp:Button ID="Button2" runat="server" Text="View Vendor" OnClick="Button2_Click" Cssclass="btn btn-primary btn-sm" />
                           
                      <div class="h5 mb-0 font-weight-bold text-gray-800">                      
    <asp:Label ID="lblvendor" runat="server" Text=""></asp:Label>
                      </div>
                      <%--<div class="mt-2 mb-0 text-muted text-xs">
                        <span class="text-success mr-2"><i class="fa fa-arrow-up"></i> 3.48%</span>
                        <span>Since last month</span>
                      </div>--%>
                    </div>
                    <div class="col-auto">
                      <i class="fas fa-calendar fa-2x text-primary"></i>
                    </div>
                  </div>
                </div>
              </div></div>
             
  <div class="col-4">
    <div class="card h-100">
   <div class="card-body">
                  <div class="row align-items-center">
                    <div class="col mr-2">
                    
                        <asp:Button ID="Button3" runat="server" Text="View Labour" OnClick="Button3_Click" Cssclass="btn btn-primary btn-sm" />
                        
                      <div class="h5 mb-0 font-weight-bold text-gray-800">                      
    <asp:Label ID="lbllbr"  runat="server" ></asp:Label>
                      </div>
                   
                    </div>
                    <div class="col-auto">
                      <i class="fas fa-calendar fa-2x text-primary"></i>
                    </div>
                  </div>
                </div></div>
                </div> <br />
               
                
</div>  
      <asp:Panel ID="panel_index_warning" runat="server" Visible="false">   
      <asp:Label ID="lbl_indexwarning" ForeColor="Red" runat="server" />  
                </asp:Panel>
        
            <div class="col-md-12">
        <div class="card">
           
        </div>
    </div>
              
</asp:Content>


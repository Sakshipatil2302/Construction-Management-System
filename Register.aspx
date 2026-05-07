<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="ruang_admin_Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">  
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css">  
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js">

 <script type="text/javascript">
     $(document).ready(function () {
         $('#show_password').hover(function show() {
             //Change the attribute to text  
             $('#txtPassword').attr('type', 'text');
             $('.icon').removeClass('fa fa-eye-slash').addClass('fa fa-eye');
         },
            function () {
                //Change the attribute back to password  
                $('#txtPassword').attr('type', 'password');
                $('.icon').removeClass('fa fa-eye').addClass('fa fa-eye-slash');
            });
         //CheckBox Show Password  
         $('#ShowPassword').click(function () {
             $('#Password').attr('type', $(this).is(':checked') ? 'text' : 'password');
         });
     });  
    </script>  

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <div class="container-login">
    <div class="row justify-content-center">
      <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5">
          <div class="card-body p-0">
            <div class="row">
              <div class="col-lg-12">
                <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4">New Register</h1>
                  </div>
                  <div>
         <asp:UpdatePanel ID="UpdatePanel1" runat="server">
       <ContentTemplate>
                      <div class="form-group">
                      <label>Select Position</label>
                     
         <asp:DropDownList ID="ddlposition" runat="server" class="form-control" required>
             <asp:ListItem Value="0">--Select Position--</asp:ListItem>
             <asp:ListItem Value="1">Admin</asp:ListItem>
             <asp:ListItem Value="2">MOULDING</asp:ListItem>
             <asp:ListItem Value="3">OVEN SHOP</asp:ListItem>
             <asp:ListItem Value="4">MACHINING SHOP</asp:ListItem>
             <asp:ListItem Value="5">STORE</asp:ListItem>
             <asp:ListItem Value="6">DISPLATCH</asp:ListItem>
             <asp:ListItem Value="7">BILLING</asp:ListItem>
         </asp:DropDownList>
                    </div>
                    </ContentTemplate>
                      </asp:UpdatePanel>
                    <div class="form-group">
                      <label>First Name</label>
                
                        <asp:TextBox ID="txtfnm" runat="server" class="form-control" placeholder="Enter First Name" required></asp:TextBox>
                    </div>
                    <div class="form-group">
                      <label>Last Name</label>
                     
                        <asp:TextBox ID="txtlnm" runat="server" class="form-control" placeholder="Enter Last Name" required></asp:TextBox>
                    </div>
                    <div class="form-group">
                      <label>Email</label>
                     
                        <asp:TextBox ID="txteid" runat="server" class="form-control" placeholder="Enter Email Address" required></asp:TextBox>
                    </div>
                      <div class="form-group">
                      <label>User Name</label>
                    
                        <asp:TextBox ID="txtunm" runat="server" class="form-control" placeholder="Enter User Name" required></asp:TextBox>
                    </div>
                    <div class="form-group">
                      <label>Password</label>
                   
                     <asp:TextBox ID="txtPassword" TextMode="Password" placeholder="Enter  Password" runat="server" CssClass="form-control"></asp:TextBox>  
                    
                             
                    </div>
                    <div class="form-group">
                      <label>Confirm Password</label>
                    
                        <asp:TextBox ID="txtcpass" runat="server" class="form-control" TextMode="Password" placeholder="Enter Repeat Password" required></asp:TextBox>
                   
                    </div>
                    
                    <hr>
                   <div class="form-group">
             <asp:Button ID="Button1" runat="server" class="btn btn-primary btn-block" Text="Register" OnClick="Button1_Click" />
                  
             <asp:Label ID="lblerror" runat="server"></asp:Label>
                    </div>
                  </div>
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
  </div>
</asp:Content>


<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Adminlog.aspx.cs" Inherits="Adminlog" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
	<title>Construction Log In</title>
	<meta charset="UTF-8">
	<meta name="viewport" content="width=device-width, initial-scale=1">
<!--===============================================================================================-->	
	<link rel="icon" type="image/png" href="emplog/images/icons/favicon.ico"/>
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="emplog/vendor/bootstrap/css/bootstrap.min.css">
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="emplog/fonts/font-awesome-4.7.0/css/font-awesome.min.css">
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="emplog/vendor/animate/animate.css">
<!--===============================================================================================-->	
	<link rel="stylesheet" type="text/css" href="emplog/vendor/css-hamburgers/hamburgers.min.css">
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="emplog/vendor/select2/select2.min.css">
<!--===============================================================================================-->
	<link rel="stylesheet" type="text/css" href="emplog/css/util.css">
	<link rel="stylesheet" type="text/css" href="emplog/css/main.css">
<!--===============================================================================================-->

    <style>
        @media screen and (max-width: 400px)
        {
            img
            {
                background-color: olive;
            }

           
            
        }
        #lbltit
        {
            background:linear-gradient(orange,red,pink)
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="limiter">
		<div class="container-login100">
			<div class="wrap-login100">
				<div class="login100-pic js-tilt" data-tilt>
					<%--<img src="logo.png"  alt="IMG">--%>
                    <asp:Label ID="lbltit"   Font-Bold="true" Font-Size="XX-Large" runat="server" Text="Construction"></asp:Label>
				</div>

				<div id="Form2" runat="server" class="login100-form validate-form">
					<span class="login100-form-title">
						Admin Login
					</span>

					<div class="wrap-input100 validate-input">
                        <asp:TextBox ID="txtname" class="input100" runat="server" placeholder="Admin Name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Admin Name" 
                                ControlToValidate="txtname" ForeColor="Red" SetFocusOnError="True" 
                                ValidationGroup="a">*</asp:RequiredFieldValidator>
						<%--<input class="input100" type="text" name="email" placeholder="Email">--%>
						<span class="focus-input100"></span>
						<span class="symbol-input100">
							<i class="fa fa-name" aria-hidden="true"></i>
						</span>
					</div>

					<div class="wrap-input100 validate-input" data-validate = "Password is required">
                     <asp:TextBox ID="txtpass" class="input100" runat="server" placeholder="Password" TextMode ="Password"></asp:TextBox>
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter Password" 
                                ControlToValidate="txtpass" ForeColor="Red" SetFocusOnError="True" 
                                ValidationGroup="a">*</asp:RequiredFieldValidator>
						<%--<input class="input100" type="password" name="pass" placeholder="Password">--%>
						<span class="focus-input100"></span>
						<span class="symbol-input100">
                            <i class="fa fa-name" aria-hidden="true"></i>
							<%--<i class="fa fa-lock" aria-hidden="true"></i>--%>
						</span>
					</div>
					
					<div class="container-login100-form-btn">
                        <asp:Button ID="Button1" runat="server" ValidationGroup="a" 
                            class="login100-form-btn" Text="Login" onclick="Button1_Click"/>
						
					</div>

					

					
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ForeColor="Red" 
                    ValidationGroup="a" ShowMessageBox="True" ShowSummary="False" />
				</div>
			</div>
		</div>
	</div>
	
	

	
<!--===============================================================================================-->	
	<script src="emplog/vendor/jquery/jquery-3.2.1.min.js"></script>
<!--===============================================================================================-->
	<script src="emplog/vendor/bootstrap/js/popper.js"></script>
	<script src="emplog/vendor/bootstrap/js/bootstrap.min.js"></script>
<!--===============================================================================================-->
	<script src="emplog/vendor/select2/select2.min.js"></script>
<!--===============================================================================================-->
	<script src="emplog/vendor/tilt/tilt.jquery.min.js"></script>
	<script >
	    $('.js-tilt').tilt({
	        scale: 1.1
	    })
	</script>
<!--===============================================================================================-->
	<script src="emplog/js/main.js"></script>

    </form>
</body>
</html>

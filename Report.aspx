<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="Report" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">


    

    <style>
        .demo {
             width:30%;
             float:right;
             
             padding-top:1.5rem;
          
        }
        .tests {
            display:inline-block;
            margin-bottom:0.5rem;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
      <div class="col-lg-12">
          
              <div class="col-lg-6">
               
                  
                  <asp:Button ID="btn_report" runat="server" Text="Download Report" OnClick="btn_report_Click"  CssClass="btn btn-primary"/><br>
             </div>
          
         
              <div class="card mb-4">
               
    <div class="table-responsive p-3">
       
        <table class="table align-items-center table-flush table-hover" id="dataTableHover">
            <thead class="thead-light">
               <tr>
                   <label>Site:</label>
                          <asp:DropDownList ID="Siteddl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="siteddl_SelectedIndexChanged" > 
                            </asp:DropDownList>&nbsp;&nbsp;
                       
                     <label>Party:</label>
                          <asp:DropDownList ID="partyddl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="partyddl_SelectedIndexChanged"> 
                          </asp:DropDownList> &nbsp; &nbsp;

                           <label>Work Category</label>
                          <asp:DropDownList ID="workddl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="workddl_SelectedIndexChanged">
                               <asp:ListItem Value="1">January</asp:ListItem>
                          </asp:DropDownList>&nbsp; &nbsp;
                          <label>From</label>
                  <asp:TextBox ID="TextBox1" runat="server" TextMode="Date"></asp:TextBox>&nbsp; &nbsp;
                   <label>To</label>
                  <asp:TextBox ID="TextBox2" runat="server" TextMode="Date"></asp:TextBox>
                                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
<!--    <asp:Button ID="Button1" runat="server" Text="Apply" OnClick="btnapply_Click" CssClass="btn btn-primary" />  -->
                  </tr>
             </thead>
       </table>

       

   </div>
   <asp:Panel ID="Quotation_Panel" runat="server" align="center" >
<div class="table-responsive p-3">
              
                <asp:ListView ID="GridMaterial" runat="server" >
                                        <LayoutTemplate>
                  <caption>
                    <asp:Label ID="CaptionLabel" runat="server" Text=""></asp:Label>
                </caption>
                  <table class="table align-items-center table-flush table-hover" id="dataTableHover">
                   
                       <thead class="thead-light">
                  
                          
                      <tr>
                         <th> Party Name</th>
                        <th>Work Category</th>
                        <th> IN</th>
                        <th>OUT</th>
                        <th>Description</th>
                        <th>Date</th>
                        
                      </tr>
                        
            
                    </thead>
                   
                    <tbody>
                     
                        <asp:PlaceHolder runat="server" ID="itemPlaceholder" />

                    </tbody>
                  </table>
                  </LayoutTemplate>
                 <ItemTemplate>
                  <tr>
                        
                         <td><span> <%#Eval("partynm")%></span></td>
                        <td><span> <%#Eval("workcat")%></span></td>
                        <td><span style="color:darkgreen;"> <%#Eval("amt_in")%></span></td>
                        <td><span style="color:red;"> <%#Eval("amt_out")%></span></td>
                        <td><span> <%#Eval("descrip")%></span> </td>
                      <td><span> <%#Eval("paydate", "{0: dd/MM/yyyy}")%></span></td>
                       
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
                </div>
             
       </asp:Panel>
       
        </div>
         </div>  



</asp:Content>


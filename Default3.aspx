<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default3.aspx.cs" Inherits="Default3" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>
        .demo {
             width:auto;
             float:right;
             display:inline-block;
             padding-top:1.5rem;
              overflow: auto;
          padding-right:0.5rem;
        }
        .tests {
            display:inline-block;
            margin-bottom:0.5rem;
        }
        tr label {
            max-width:50px;
        }


    </style>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
      <div class="col-lg-12">
          
              <div class="col-lg-6">
               <asp:Button ID="btnaddrec" runat="server" Text="Add Recipt"  OnClick="btnaddrec_Click"  CssClass="btn btn-primary" />
              <asp:Button ID="btnaddex" runat="server" Text="Add Expese"  OnClick="btnaddex_Click" CssClass="btn btn-primary" />
                  <br />


       
             </div>
          <div class="col-lg-6">
               
                <asp:ListView ID="GridView" runat="server" >
                                       
                 <ItemTemplate>
                  <tr>
                       
                        <td><span style="color:green;">IN : <%#Eval("INn")%></span>&nbsp;&nbsp;&nbsp;</td>
                        <td><span style="color:red;">OUT : <%#Eval("OUT")%>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td>BALANCE : <asp:Label ID="Label3" runat="server" Text='<%#Convert.ToInt32(Eval("INn")) -Convert.ToInt32(Eval("OUT")) %>'   style="color:darkblue;"></asp:Label></td>
                       
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
 
              </div>
         
              <div class="card mb-4">
                  <div class="tests">
                <div class="card-header py-3 d-flex flex-row align-items-center justify-content-between" style="width:40%; float:left;">
                  <h6 class="m-0 font-weight-bold text-primary"> Site Name :  </h6> 
                    <h2 style="text-align:left"> <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label></h2>
                </div>
      
                  <div class="demo">
                   <asp:TextBox ID="txtsearch" runat="server"  placeholder="Search Here"   style="margin:auto;width:120px"></asp:TextBox>
                                 <asp:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="txtitemnm_AutoCompleteExtender"  runat="server" DelimiterCharacters="" ServiceMethod="Searchcity" CompletionInterval="50" MinimumPrefixLength="3" CompletionSetCount="5" TargetControlID="txtsearch" >
                    </asp:AutoCompleteExtender>
                                   <asp:Button ID="ImageButton1" OnClick="imgbtn_Click" runat="server" Text="Search" BackColor="#E61E25" BorderColor="#E61E25" ForeColor="White" />
     </div>
                      </div>
                  
    <div class="table-responsive p-3">
       
        <table class="table align-items-center table-flush table-hover" id="dataTableHover">
            <thead class="thead-light">
               <tr>
                         <label>Party Name</label>&nbsp;&nbsp;  
                          <asp:DropDownList ID="partyddl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="partyddl_SelectedIndexChanged"> 
                            
                          </asp:DropDownList> &nbsp; &nbsp;&nbsp;
                           <label>Work Category</label>
                          <asp:DropDownList ID="workddl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="workddl_SelectedIndexChanged">
                               <asp:ListItem Value="1">January</asp:ListItem>
                          </asp:DropDownList>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                           <label>Pay Mode</label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          <asp:DropDownList ID="payddl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="payddl_SelectedIndexChanged"> 

                          </asp:DropDownList>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                               
                           <label>Expense On</label>&nbsp;&nbsp;
                      <asp:DropDownList ID="expenseddl" runat="server" AutoPostBack="True" OnSelectedIndexChanged="expenseddl_SelectedIndexChanged"></asp:DropDownList>&nbsp; &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;
                          <!--    <asp:Button ID="Button1" runat="server" Text="Apply" OnClick="btnapply_Click" CssClass="btn btn-primary" />  -->
                  </tr>
             </thead>
       </table>

       

   </div>
   
<div class="table-responsive p-3">
                <asp:ListView ID="GridMaterial" runat="server" >
                                        <LayoutTemplate>
                  <table class="table align-items-center table-flush table-hover" id="dataTableHover">
                    <thead class="thead-light">
                  
                          
                      <tr>
                         <th> Party Name</th>
                        <th>Work Category</th>
                        <th> IN</th>
                        <th>OUT</th>
                        <th>Description</th>
                        <th>Date</th>
                        <th> View</th>
                       
                      </tr>
                        
            
                    </thead>
                   
                    <tbody>
                     
                        <asp:PlaceHolder runat="server" ID="itemPlaceholder" />

                    </tbody>
                  </table>
                  </LayoutTemplate>
                 <ItemTemplate>
                  <tr style='<%# GetRowStyle(Eval("amt_in"), Eval("amt_out")) %>'>
                        
                         <td><b><span> <%#Eval("partynm")%></span></b></td>
                        <td><b><span> <%#Eval("workcat")%></span></b></td>
                        <td><b><span style="color:darkgreen;"> <%#Eval("amt_in")%></span></b></td>
                        <td><b><span style="color:red;"> <%#Eval("amt_out")%></span></b></td>
                        <td><b><span> <%#Eval("descrip")%></span></b> </td>
                      <td> <b> <span> <%#Eval("paydate", "{0: dd/MM/yyyy}")%></span></b></td>
                        <td> <asp:hyperlink id="LinkButton3" runat="server" navigateurl='<%# "party.aspx?ID=" + Eval("partynm")+ "&eid=" +Eval("exid")%>' text="View"/> </td>
                       
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
                </div>
            
       
        </div>
         </div>  


</asp:Content>


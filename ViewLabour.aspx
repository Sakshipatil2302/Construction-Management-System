<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ViewLabour.aspx.cs" Inherits="ViewLabour" %>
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div class="col-lg-12">
       
        <asp:Button ID="Button2" runat="server" Text="Add Labour" onclick="Button2_Click" CssClass="btn btn-primary" /><br />
        
              <div class="card mb-4">
                   <div class="tests">
                <div class="card-header py-3 d-flex flex-row align-items-center justify-content-between" style="width:40%; float:left;">
                  <h6 class="m-0 font-weight-bold text-primary"> Labour Details:  </h6> 
                    <h2 style="text-align:left"></h2>
                </div>
      
                 <div class="demo">
                     <asp:TextBox ID="txtsearch" runat="server"  placeholder="Search Here"   style="margin:auto;width:120px"></asp:TextBox>
                                 <asp:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="txtitemnm_AutoCompleteExtender"  runat="server" DelimiterCharacters="" ServiceMethod="Searchcity" CompletionInterval="50" MinimumPrefixLength="3" CompletionSetCount="5" TargetControlID="txtsearch" >
                    </asp:AutoCompleteExtender>
                                   <asp:Button ID="ImageButton1" OnClick="imgbtn_Click" runat="server" Text="Search" BackColor="#E61E25" BorderColor="#E61E25" ForeColor="White" />
     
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
                        <th>OUT</th>
                        <th>VIEW</th>
                       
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
                        <td><span> <%#Eval("SiteName")%></span></td>
                        <td><span> <%#Eval("labournm")%></span></td>
                        <td><span> <%#Eval("amt_out")%></span></td>
                        <td> <asp:hyperlink id="Hyperlink1" runat="server" navigateurl='<%# "Default4.aspx?ID=" + Eval("id_lb")%>' text="View"/> </td>
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
                </div>
              </div>
            </div>
        </div>

</asp:Content>




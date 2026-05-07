<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ViewVendor.aspx.cs" Inherits="ViewVendor" %>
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
                 <asp:Button ID="Button" runat="server" Text="Add Vendor" OnClick="Button_Click"  CssClass="btn btn-primary"/>

              <div class="card mb-4">
                   <div class="tests">
                <div class="card-header py-3 d-flex flex-row align-items-center justify-content-between" style="width:40%; float:left;">
                  <h6 class="m-0 font-weight-bold text-primary">Vendor View </h6>
                    </div>
                  <div class="demo">
                     <asp:TextBox ID="txtsearch" runat="server"  placeholder="Search Here"   style="margin:auto;width:130px"></asp:TextBox>
                                 <asp:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="txtitemnm_AutoCompleteExtender"  runat="server" DelimiterCharacters="" ServiceMethod="Searchcity" CompletionInterval="50" MinimumPrefixLength="3" CompletionSetCount="5" TargetControlID="txtsearch" >
                    </asp:AutoCompleteExtender>
                                   <asp:Button ID="ImageButton1" OnClick="imgbtn_Click" runat="server" Text="Search" BackColor="#E61E25" BorderColor="#E61E25" ForeColor="White" />
     
     </div>
               </div>
                <div class="table-responsive p-3">
                <asp:ListView ID="GridView" runat="server" >
                                        <LayoutTemplate>
                  <table class="table align-items-center table-flush table-hover" id="dataTableHover">
                    <thead class="thead-light">
                      <tr>
                      <tr>
                         <th>Description</th>
                        <th>SITE NAME</th>
                        <th>Category</th>
                        <th>IN</th>
                        <th>OUT</th>
                        <th>Date</th>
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
                        <td><span> <%#Eval("VendorNm")%></span></td>
                        <td><span> <%#Eval("Sitename")%></span></td>
                        <td><span> <%#Eval("Workcat")%></span></td>
                        <td><span> <%#Eval("amt_in")%></span></td>
                        <td><span> <%#Eval("Amount")%></span></td>
                      <td><span> <%#Eval("paydate", "{0: dd/MM/yyyy}")%></span></td>

                        <td><asp:hyperlink id="LinkButton3" runat="server" navigateurl='<%# "Default5Vendor.aspx?ID=" + Eval("SiteName") +"&vid=" + Eval("Vendorid")%>' text="View"/>  </td>
                       
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
                </div>
              </div>
            </div>


</asp:Content>


<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ViewSite.aspx.cs" Inherits="ViewSite" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

        <div class="col-lg-12">
            
              <div class="col-lg-6">
               <asp:Button ID="btnaddrec" runat="server" Text="Add Recipt"  OnClick="btnaddrec_Click"  CssClass="btn btn-primary" />
              <asp:Button ID="btnaddex" runat="server" Text="Add Expese"  OnClick="btnaddex_Click" CssClass="btn btn-primary" />
             </div>
              <div class="card mb-4">
                <div class="card-header py-3 d-flex flex-row align-items-center justify-content-between">
                  <h6 class="m-0 font-weight-bold text-primary">Sites Details</h6>
                </div>
                <div class="table-responsive p-3">
                <asp:ListView ID="GridView" runat="server" >
                                        <LayoutTemplate>
                  <table class="table align-items-center table-flush table-hover" id="dataTableHover">
                    <thead class="thead-light">
                      <tr>
                      <tr>
                        <th>SITE NAME</th>
                        <th>IN</th>
                        <th>OUT</th>
                        <th>BALANCE</th>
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
                        <td><span> <%#Eval("Sitename")%></span></td>
                        <td><span> <%#Eval("INn")%></span></td>
                        <td><span> <%#Eval("OUT")%></span></td>
                        <td> <asp:Label ID="Label3" runat="server" Text='<%#Convert.ToInt32(Eval("INn")) -Convert.ToInt32(Eval("OUT")) %>'></asp:Label></td>
                        <td>  <asp:hyperlink id="LinkButton3" runat="server" navigateurl='<%# "Default3.aspx?ID=" + Eval("Sitename")%>' text="View"/>  </td>
                       
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
                </div>
              </div>
            </div>


</asp:Content>




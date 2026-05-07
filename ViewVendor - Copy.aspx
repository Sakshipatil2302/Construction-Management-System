<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ViewVendor.aspx.cs" Inherits="ViewVendor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
            <div class="col-lg-12">
              <div class="card mb-4">
                <div class="card-header py-3 d-flex flex-row align-items-center justify-content-between">
                  <h6 class="m-0 font-weight-bold text-primary">Vendor View </h6>
                </div>
                <div class="table-responsive p-3">
                <asp:ListView ID="GridView" runat="server" >
                                        <LayoutTemplate>
                  <table class="table align-items-center table-flush table-hover" id="dataTableHover">
                    <thead class="thead-light">
                      <tr>
                      <tr>
                        <th>SITE NAME</th>
                        <th>Vendor Name </th>
                        <th>Material Name</th>
                        <th>Amount</th>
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
                        <td><span> <%#Eval("VendorNm")%></span></td>
                        <td><span> <%#Eval("MaterialName")%></span></td>
                        <td><span> <%#Eval("Amount")%></span></td>


                        <td><asp:hyperlink id="LinkButton3" runat="server" navigateurl='<%# "Default5Vendor.aspx?ID=" + Eval("SiteName")%>' text="View"/>  </td>
                       
                      </tr>

                 </ItemTemplate>
                  </asp:ListView>
                </div>
              </div>
            </div>


</asp:Content>


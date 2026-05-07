<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Slab.aspx.cs" Inherits="Slab" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <style>
    .demo{
        width:100%;
        display: flex; 
        align-items: center;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="container-login">
    <div class="row justify-content-center">
      <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5">
          <div class="card-body p-0">
            <div class="row">
              <div class="col-lg-12">
                <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4">Slab For Site</h1>
                  </div>
                  <div>   
                     
                 <%-- <div class="form-group">
                      <label>Customer Register ID:</label>
                       
    <asp:Label ID="LBL_ApplicationNo" runat="server" Font-Bold="true" class="form-control"></asp:Label>
                    </div>  --%>             
                     <div class="form-group">
                      <label>Site Name</label>
                        <asp:TextBox ID="txtsitename" runat="server" class="form-control" placeholder="Enter Site  Name" ></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ForeColor="Red"  ControlToValidate="txtsitename" runat="server" ErrorMessage="Enter site Name"  SetFocusOnError="True" ValidationGroup="a"></asp:RequiredFieldValidator>
                    </div>
                       
                      <div class="form-group demo">
                      <label style="width:20%;"> Slab First</label>
                          
                        <asp:TextBox ID="txtcat" runat="server"  placeholder="Total Amount" class="form-control" style="width:25%;"></asp:TextBox>&nbsp;&nbsp;
                          <asp:TextBox ID="txtpaid" runat="server"  placeholder="Paid Amount" class="form-control" style="width:25%;"></asp:TextBox> &nbsp;&nbsp;
                          <asp:TextBox ID="txtremain" runat="server"  placeholder="Remain Amount" class="form-control" style="width:25%;"></asp:TextBox>  &nbsp;&nbsp;
                            
                    </div>
                      <div class="form-group demo">
                      <label style="width:20%;"> Slab Second</label>
                          
                        <asp:TextBox ID="TextBox1" runat="server"  placeholder="Total Amount" class="form-control" style="width:25%;"></asp:TextBox>&nbsp;&nbsp;
                          <asp:TextBox ID="TextBox2" runat="server"  placeholder="Paid Amount" class="form-control" style="width:25%;"></asp:TextBox> &nbsp;&nbsp;
                          <asp:TextBox ID="TextBox3" runat="server"  placeholder="Remain Amount" class="form-control" style="width:25%;"></asp:TextBox>  &nbsp;&nbsp;
                            
                    </div>

                      <div class="form-group demo">
                      <label style="width:20%;"> Slab Third</label>
                          
                        <asp:TextBox ID="TextBox4" runat="server"  placeholder="Total Amount" class="form-control" style="width:25%;"></asp:TextBox>&nbsp;&nbsp;
                          <asp:TextBox ID="TextBox5" runat="server"  placeholder="Paid Amount" class="form-control" style="width:25%;"></asp:TextBox> &nbsp;&nbsp;
                          <asp:TextBox ID="TextBox6" runat="server"  placeholder="Remain Amount" class="form-control" style="width:25%;"></asp:TextBox>  &nbsp;&nbsp;
                            
                    </div>

                      <div class="form-group demo">
                      <label style="width:20%;"> Slab Forth</label>
                          
                        <asp:TextBox ID="TextBox7" runat="server"  placeholder="Total Amount" class="form-control" style="width:25%;"></asp:TextBox>&nbsp;&nbsp;
                          <asp:TextBox ID="TextBox8" runat="server"  placeholder="Paid Amount" class="form-control" style="width:25%;"></asp:TextBox> &nbsp;&nbsp;
                          <asp:TextBox ID="TextBox9" runat="server"  placeholder="Remain Amount" class="form-control" style="width:25%;"></asp:TextBox>  &nbsp;&nbsp;
                            
                    </div>
                      <div class="form-group demo">
                      <label style="width:20%;"> Slab Fifth</label>
                          
                        <asp:TextBox ID="TextBox10" runat="server"  placeholder="Total Amount" class="form-control" style="width:25%;"></asp:TextBox>&nbsp;&nbsp;
                          <asp:TextBox ID="TextBox11" runat="server"  placeholder="Paid Amount" class="form-control" style="width:25%;"></asp:TextBox> &nbsp;&nbsp;
                          <asp:TextBox ID="TextBox12" runat="server"  placeholder="Remain Amount" class="form-control" style="width:25%;"></asp:TextBox>  &nbsp;&nbsp;
                            
                    </div>

                        <div class="form-group demo">
                      <label style="width:20%;"> Slab Sixth</label>
                          
                        <asp:TextBox ID="TextBox13" runat="server"  placeholder="Total Amount" class="form-control" style="width:25%;"></asp:TextBox>&nbsp;&nbsp;
                          <asp:TextBox ID="TextBox14" runat="server"  placeholder="Paid Amount" class="form-control" style="width:25%;"></asp:TextBox> &nbsp;&nbsp;
                          <asp:TextBox ID="TextBox15" runat="server"  placeholder="Remain Amount" class="form-control" style="width:25%;"></asp:TextBox>  &nbsp;&nbsp;
                            
                    </div>


                    <hr>
                   <div class="form-group">
             <asp:Button ID="Button1" runat="server" class="btn btn-primary btn-block" OnClick="Button1_Click" Text="Register" 
                           ValidationGroup="a" />
                   
                         
             <asp:Label ID="lblerror" runat="server"></asp:Label>
                    </div>
                      <div class="form-group">
                      <asp:Button ID="btnupdate" runat="server" class="btn btn-primary btn-block" OnClick="btnupdate_Click" Text="Update" 
                           />
                          </div>
                  </div>
                  <hr>
                 
                  <%--<div class="text-center">

                 <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" DataKeyNames="site_id"  ForeColor="Black" GridLines="Vertical" AllowPaging="True">
                     <AlternatingRowStyle BackColor="#CCCCCC" />
                   
                     <FooterStyle BackColor="#CCCCCC" />
                     <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
                     <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                     <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                     <SortedAscendingCellStyle BackColor="#F1F1F1" />
                     <SortedAscendingHeaderStyle BackColor="#808080" />
                     <SortedDescendingCellStyle BackColor="#CAC9C9" />
                     <SortedDescendingHeaderStyle BackColor="#383838" />

                     <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Registeid</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblregid" runat="server" Text='<%# Eval("site_id") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Site Name</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblsitename" runat="server" Text='<%# Eval("site_name") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Customer Name</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblcustname" runat="server" Text='<%# Eval("cust_name") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Mobile No</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblmobileno" runat="server" Text='<%# Eval("mobile_no") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Email Id</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblEmailid" runat="server" Text='<%# Eval("email_id") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Total Construction</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblconstruction" runat="server" Text='<%# Eval("total_construction") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Total Estimation</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lblEstimation" runat="server" Text='<%# Eval("total_estimation") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Advance</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Label ID="lbladvance" runat="server" Text='<%# Eval("advance") %>'></asp:Label>
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>
                      <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Update</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Button ID="btnedit" runat="server"  Class="btn btn-primary" OnClick="btnedit_Click" Text="Edit" />
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>

                       <Columns>

                         <asp:TemplateField>
                             <HeaderTemplate>Delete</HeaderTemplate>
                             <ItemTemplate>
                                 <asp:Button ID="btndelete"  Class="btn btn-danger" runat="server" OnClick="btndelete_Click" Text="Delete" />
                             </ItemTemplate>
                         </asp:TemplateField>
                     </Columns>

                      </asp:GridView>
                 <asp:HiddenField ID="HiddenField1" runat="server" />
                  </div>--%>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</asp:Content>


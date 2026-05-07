<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrderBooking.aspx.cs" Inherits="ruang_admin_OrderBooking" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
  <style>
 .txts {

             width:88px;
             border-radius:4px;
         }
         
         .ft
         {
             margin-left:130px;
         }
  </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"  EnableCdn="true">
    </asp:ScriptManager>
    <!-- Container Fluid-->

    <div class="container-login">
    <div class="row justify-content-center">
      <div class="col-xl-10 col-lg-9 col-md-9">
        <div class="card shadow-sm my-5">
          <div class="card-body p-0">
            <div class="row">
              <div class="col-lg-12">
                <div class="login-form">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4">Order Booking</h1>
                  </div>
                  <div>   
                     
                  <div class="form-group">
                      <label>Order ID:</label>

                         <asp:TextBox ID="txtorderid" ReadOnly="true"  placeholder="Enter Order Id" runat="server"  class="form-control"></asp:TextBox>

  <div class="form-group">
                      <label>PONO</label>
                        <asp:TextBox ID="txtopno" placeholder="Enter PONO" class="form-control" runat="server" 
                             AutoPostBack="true"></asp:TextBox>
                  
                    </div>
                       
      

                    </div>               
                    <div class="form-group">
                     <label>Company Name</label>
                        <asp:TextBox ID="txtcustnm" placeholder="Enter Company Name" class="form-control" runat="server" 
                             ontextchanged="txtcustnm_TextChanged" AutoPostBack="true"></asp:TextBox>
                      <asp:AutoCompleteExtender ID="AutoCompleteExtender1" BehaviorID="txtcustnm_AutoCompleteExtender" delimiterCharacters="" ServiceMethod="SearchUser"  CompletionInterval="50" MinimumPrefixLength="1" CompletionSetCount="5" TargetControlID="txtcustnm" runat="server">
                      </asp:AutoCompleteExtender>
                    </div>
                    <div class="form-group">
                      <label>Company Code:</label>
                         <asp:TextBox ID="txtcno" ReadOnly="true" class="form-control"  runat="server"></asp:TextBox>

                    </div>
                    <div class="form-group">
                      <label>Order Item</label>
                     <asp:DropDownList ID="ddlitem" class="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlitem_SelectedIndexChanged" runat="server" >
     </asp:DropDownList>

                    </div>
                  <div class="form-group">
                      <label>Order Booking Authority</label>
                     <asp:TextBox ID="txtorderbookingauthority" placeholder="Booking Authority" class="form-control" runat="server" 
                             ontextchanged="txtcustnm_TextChanged" AutoPostBack="true"></asp:TextBox>
                    </div>
                  

                  
                    <div class="form-group">
                  <asp:TextBox ID="TXTOD" class="txts" placeholder="OD"  runat="server"></asp:TextBox>
                      <asp:TextBox ID="TXTID" class="txts" placeholder="ID"   runat="server"></asp:TextBox>
                       <asp:TextBox ID="txtlen" class="txts" placeholder="Length"   runat="server"></asp:TextBox> 

                              
                      <asp:TextBox ID="txtweight" class="txts" placeholder="Weight"  runat="server"></asp:TextBox>  
                                  
                      <asp:TextBox ID="txtthk" placeholder="Thk" class="txts" runat="server"></asp:TextBox>  
                  </div>
                      <div class="form-group">
                      <label>Grade</label>
        <asp:TextBox ID="txtgrd" class="form-control" Height="80px" placeholder="Enter Grade"  runat="server"></asp:TextBox>
                       <asp:RequiredFieldValidator ID="RequiredFieldValidator1"  ValidationGroup="a" ForeColor="Red" ControlToValidate="txtgrd" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
                    </div>

        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                    <div class="form-group">
                      <label>Quantity</label>
                      <asp:TextBox ID="txtqun" class="form-control" placeholder="Enter quantity"   runat="server"></asp:TextBox> 
                      <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="a" ForeColor="Red" ControlToValidate="txtqun" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>                   
                    </div>
                    <div class="form-group">
                      <label>Rate</label>
                      <asp:TextBox ID="txtrate"  class="form-control" placeholder="Enter Rate"   
                            runat="server" AutoPostBack="True" ontextchanged="txtrate_TextChanged"></asp:TextBox> 
                      <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="a" ForeColor="Red" ControlToValidate="txtrate" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>                   
                    </div>
                      <div class="form-group">
                      <label>Discount</label>&nbsp;
                       <asp:TextBox ID="txtdis" Text="0.00" class="form-control" runat="server"></asp:TextBox>
                        
                       
                        <asp:LinkButton ID="lnkapply"  runat="server" onclick="lnkapply_Click">Apply Discount</asp:LinkButton>
                    </div>
                   
                   <div class="form-group">
                      <label>Total</label>
                      <asp:TextBox ID="txttot" class="form-control" runat="server"></asp:TextBox> 
                     
                    </div>
                </ContentTemplate>
                </asp:UpdatePanel>
                    <div class="form-group">
                      <label>Booking Date</label>
                        <asp:TextBox ID="txtbookdt" runat="server" class="form-control" ReadOnly="true"></asp:TextBox>
                    </div>
                    <hr>
                   <div class="form-group">
             <asp:Button ID="btnadd" runat="server" class="btn btn-primary btn-block" Text="Add" 
                           onclick="Button1_Click" />
                   

             <asp:Label ID="lblerror" runat="server"></asp:Label>
                    </div>
                  </div>
                  <hr>
                 
                  <div class="text-center">
                  </div>
                </div>
                </div>
                </div>
                 <div class="row">
              <div class="col-lg-12">
                  <div class="table-responsive">
                 <asp:GridView ID="GridView1" runat="server" ShowFooter="True" AutoGenerateColumns="false"   CssClass="table table-striped" >
                   <Columns>
                           <asp:BoundField DataField="orderitem" HeaderText="Order Item" />
                            <asp:BoundField DataField="ID" HeaderText="ID" />
                            <asp:BoundField DataField="OD" HeaderText="OD" />
                            <asp:BoundField DataField="LENGTH" HeaderText="LENGTH" />
                            <asp:BoundField DataField="THK" HeaderText="THK" />
                             <asp:BoundField DataField="WEIGHT" HeaderText="WEIGHT" />
                             <asp:BoundField DataField="grade" HeaderText="Grade" />
                           <asp:BoundField DataField="qty" HeaderText="Quanatity" />
                              <asp:BoundField DataField="itemrate" HeaderText="Rate" />
                               <asp:BoundField DataField="Discount" HeaderText="Discount" />
                                  <asp:BoundField DataField="ratetotal" HeaderText="Total Amount" />     
                        </Columns>
                             </asp:GridView>
                      </div>
                  </div>
                </div>            
                        
              <asp:Panel ID="pnlbooked" runat="server">
                             <div class="row">
              <div class="col-md-6">
               <div class="login-form">
               <div>

              <div class="form-group">
                      <label>Sub Total</label>&nbsp;
                        <asp:Label ID="lblsubtot" runat="server" class="form-control" Text=""></asp:Label>
                        
                      
                    </div>
                   

                     <div class="form-group">
                      <label>Total</label>&nbsp;
                       <asp:TextBox ID="txttotbook" class="form-control"  ReadOnly="true" runat="server"></asp:TextBox>
                        
                      
                    </div>
                    
                    </div>
                     </div>
                     </div>
                     <div class="col-md-6">
                      <div class="login-form">
               <div>
                     <div class="form-group">
                      <label>GST</label>&nbsp;
                       <asp:TextBox ID="txtGST" Text="18%" ReadOnly="true" class="form-control" runat="server"></asp:TextBox>
                       
                    </div>
                     <div class="form-group">
                      <label>Fright</label>
                       <asp:TextBox ID="txtfright" class="form-control" runat="server"></asp:TextBox>
                        
                      
                    </div>
                      <div class="form-group">
                      <label>Mode Of Transport</label>&nbsp;
                       <asp:TextBox ID="txttrasnport" class="form-control" runat="server"></asp:TextBox>
                        
                      
                    </div>
                    <div class="form-group">
                        <center> 
                        <asp:Button ID="btnbooking" runat="server" class="btn btn-primary btn-block" 
                              Text="Book Order" onclick="btnbooking_Click"  />
                           </center>
                    
                    </div>
                    </div>
                    </div>
                    </div>
                        
             </div>
         
                       
                      </asp:Panel>    

                <asp:Panel ID="pnlbooking" runat="server">

                    <div class="row">
            <div class="col-lg-12 mb-4">
              <!-- Simple Tables -->
              <div class="card">
                
     
                <div class="col-lg-12">
            <div class="table-responsive">
                        <div class="table align-items-center table-flush">
                  <div class="thead-light"> 
            <asp:GridView ID="GridView2" AutoGenerateColumns="false" runat="server" AllowPaging="true"
PageSize="2"  class="thead-light">


         <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                       Order Id
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblorderid" runat="server" Text='<%# Eval("orderid") %>' ></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

         <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Purchase.Order.NO
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblpono" runat="server" Text='<%# Eval("pono") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        
         <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Customer Reg No
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblcustno" runat="server" Text='<%# Eval("customerno") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
          <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Order Item
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblorder" runat="server" Text='<%# Eval("orderItem") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Size
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblsize" runat="server" Text='<%# Eval("size") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Grade
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblgrade" runat="server" Text='<%# Eval("grade") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Moulding Size
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblmsize" runat="server" Text='<%# Eval("mouldingSize") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
             <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Moulding Quantity
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblmqty" runat="server" Text='<%# Eval("mqty") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
             <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Quantity
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblquan" runat="server" Text='<%# Eval("qty") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
             <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Weight
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblw" runat="server" Text='<%# Eval("weight") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
             <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        Status
                    </HeaderTemplate>
                    <ItemTemplate>

                        <asp:Label ID="lblstatus" runat="server" Text='<%# Eval("status") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
              <Columns>
                <asp:TemplateField>

                    <HeaderTemplate>
                        select moulding Paper
                    </HeaderTemplate>
                    <ItemTemplate>
                    <a  href="MouldingPaper.aspx?id=<%# Eval("orderid") %>">Select</a>
                       
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            
        </asp:GridView>

         <script type="text/javascript">
             function DeleteItem() {
                 if (confirm("Are you sure you want to delete ...?")) {
                     return true;
                 }
                 return false;
             }
 </script>
                <asp:HiddenField ID="HiddenField2" runat="server" />
            </div></div>
            </div>
            </div>
            </div>
            </div>
            </div>
                    </asp:Panel>
                  
                                           </div>
            </div>
          </div>
        </div>
      </div>
   

          

          

    <asp:HiddenField ID="hdnquantity" runat="server" />

        <asp:HiddenField ID="HiddenField1" runat="server" />
          <!-- Row -->

          <!-- Modal Logout -->
        
          
     
        <!---Container Fluid-->
      
</asp:Content>


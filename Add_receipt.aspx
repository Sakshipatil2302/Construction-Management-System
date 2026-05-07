<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Add_receipt.aspx.cs" Inherits="Add_receipt" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        #disinline {
            width: 100%;
            display: flex;
            align-items: center;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="row justify-content-center">
        <div class="col-xl-10 col-lg-9 col-md-9">
            <div class="card shadow-sm my-5">
                <div class="card-body p-0">
                    <div class="row">
                        <div class="col-lg-12">
                            <div class="login-form">
                                <div class="text-center">
                                    <h1 class="h4 text-gray-900 mb-4">Add Receipt</h1>
                                </div>

                                <!-- Site Dropdown -->
                                <div class="form-group">
                                    <label>Site Name</label>
                                    <asp:DropDownList ID="ddlpartynm" CssClass="form-control" runat="server" />
                                </div>

                                <!-- Work Category with AutoComplete -->
                                <div class="form-group" id="disinline">
                                    <label style="width:20%;">Work Category</label>
                                    <asp:TextBox ID="txtcat" runat="server" placeholder="Search Here" CssClass="form-control" style="width:50%;" />
                                    &nbsp;&nbsp;
                                    <asp:AutoCompleteExtender ID="AutoCompleteExtender1"
                                        BehaviorID="txtitemnm_AutoCompleteExtender"
                                        runat="server"
                                        ServiceMethod="Searchcity"
                                        CompletionInterval="50"
                                        MinimumPrefixLength="1"
                                        CompletionSetCount="5"
                                        TargetControlID="txtcat" />
                                    <asp:Button ID="btncat" runat="server" Text="Add Category" CssClass="btn btn-primary" OnClick="btncat_Click" />
                                </div>

                                <!-- Party Name -->
                                <div class="form-group">
                                    <label>Party Name</label>
                                    <asp:TextBox ID="txtparty" runat="server" CssClass="form-control" placeholder="Party Name" />
                                </div>

                                <!-- Amount and Payment Mode -->
                                <div class="form-group row">
                                    <div class="col-md-6">
                                        <label>Amount</label>
                                        <asp:TextBox ID="Txtamt" runat="server" CssClass="form-control" placeholder="Add Amount" />
                                    </div>
                                    <div class="col-md-6">
                                        <label>Payment Mode</label>
                                        <asp:DropDownList ID="ddlpay" runat="server" CssClass="form-control">
                                            <asp:ListItem>CASH</asp:ListItem>
                                            <asp:ListItem>UPI</asp:ListItem>
                                            <asp:ListItem>CHEQUE</asp:ListItem>
                                            <asp:ListItem>NEFT/RTGS</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <!-- Date -->
                                <div class="form-group">
                                    <label>Date</label>
                                    <asp:TextBox ID="txtdate" runat="server" CssClass="form-control" type="date" />
                                </div>

                                <!-- Description -->
                                <div class="form-group">
                                    <label>Description</label>
                                    <asp:TextBox ID="txtmaterial" runat="server" CssClass="form-control" placeholder="Enter Description" />
                                </div>

                                <!-- Submit Button -->
                                <hr />
                                <div class="form-group">
                                    <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary btn-block" OnClick="Button1_Click" Text="Add Receipt" />
                                    <asp:Label ID="lblerror" runat="server" CssClass="text-danger" />
                                </div>

                                <%-- Optional Update Button
                                <div class="form-group">
                                    <asp:Button ID="btnupdate" runat="server" CssClass="btn btn-secondary btn-block" Text="Update" OnClick="btnupdate_Click" />
                                </div>
                                --%>

                                <hr />
                                <div class="text-center">
                                    <div class="table table-hover table-bordered table-responsive">
                                        <!-- Placeholder for future table if needed -->
                                    </div>
                                </div>
                            </div> <!-- login-form -->
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

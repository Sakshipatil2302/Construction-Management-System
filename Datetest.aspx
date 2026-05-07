<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Datetest.aspx.cs" Inherits="Datetest" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
     <label>Date</label>
                     <asp:TextBox ID="txtdate" runat="server" class="form-control" ></asp:TextBox>   
                   <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtdate">
    </asp:CalendarExtender>
   
</asp:Content>


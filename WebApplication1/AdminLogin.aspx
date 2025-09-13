<%@ Page Title="" Language="C#" MasterPageFile="~/frame.Master" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="WebApplication1.AdminLogin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <h2 style="text-align:center">כניסת מנהלים</h2>
    <form name="regForm" id="regForm" method="post" action="AdminLogin.aspx"> 
        <%
                            if (Request.QueryString["code2"] == "1")
                            { %>
                               מייל וסיסמה אינם תואמים
                                <br />
                            <%}
         %>
        דואר אלקטרוני <label class="err">*</label><br /><input type ="text" name="userMail" id="userMail" /> 
        <br />סיסמה<label class="err">*</label> <br /><input type ="password" name="userpassword" id="userpassword" /> 
        <br />
        <br />
        

        <input type="submit" id ="submit" name="submit" value ="התחבר"  class="buttons"/>
        <input type="reset" id ="reset" name="reset" value ="נקה" class="buttons"  />
        </form> 
</asp:Content>

<%@ Page Title="" Language="C#" MasterPageFile="~/Frame.Master" AutoEventWireup="true" CodeBehind="Form.aspx.cs" Inherits="WebApplication1.Form" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <h2 style="text-align:center">טופס הרשמה</h2>
    <form name="regForm" id="regForm" method="post"  onsubmit="return validateForm();" onreset="resetForm();" action="form.aspx"> 
        <label id="ExistErr"></label>
        <%
                            if (Request.QueryString["code"] == "1")
                            { %>
                             <script>
                                 document.getElementById("ExistErr").innerHTML = "משתמש בעל אימייל זהה כבר רשום במערכת, אנא נסו שנית";
                             </script>
                             <br />
                               
                               
                            <%}
         %>
           שם פרטי <label class="err">*</label><br /><input type ="text" name="firstName" id="firstName" /> 
        <label id="firstNameError1" class="err"> </label>
        
        
        <br />שם משפחה<label class="err">*</label> <br /><input type ="text" name="lastName" id="lastName" /> 
        
        <label id="lastNameError1" class="err"> </label>
        
        <br />דואר אלקטרוני <label class="err">*</label><br /><input type ="text" name="userMail" id="userMail" /> 
        <label id="userMailErr1" class="err"></label>
        <label id="userMailErr2" class="err"></label>
        
        <br />סיסמה<label class="err">*</label> <br /><input type ="password" name="userpassword" id="userpassword" /> 
        <label id="userPwdErr1" class="err"></label>
        <label id="userPwdErr2" class="err"></label>
        <label id="userPwdErr3" class="err"></label>
        <label id="userPwdErr4" class="err"></label>
        
        <br />טלפון <label class="err">*</label><br /><input type ="text" name="userPhone" id="userPhone" /> 
        
        <label id="userPhoneErr1" class="err"></label>
        <label id="userPhoneErr2" class="err"></label>
        <label id="userPhoneErr3" class="err"></label>
        <label id="userPhoneErr4" class="err"></label>
        <br /> תאריך לידה <label class="err">*</label><br /><input type ="date" name="userBDay" id="userBDay" /> 
        <label id="userBDayErr" class="err"></label>
        <br />מין<label class="err">* </label>
        <table >

    
    
    <tr>

        <td><input type="radio" id ="male" name="userGender" value ="male"  /> </td>

        <td>זכר</td>

    </tr>

    <tr>

        <td><input type="radio" id ="female" name="userGender" value ="female"  /></td>

        <td>נקבה</td>

    </tr>

</table> 
<label id="genderErr" class="err"></label>
        
        
        
           
    <table border="0" class="checkBox">

    

    <tr>

        <td><input type="checkbox" id ="act1" name="userAgreements" value ="mailAds" checked  /></td>

        <td>ברצוני לקבל מייל פרסומי בנוגע לחופי הים</td>

    </tr>

    <tr>

        <td><input type="checkbox" id ="act2" name="userAgreements" value ="mailVolunteer" checked /></td>

        <td>ברצוני לקבל פרטים בנוגע התנדבויות בחופי הים</td>

    </tr>

</table> 
        
        <select name="volunteer" id ="volunteer">
            <option value ="often"> מתנדב לעיתים קרובות</option>
            <option value ="sometimes"> מתנדב לעיתים רחוקות</option>
            <option value ="never"> לא מתנדב</option>
        </select>
        <br />
        <textarea  name ="message" id ="message" rows="5" cols ="15">אני רוצה להציע...</textarea>
        <br />
        <input type="submit" id ="submit" name="submit" value ="הרשם" class="buttons" />
        <input type="reset" id ="reset" name="reset" value ="נקה" class="buttons" />
    </form>
</asp:Content>

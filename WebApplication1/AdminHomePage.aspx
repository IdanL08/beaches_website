<%@ Page Title="" Language="C#" MasterPageFile="~/frame.Master" AutoEventWireup="true" CodeBehind="AdminHomePage.aspx.cs" Inherits="WebApplication1.AdminHomePage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="text-align:center">
    <h2>פרטי המשתמשים הרשומים לאתר</h2>
        <h3>סינון תוצאות חיפוש לפי:</h3></div>
     <div style="width:98%;">
        <form name ="search" method="post" action="AdminHomePage.aspx">
            <table>
                <tr>
                    <td>
                        <label style="font-weight:bold;">מין:</label>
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
                    </td>
                    <td style="width:10%;"></td>
                    <td>
                    <label style="font-weight:bold;">רק מסמני:</label>         
                    <table border="0" class="checkBox">
                
                    
                    
                    <tr>
                
                        <td><input type="checkbox"  name="userAgreements" value ="mailAds"   /></td>
                
                        <td>מייל פרסומי</td>
                
                    </tr>
                
                    <tr>
                
                        <td><input type="checkbox"  name="userAgreements" value ="mailVolunteer"  /></td>
                
                        <td>התנדבויות</td>
                
                    </tr>
                
                </table>  </td>
                                    <td style="width:10%;"></td>
                                    <td>
                        <input type="submit" name="submitSearch" id="submitSearch" value="סנן"  class="buttons"/>
                    </td>
                
            </tr>
            </table>
        </form>
         </div>
    <br />
    <div style="width: 100% ;height:25em;overflow-y: scroll; scrollbar-color: #04293A #064663; background-color: #04293A;border:solid 6px #041C32">
            <%=adm %>   
        </div>
</asp:Content>

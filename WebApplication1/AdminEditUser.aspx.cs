using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class AdminEditUser : System.Web.UI.Page
    {
        public string edit = "";
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["isAdmin"] != null) // הדף זמין רק למנהל האתר
            {
                if (Request.Form["userMail"] != null) // אם נלחץ כפתור העדכון - לא עלייה ראשונה
                {
                    // שאילת הנתונים
                    string userMail = Request.Form["userMail"];
                    string userpassword = Request.Form["userpassword"];
                    string firstName = Request.Form["firstName"];
                    string lastName = Request.Form["lastName"];
                    string userPhone = Request.Form["userPhone"]; 
                    string userGender = Request.Form["userGender"];
                    string userAgreements = Request.Form["userAgreements"];
                    string message = Request.Form["message"];
                    string volunteer = Request.Form["volunteer"];


                    // הגדרת הטופס
                    edit = "<form name='regForm' id='regForm' method='post' action='AdminUpdateUser.aspx'>";    
                    edit += "שם פרטי <label class='err'>*</label><br /><input type ='text' name='firstName' id='firstName' value=" + firstName + " />";           
                    edit += "<br />שם משפחה<label class='err'>*</label> <br /><input type ='text' name='lastName' id='lastName' value=" + lastName + " />";
                    edit += "<br />דואר אלקטרוני <label class='err'>*</label><br /><input type ='text' name='userMail' id='userMail' value=" + userMail + " readonly />"; //לא ניתן לשנות כדי לא לעשות בעיות בבסיס הנתונים                   
                    edit += "<br />סיסמה<label class='err'>*</label> <br /><input type ='password' name='userpassword' id='userpassword' value=" + userpassword + " />"; ;                
                    edit += "<br />טלפון <label class='err'>*</label><br /><input type ='text' name='userPhone' id='userPhone' value=" + userPhone + " />";                 
                    edit += "<br />מין<label class='err'>* </label>";
                    edit += "<table >";
                    edit += "<tr>";
                    edit += "<td><input type='radio' id ='male' name='userGender' value ='male' " + IsChecked(userGender, "male") + " /> </td>";
                    edit += "<td>זכר</td>";
                    edit += "</tr>";
                    edit += "<tr>";
                    edit += "<td><input type='radio' id ='female' name='userGender' value ='female' " + IsChecked(userGender, "female") + " /></td>";
                    edit += "<td>נקבה</td>";
                    edit += "</tr>";
                    edit += "</table>";
                    edit += "<table border='0' class='checkBox'>";
                    edit += "<tr>";
                    edit += "<td><input type='checkbox' id ='act1' name='userAgreements' value ='mailAds' " + IsCBChecked("mailAds", userAgreements) + "  /></td>";
                    edit += "<td>ברצוני לקבל מייל פרסומי בנוגע לחופי הים</td>";
                    edit += "</tr>";
                    edit += "<tr>";
                    edit += "<td><input type='checkbox' id ='act2' name='userAgreements' value ='mailVolunteer' " + IsCBChecked("mailVolunteer", userAgreements) + " /></td>";
                    edit += "<td>ברצוני לקבל פרטים בנוגע התנדבויות בחופי הים</td>";
                    edit += "</tr>";
                    edit += "</table>";
                    edit += "<select name='volunteer' id ='volunteer'>";
                    edit += "<option value ='often' "+ IsSelected(volunteer, "often") +"> מתנדב לעיתים קרובות  </option>";
                    edit += "<option value ='sometimes' "+ IsSelected(volunteer, "sometimes") +">מתנדב לעיתים רחוקות  </option>";
                    edit += "<option value ='never' "+ IsSelected(volunteer, "never") +"> לא מתנדב </option>";
                    edit += "</select>";
                    edit += "<br />";
                    edit += "<textarea  name ='message' id ='message' rows='5' cols='15'>"+message +"</textarea>";
                    edit += "<br />";
                    edit +="  <input type ='submit' id = 'submit' name = 'submit' value = 'עדכן' class='buttons' /> ";
                    edit += "</form>";
                }
                else // כניסה לא תקינה לדף העדכון - אין שדה מפתח דואל
                {
                    Response.Redirect("AdminHomePage.aspx");
                }
            }
            else // משתמש לא מורשה
            {
                Response.Redirect("AdminLogin.aspx");
            }
        }

        private string IsSelected(string distrinct, string currentValue)
        {
            if (currentValue == distrinct)
                return " selected";
            return "";
        }

        private string IsChecked(string gender, string currentValue)
        {
            if (currentValue == gender)
                return " checked";
            return "";
        }

        private string IsCBChecked(string color, string savedColors)
        {
            if (savedColors.IndexOf(color) != -1)
                return " checked";
            return "";
        }
    }
}
    

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class UpdateUser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["isAdmin"] != null) // הדף זמין רק למנהל האתר
            {
                string dbFileName = "beachPollutionDB.accdb";

                if (Request.Form["submit"] != null)
                {
                    // שאילת נתונים מהטופס
                    string userMail = Request.Form["userMail"];
                    string userpassword = Request.Form["userpassword"];
                    string firstName = Request.Form["firstName"];
                    string lastName = Request.Form["lastName"];
                    string userPhone = Request.Form["userPhone"];
                    string userGender = Request.Form["userGender"];
                    string userAgreements = Request.Form["userAgreements"];
                    string volunteer = Request.Form["volunteer"];

                    // עדכון הפרטים
                    string sql = "UPDATE tbl_users SET";
                    sql += "  firstName='" + firstName + "'";
                    sql += ", lastName='" + lastName + "'";
                    sql += ", userpassword='" + userpassword + "'";
                    sql += ", volunteer='" + volunteer + "'";
                    sql += ", userGender='" + userGender + "'";
                    sql += ", userPhone='" + userPhone + "'";
                    sql += ", userAgreements='" + userAgreements + "'";
                    sql += " WHERE userMail='" + userMail + "'";

                    MyAdoHelper.DoQuery(dbFileName, sql);

                    Response.Redirect("AdminHomePage.aspx");// הפנייה לדף
                }
            }
            else // אם המנהל לא מחובר
                Response.Redirect("AdminLogin.aspx"); // הפנייה לדף
        }
    }
    
}
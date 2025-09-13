using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class Form : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Form["submit"] != null)
            {
                string sql;
                string dbFileName = "BeachPollutionDB.accdb";

                //--- שליפת ערכי השדות מתוך טופס ההרשמה המלא
                string userMail = Request.Form["userMail"];
                string userpassword = Request.Form["userpassword"];
                string firstName = Request.Form["firstName"];
                string lastName = Request.Form["lastName"];
                string userPhone = Request.Form["userPhone"];
                string userBDay = Request.Form["userBDay"];
                string userGender = Request.Form["userGender"];

                string userAgreements = Request.Form["userAgreements"];
                string message = Request.Form["message"];
                string volunteer = Request.Form["volunteer"];

                

                //בדיקה האם קיימת רשומה בטבלה עם אותם שדות מפתח
                sql = "SELECT * FROM tbl_users WHERE userMail = '" + userMail + "'"; 

                if (MyAdoHelper.IsExist(dbFileName, sql))
                {
                    Response.Redirect("form.aspx?code=1"); //GET
                }
                else
                {
                    //ניתן לשמור את פרטי המשתמש בבסים הנתונים
                    sql = "INSERT INTO tbl_users ";
                    sql += "(userMail, userpassword, firstName, lastName, userPhone, userBDay, userGender, userAgreements, message,volunteer) ";
                    sql += "VALUES (";
                    sql += "'" + userMail + "'";
                    sql += ",'" + userpassword + "'";
                    sql += ",'" + firstName + "'";
                    sql += ",'" + lastName + "'";
                    sql += ",'" + userPhone + "'";

                    sql += ",'" + userBDay + "'";
                    sql += ",'" + userGender + "'";
                    sql += ",'" + userAgreements + "'";

                    sql += ",'" + message + "'";
                    sql += ",'" + volunteer + "'";
                    sql += ")";

                    Session["userName"] = firstName;
                    MyAdoHelper.DoQuery(dbFileName, sql);
                    Response.Redirect("HomePage.aspx");
                }
            }
        }
    }
}
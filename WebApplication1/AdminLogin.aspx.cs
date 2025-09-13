using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class AdminLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Form["submit"] != null)
            {
                string sql, firstName;
                string dbFileName = "BeachPollutionDB.accdb";
                string userMail = Request.Form["userMail"];
                string userpassword = Request.Form["userpassword"];

                //בדיקה האם קיימת רשומה בטבלה עם אותם ערכים בשדות דואל וסיסמה
                sql = "SELECT * FROM tbl_admins WHERE userMail = '" + userMail + "' AND userpassword = '" + userpassword + "'";

                // שליפת השם הפרטי של המשתמש מתוך הרשומה במידה ונמצאה התאמה בבסיס הנתונים
                firstName = MyAdoHelper.GetItemRowData(dbFileName, sql, 2);

                if (firstName != "") //הצלחה
                {
                    Session["userName"] = firstName;
                    Session["isAdmin"] = "is";
                    Response.Redirect("AdminHomePage.aspx?"); //ניתוב לדף הבית
                }
                else //כשלון
                {
                    Response.Redirect("AdminLogin.aspx?code2=1");//לזמן פעולה כשקוד =1 
                }
            }
        }
    }
}
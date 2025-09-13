using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class AdminHomePage : System.Web.UI.Page
    {
        public string adm = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["isAdmin"] != null) // הדף זמין רק למנהל האתר
            {
                string dbFileName = "BeachPollutionDB.accdb";
                string userGender = Request.Form["userGender"];
                string userAgreements = Request.Form["userAgreements"];


                // בניית שאילתת החיפוש בהתאם לקריטריונם שנבחרו
                string sql = "SELECT * FROM tbl_users";
                bool sqlChanged = false;

                if (userGender != null)
                {
                    sql += " WHERE userGender ='" + userGender + "'";
                    sqlChanged = true;
                }


                if (userAgreements != null)
                {
                    if (sqlChanged)
                        sql += " AND (userAgreements ='" + userAgreements + "' OR userAgreements ='mailAds,mailVolunteer')";
                    else
                        sql += " WHERE userAgreements ='" + userAgreements + "' OR userAgreements ='mailAds,mailVolunteer'";
                }

                // בניית הטבלה עם נתוני המשתמשים
                DataTable table = MyAdoHelper.ExecuteDataTable(dbFileName, sql);
                int length = table.Rows.Count;
                if (length > 0)
                {
                    adm += "<table class='styled-table'>";
                    adm += "<thead><tr>";
                    adm += "<th>דואר אלקטרוני</th>";
                    adm += "<th>סיסמה</th>";
                    adm += "<th>שם פרטי</th>";
                    adm += "<th>שם משפחה</th>";
                    adm += "<th>מספר טלפון</th>";
                    adm += "<th>תאריך לידה</th>";
                    adm += "<th>מין</th>";
                    adm += "<th>הרשאות</th>";
                    adm += "<th>הצעה</th>";
                    adm += "<th>סטטוס התנדבות</th>";
                    adm += "<th colspan='2'>פעולות</th>";
                    adm += "</tr></thead>";
                    adm += "<tbody>";

                    for (int i = 0; i < length; i++) // הכנסת הנתונים לטבלה - כל איטרציה היא רשומה מבסיס הנתונים של משתמש רשום
                    {
                        adm += "<tr>";
                        adm += "<form method='post' action='AdminEditUser.aspx'>";

                        adm += "<td><input type='text' class='inputToLabelLarge' name='userMail'     value='" + table.Rows[i]["userMail"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='userpassword'      value='" + table.Rows[i]["userpassword"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='firstName'    value='" + table.Rows[i]["firstName"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='lastName'    value='" + table.Rows[i]["lastName"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='userPhone'    value='" + table.Rows[i]["userPhone"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='userBDay' value='" + table.Rows[i]["userBDay"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='userGender'   value='" + table.Rows[i]["userGender"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='userAgreements'   value='" + table.Rows[i]["userAgreements"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='message' value='" + table.Rows[i]["message"] + "' readonly/></td>";
                        adm += "<td><input type='text' class='inputToLabel'      name='volunteer' value='" + table.Rows[i]["volunteer"] + "' readonly/></td>";
                        adm += "<td><input type='image' id='submitUpdate' name='submitUpdate' src='/Images/update.png' width='30' height='25' alt='עדכון פרטי משתמש'  class='DBimg'/></td>";

                        adm += "<td><a href='AdminDeleteUser.aspx?userMail=" + table.Rows[i]["userMail"] + "'><img src='/Images/delete.png' width='30' height='25' alt='מחיקת משתמש מבסיס הנתונים' class='DBimg'/></a></td>";

                        adm += "</form>";
                        adm += "</tr>";
                    }
                    adm += "</tbody></table>";
                }
                else
                {
                    adm = "אין ערכים תואמים לחיפוש";
                }
            }
            else // משתמש לא מורשה
            {
                Response.Redirect("AdminLogin.aspx");
            }
        }
    }
}
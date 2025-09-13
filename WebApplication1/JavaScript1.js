function validateForm()
{
    
    resetForm();
    var valid = true;
    if (!nameVal("firstName", "firstNameError1"))
    {
        valid = false;
        
        
    }

    if (!nameVal("lastName", "lastNameError1"))
    {
        valid = false;
        
        
    }
    if (!validateMail())
    {
        valid = false;
        
    }
    if (!validatePhone()){
        valid = false;
        
    }
    if (!validatePwd()) {
        valid = false;
        
    } 
    if (!validateDate()) {
        valid = false;

    }  
    if (!validateGender()) {
        valid = false;

    }

    return valid;
    
}
function nameVal(inputID, errorID) {

    var name = document.getElementById(inputID).value;

    if (!isNotEmpty(name, errorID)) {

        return false;

    }
    if (!isHebrew(name, errorID)) {

        return false;

    }
    if (name == "אורח") {
        document.getElementById(errorID).innerHTML = "<br/>שם לא יכול להיות אורח";
        return false;
    }

    document.getElementById(errorID).innerHTML = "<br/>מצויין";
    return true;


}

function validateMail() {
    
    var value = document.getElementById("userMail").value;
    var valid = true;
    var periodInIt = false;
    var shtordelInIt = false;
    

    
    if (!isNotEmpty(value, "userMailErr1")) {

        return false;

    }
    
    for (var tav = 1;tav<value.length-1; tav++)
    {
        
        
        if (value[tav] == '.') {
            
            periodInIt = true;
            
        }
        else if (value[tav] == '@')
            shtordelInIt = true;
    }
    
    if (!shtordelInIt || (value[0] == '@' || value[value.length - 1] == '@')) {
        
        document.getElementById("userMailErr1").innerHTML = "<br/> התו '@' חייב להופיע באמצע הדואל בלבד";
        valid = false;
    }
    if (!periodInIt || (value[0] == '.' || value[value.length - 1] == '.')) {
        document.getElementById("userMailErr2").innerHTML = "<br/>התו '.' חייב להופיע באמצע הדואל בלבד ";
        valid = false;
    }
    if (valid)
        document.getElementById("userMailErr1").innerHTML = "<br/>מצויין";
    return valid;
}

function validatePhone()
{
    var phone = document.getElementById("userPhone").value;
    var valid = true;
    
    if (!isNotEmpty(phone, "userPhoneErr1")) {

        return false;

    }
    if (phone.length < 10 || phone.length > 11) {
        document.getElementById("userPhoneErr1").innerHTML = "<br/>מספר הטלפון חייב להכיל בין 10 ל- 11 תווים";
        valid = false;
    }
    if (phone[0] != 0) {
        document.getElementById("userPhoneErr2").innerHTML = "<br/>הספרה הראשונה במספר הטלפון חייבת להיות 0";
        valid = false;
    }
    if (phone.indexOf("-") != 2 && phone.indexOf("-")!=3) {
        document.getElementById("userPhoneErr3").innerHTML = "<br/>מספר הטלפון חייב להכיל מקף במקום השלישי או רביעי";
        valid = false;
    }
    if (phone.length > 0) {
        for (var i = 0; i < phone.length; i++) {
            if (!((phone[i] >= "0" && phone[i] <= "9")) && phone[i] != "-") {
                document.getElementById("userPhoneErr4").innerHTML = "<br/>מספר הטלפון חייב להכיל ספרות / מקף בלבד";
                valid = false;
            }
        }
    }
    else
        document.getElementById("userPhoneErr4").innerHTML = "<br/>מספר הטלפון חייב להכיל ספרות / מקף בלבד";
    if (valid)
        document.getElementById("userPhoneErr1").innerHTML = "<br/>מצויין";
    return valid;
}
function validatePwd()
{
    var pwd = document.getElementById("userpassword").value;
    var upp = false, low = false, num = false;
    var valid = true;
    
    if (!isNotEmpty(pwd, "userPwdErr1")) {
        
        valid = false;
        

    }
    if (isNotEmpty(pwd, "userPwdErr1")) {
        if (pwd.length < 6) {

            document.getElementById("userPwdErr1").innerHTML = "<br/>הסיסמה חייבת להכיל לפחות 6 תווים";
            valid = false;
            
        }
        for (var i = 0; i < pwd.length; i++) {
            if (pwd[i] >= 'a' && pwd[i] <= 'z') {
                low = true;
            }
            else if (pwd[i] >= 'A' && pwd[i] <= 'Z') {
                upp = true;
            }
            else if (pwd[i] >= '0' && pwd[i] <= '9') {
                num = true;
            }

        }
        if (!num) {
            document.getElementById("userPwdErr2").innerHTML = "<br/>חייב ספרה";
            valid = false;
        }
        if (!low) {
            document.getElementById("userPwdErr3").innerHTML = "<br/>חייב אות אנגלית קטנה";
            valid = false;
        }
        if (!upp) {
            document.getElementById("userPwdErr4").innerHTML = "<br/>חייב אות אנגלית גדולה";
            valid = false;
        }
        if (valid)
            document.getElementById("userPwdErr1").innerHTML = "<br/>מצויין";
        return valid;
    }
}
function validateDate() {
    var bDay = document.getElementById("userBDay").value; //YYYY-MM-DD
    if (!isNotEmpty(bDay, "userBDayErr")) {

        return false;

    }
    var birthday = bDay.split("-");
    
    var year = birthday[0];

    if (year > 2023)
    {
        document.getElementById("userBDayErr").innerHTML = "<br/>תאריך לא יכול להיות שנת 2024 או יותר";
        return false;
    }
    
    document.getElementById("userBDayErr").innerHTML = "<br/>מצויין";
    return true;
}
function validateGender()
{
    
    
    if (!(document.getElementById("male").checked || document.getElementById("female").checked)) {
        
        document.getElementById("genderErr").innerHTML = "שדה זה לא יכול להיות ריק";
        return false;
    }
    return true;
}
function isNotEmpty(value, errorID)
{
    if (value.length == 0) {
        document.getElementById(errorID).innerHTML = "<br/>שדה זה לא יכול להיות ריק";
        return false;
    }
    return true;
}

function isHebrew(value, errorID)
{
    for (var i = 0; i < value.length; i++) {
        if (!(value[i] >= 'א' && value[i] <= "ת")) {
            document.getElementById(errorID).innerHTML = "<br/>לא כל התוים שהוכנסו הם בעברית";
            return false;
        }
    }
    
    return true;
}
function resetForm() {
    document.getElementById("ExistErr").innerHTML ="";
    document.getElementById("userPhoneErr1").innerHTML = "";
    document.getElementById("userPhoneErr2").innerHTML = "";
    document.getElementById("userPhoneErr3").innerHTML = "";
    document.getElementById("userPhoneErr4").innerHTML = "";
    document.getElementById("userMailErr1").innerHTML = "";
    document.getElementById("userMailErr2").innerHTML = "";
    document.getElementById("firstNameError1").innerHTML = "";
    document.getElementById("lastNameError1").innerHTML = "";
    document.getElementById("userPwdErr1").innerHTML = "";
    document.getElementById("userPwdErr2").innerHTML = "";
    document.getElementById("userPwdErr3").innerHTML = "";
    document.getElementById("userPwdErr4").innerHTML = "";
    document.getElementById("userBDayErr").innerHTML = "";
    document.getElementById("genderErr").innerHTML = "";
    
}



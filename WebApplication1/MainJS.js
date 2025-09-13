function validateForm()
{
    
    return (NameVal("firstName", "firstNameError1") && NameVal("lastName", "lastNameError1"));
}
function NameVal(inputID, errorID)
{
    var val = true;
    var name = document.getElementById(inputID).value;
    for (var i = 0; i < name.length; i++)
    {
        if (!(name[i] >= 'א' && name[i] <= "ת"))
        {
            val = false;
            document.getElementById(errorID).innerHTML = "לא כל האותיות שהוכנסו הן בעברית";
        }
    }
    if (name.length == 0)
    {
        val = false;
        document.getElementById(errorID).innerHTML = "שדה זה לא יכול להיות ריק";
    }
    if (val)
        document.getElementById(errorID).innerHTML = "מצויין";
    return(val)
    

}

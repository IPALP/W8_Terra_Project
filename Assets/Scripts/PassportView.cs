using UnityEngine;
using TMPro;
public class PassportView : MonoBehaviour
{
    public TMP_Text text;

    public void Fill(EntrantData e)
    {
        text.text = "PASSPORT\n"+ e.country.ToUpper()+"\n\n"+e.lastName.ToUpper()+", "+e.firstName+"\n"+"Born: "+ e.birthDate.ToString("dd.MM.yyyy") + "\n"+"No: "+e.passportNumber+"\n"+"Expires: "+ e.passportExpiry.ToString("dd.MM.yyyy");
    }
}

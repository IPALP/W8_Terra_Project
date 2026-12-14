using System;
[Serializable]
public class EntrantData
{
    public string firstName;
    public string lastName;
    public string country;
    public string passportNumber;
    public DateTime birthDate;
    public DateTime passportExpiry;

    public string FullName => firstName+" "+lastName;
}
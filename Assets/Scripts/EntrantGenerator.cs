using UnityEngine;

public class EntrantGenerator
{
    static readonly string[]
    firstNames = {"Andrei", "Mila", "Tomas", "Irina", "Pavel", "Elena", "Viktor", "Ana", "Radu","Katya","Jan","Sofia"};
    static readonly string[]
    lastNames = {"Novak", "Petrescu", "Kovac","Ivanova","Horvat","Dragan","Lazar","Volkova","Marek", "Szabo", "Popa","Kral"};
    public static readonly string[] 
    countries = {"Velmora", "Dravnia", "Korvany", "Selesk", "Ostrelia"};

    public static EntrantData Generate(System.DateTime today)
    {
        EntrantData e =new EntrantData();
        e.firstName = Pick(firstNames);
        e.lastName = Pick(lastNames);
        e.country = Pick(countries);
        e.passportNumber = RandomPassportNumber();
        e.birthDate = today.AddDays(-Random.Range(18*365, 70*365));
        e.passportExpiry = today.AddDays(Random.Range(30,5*365));
        return e;
    }
    public static string Pick(string[] options)
    {
        return options[Random.Range(0, options.Length)];
    }

    public static string RandomPassportNumber()
    {
        const string letters = "ABCDEFGJKLMNOPRSTUVWXYZ";
        string s = "";
        s+=letters[Random.Range(0, letters.Length)];
        s+=letters[Random.Range(0, letters.Length)];
        s+=Random.Range(100000,1000000);
        return s;
    }
}

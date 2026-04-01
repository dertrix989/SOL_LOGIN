

using LIB_BDD_LOGIN_JSON;

using LIB_WPF_BOITE_LOGIN;

using System.Windows;

namespace TEST_LIB_WPF_LOGIN;

internal class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var app = new Application();



        var Bdd = new BDD_LOGIN_JSON();
        Bdd.Ajoute_Compte("Admin", "Admin123!", 500);
        Bdd.Ajoute_Compte("Guest", "", 0);


        BOITE_LOGIN Boite = new BOITE_LOGIN();
        Boite.ShowDialog();
        var User = Boite.Compte_Authentifie;
        if (User!=null)         Console.WriteLine(User.Id);
        else Console.WriteLine("Opération annulée");

    }
}

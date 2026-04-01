using LIB_BDD_LOGIN_JSON;


using System.Threading.Channels;

namespace TEST_LIB_BDD_LOGIN_JSON;

internal class Program
{

    static void Test_Ajout_Admin()
    {
        Console.WriteLine("Test_Ajout_Admin");
        BDD_LOGIN_JSON Bdd = new BDD_LOGIN_JSON();

        var Nouveau = Bdd.Ajoute_Compte("Admin", "Admin123!", 500);
        if (Nouveau != null) Console.WriteLine($"Add : {Nouveau.Id} {Nouveau.Username} {Nouveau.Role}");
        else Console.WriteLine("Impossible d'ajouter le user ADMIN");
    }
    //--------------------

    static void Test_Ajout_User_1()
    {
        Console.WriteLine("Test_Ajout_User_1");

        BDD_LOGIN_JSON Bdd = new BDD_LOGIN_JSON();

        var Nouveau = Bdd.Ajoute_Compte("User1", "toto", 500);
        if (Nouveau != null) Console.WriteLine($"Add : {Nouveau.Id} {Nouveau.Username} {Nouveau.Role}");
        else Console.WriteLine("Impossible d'ajouter le user User1");
    }
    //--------------------
    static void Test_Ajout_Suppression_User_1()
    {
        Console.WriteLine("Test_Ajout_Suppression_User_1");

        BDD_LOGIN_JSON Bdd = new BDD_LOGIN_JSON();

        var user1 = Bdd.Cherche_Compte("User1");


        if (user1 != null) {
            Console.WriteLine($"delete : {user1.Id} {user1.Username} {user1.Role}");
            Bdd.Supprime_Compte(user1.Id);
        } else Console.WriteLine("Impossible de supprimer le user User1");
    }

    //--------------------
    static void Test_Ajout_Changer_MDP_User_1(string P_MDP)
    {
        Console.WriteLine("Test_Ajout_Chanhger_MDP_User_1");

        BDD_LOGIN_JSON Bdd = new BDD_LOGIN_JSON();

        var user1 = Bdd.Cherche_Compte("User1");


        if (user1 != null) {
            Console.WriteLine($"Cahnger : {user1.Id} {user1.Username} {user1.Role}");
            Bdd.Change_Mot_De_Passe(user1.Id, P_MDP);
        } else Console.WriteLine("Impossible de changer le MDP le user User1");
    }

    
    static void Test_Login_User_1(string P_MDP)
    {
        Console.WriteLine("Test_Login");

        BDD_LOGIN_JSON Bdd = new BDD_LOGIN_JSON();

        var User = Bdd.Login("User1", P_MDP);
        if (User != null) Console.WriteLine($"{User.Id} {User.Username} {User.Role}");
        else Console.WriteLine("Login User1 impossible");

    }


    static void Main(string[] args)
    {

        Test_Ajout_Admin();
        Test_Ajout_Admin();

        Test_Ajout_User_1();
        Test_Ajout_User_1();
        Test_Login_User_1("toto");

        Test_Ajout_Suppression_User_1();
        Test_Ajout_Suppression_User_1();

        Test_Ajout_Changer_MDP_User_1("AAA");
        Test_Login_User_1("AAA");

        Test_Ajout_Changer_MDP_User_1("BBB");
        Test_Login_User_1("AAA");



        //BDD_LOGIN_JSON Bdd = new BDD_LOGIN_JSON();

        ////var Nouveau = Bdd.Ajoute_Compte("Admin", "Admin123!", 500);
        ////if (Nouveau != null) Console.WriteLine($"{Nouveau.Id} {Nouveau.Username} {Nouveau.Role}");
        ////else Console.WriteLine("Impossible d'ajouter le user ADMIN");

        //var Nouveau = Bdd.Ajoute_Compte("User1", "toto!", 0);
        //if (Nouveau != null) Console.WriteLine($"{Nouveau.Id} {Nouveau.Username} {Nouveau.Role}");
        //else Console.WriteLine("Impossible d'ajouter le user User1");

        ////var OK=  Bdd.Ajoute_Compte("User1", "toto", 1);
        //// Console.WriteLine(OK);

        //// OK = Bdd.Ajoute_Compte("User1", "toto", 1);
        //// Console.WriteLine(OK);


        //var compte = Bdd.Cherche_Compte("User1");
        //if (compte == null) Console.WriteLine("Le compte n'existe pas");

        //Bdd.Change_Mot_De_Passe(compte.Id, "AAAA");

        //var User = Bdd.Login("User1", "AAAA");
        //if (User != null) Console.WriteLine($"{User.Id} {User.Username} {User.Role}");
        //else Console.WriteLine("Login impossible");

        //Bdd.Supprime_Compte(User.Id);

        //compte = Bdd.Cherche_Compte("User1");
        //if( compte==null) Console.WriteLine("Le compte n'existe pas");

        ////var User = Bdd.Login("User1", "toto");
        ////if (User != null) Console.WriteLine($"{User.Id} {User.Username} {User.Role}");
        ////else Console.WriteLine("Login impossible");

        //// User = Bdd.Login("Admin", "Admin123!");
        ////if (User != null) Console.WriteLine($"{User.Id} {User.Username} {User.Role}");
        ////else Console.WriteLine("Login impossible");


        ////User = Bdd.Login("User1", "toto!");
        ////if (User != null) Console.WriteLine($"{User.Id} {User.Username} {User.Role}");
        ////else Console.WriteLine("Login impossible");

        ////User = Bdd.Login("User10", "toto!");
        ////if (User != null) Console.WriteLine($"{User.Id} {User.Username} {User.Role}");
        ////else Console.WriteLine("Login impossible");

    }
}
 
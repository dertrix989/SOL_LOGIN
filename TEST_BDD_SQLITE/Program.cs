
using LIB_BDD_SQLITE;

namespace TEST_BDD_SQLITE;

internal class Program
{
    static void Main(string[] args)
    {
        BDD_SQLITE Base = new BDD_SQLITE();


        var compte = Base.Cherche_Compte("Toto");



        Console.WriteLine(compte.Password);
    }
}

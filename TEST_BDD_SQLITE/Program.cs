
using LIB_BDD_SQLITE;

namespace TEST_BDD_SQLITE;

internal class Program
{
    static void Main(string[] args)
    {
        BDD_SQLITE Base = new BDD_SQLITE();



        var comptes = Base.Get_All_Comptes();

        foreach (var compte in comptes)
        {
            Console.WriteLine(compte.Username);

        }





    }
}

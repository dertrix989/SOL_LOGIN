using CRYPTO;

namespace TEST_CRYPTO;

internal class Program
{
    static void Main(string[] args)
    {

        //var Info = CRYPTO.CRYPTO.Hasher("coucou");

        // Console.WriteLine("Hash : "+ Info.Hash);
        // Console.WriteLine("Sel  : "+ Info.Sel);

        // Console.WriteLine();

        // var resultat = CRYPTO.CRYPTO.Calcul_Hash(Info.Sel, "coucou");

        // Console.WriteLine("Resulat : "+resultat);

        // Console.WriteLine();

        // bool OK = CRYPTO.CRYPTO.Verification(Info.Sel, Info.Hash, "coucou");
        // Console.WriteLine(OK);

        // OK = CRYPTO.CRYPTO.Verification(Info.Sel, Info.Hash, "coucoux");
        // Console.WriteLine(OK);

        var Data = CRYPTO.CRYPTO.Chiffrer("coucou");
        Console.WriteLine(Convert.ToBase64String(Data));

        Console.WriteLine();
        var chaine = CRYPTO.CRYPTO.Dechiffrer(Data);
        Console.WriteLine(chaine);




    }
}

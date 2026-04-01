using System.Security.Cryptography;
using System.Text;

namespace CRYPTO;

public static class CRYPTO
{
    const int ITERRATIONS = 1_000_000;

    public static (string Sel, string Hash) Hasher(string P_Message)
    {

        var Le_Sel = RandomNumberGenerator.GetBytes(64);
        var Le_Hash= Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(P_Message), 
                                               Le_Sel, ITERRATIONS, HashAlgorithmName.SHA512, 64);


        var Sel_Chaine = Convert.ToBase64String(Le_Sel);
        var Hash_Chaine = Convert.ToBase64String(Le_Hash);

        return (Sel_Chaine, Hash_Chaine);
    }
    //---------------------------------------------

    public static string Calcul_Hash(string  P_Sel, string P_Message)
    {
        var Le_Sel = Convert.FromBase64String(P_Sel);

        var Le_Hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(P_Message),
                                              Le_Sel, ITERRATIONS, HashAlgorithmName.SHA512, 64);

        var Hash_Chaine = Convert.ToBase64String(Le_Hash);
        return Hash_Chaine;
    }

    //---------------------------------------------

    public static bool Verification(string P_Sel, string P_Hash, string P_Message)
    {
        var Hash_Calcule = Calcul_Hash(P_Sel, P_Message);

        return (Hash_Calcule == P_Hash);
    }
    //---------------------------------------------


    public static byte[] Chiffrer (string P_Data)
    {

        var Data = Encoding.UTF8.GetBytes(P_Data);

        var Data_Chifrees= ProtectedData.Protect(Data, null, DataProtectionScope.LocalMachine);

        return Data_Chifrees;

    }

    //---------------------------------------------

    public static string Dechiffrer(byte[] P_Data)
    {
        var Data = ProtectedData.Unprotect(P_Data, null, DataProtectionScope.LocalMachine);

        var Data_Chaine = Encoding.UTF8.GetString(Data);

        return Data_Chaine;

    }
}

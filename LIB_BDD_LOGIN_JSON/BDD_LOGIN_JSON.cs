using System.Text.Json;

namespace LIB_BDD_LOGIN_JSON;


//=================================
public class BDD_LOGIN_JSON
{

    const string NOM_FICHIER_BASE = "Login.dat";

    List<COMPTE> Les_Comptes;
    //----------------------------------------
    public BDD_LOGIN_JSON()
    {
        if (File.Exists(NOM_FICHIER_BASE) != true) {         
            Les_Comptes = new List<COMPTE>();
        } else {
            try {
               // var Data_Json = File.ReadAllText(NOM_FICHIER_BASE);

                var Data_Chiffrees = File.ReadAllBytes(NOM_FICHIER_BASE);
                var Data_Json = CRYPTO.CRYPTO.Dechiffrer(Data_Chiffrees);

                Les_Comptes = JsonSerializer.Deserialize<List<COMPTE>>(Data_Json);
            } catch(Exception ) {
                Les_Comptes = new List<COMPTE>();
            }
        }
    }
    //-------------------------------------
    
    public COMPTE_DTO Ajoute_Compte( string P_Username, string P_Pasword, int P_Role )
    {
        var Trouve = Cherche_Compte(P_Username);
        if (Trouve == null) {

            var Info = CRYPTO.CRYPTO.Hasher(P_Pasword);

            var Nouveau = new COMPTE() {
                Id = Guid.NewGuid(),
                Username = P_Username,
                Password = Info.Hash,
                Salt = Info.Sel,
                Role = P_Role
            };

            Les_Comptes.Add(Nouveau);

            Sauvegarde_Fichier();

            return Nouveau.To_Dto();
        }

        return null;
    }
    //-------------------------------------
    public bool Supprime_Compte(Guid P_Id)
    {
        var Trouve = Cherche_Compte(P_Id);
        if (Trouve == null) return false;
        Les_Comptes.Remove(Trouve);
        Sauvegarde_Fichier();
        return true;
    }

    //----------------------------------------
    public COMPTE Cherche_Compte(string P_Username)
    {   
        foreach (var Un_Element in Les_Comptes) {
            if (Un_Element.Username == P_Username) return Un_Element;
        }
        return null;
    }
    //----------------------------------------
    public COMPTE Cherche_Compte(Guid P_Id)
    {
        foreach (var Un_Element in Les_Comptes) {
            if (Un_Element.Id == P_Id) return Un_Element;
        }
        return null;
    }
    //-------------------------------------
    public bool Change_Mot_De_Passe(Guid P_Id, string P_Password)
    {
        var Trouve = Cherche_Compte(P_Id);
        if (Trouve == null) return false;

        var Info = CRYPTO.CRYPTO.Hasher(P_Password);
        Trouve.Password = Info.Hash;
        Trouve.Salt = Info.Sel;
        Sauvegarde_Fichier();
        return true;
    }

    //-------------------------------------
    private void Sauvegarde_Fichier()
    {
        var Data_Json = JsonSerializer.Serialize(Les_Comptes);

        var Data_Chiffree = CRYPTO.CRYPTO.Chiffrer(Data_Json);
        File.WriteAllBytes(NOM_FICHIER_BASE, Data_Chiffree);

       // File.WriteAllText(NOM_FICHIER_BASE, Data_Json);
    }
    //-------------------------------------

    public COMPTE_DTO Login(string P_Username, string P_Password)
    {
        var Compte_Trouve = Cherche_Compte(P_Username);
        if (Compte_Trouve!=null) {

            var Login_OK = CRYPTO.CRYPTO.Verification(Compte_Trouve.Salt, Compte_Trouve.Password, P_Password);

            if (Login_OK) return Compte_Trouve.To_Dto();
            else return null;
        }

        return null;

    }
    //-------------------------------------
    public void Ajoute_Comptes_Par_Defaut()
    {
        Ajoute_Compte("Admin", "Admin123!", 500);
        Ajoute_Compte("Guest", "", 0);

    }
}

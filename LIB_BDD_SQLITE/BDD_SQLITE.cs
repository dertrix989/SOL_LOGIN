using Dapper;
using Microsoft.Data.Sqlite;

namespace LIB_BDD_SQLITE
{   
    public class BDD_SQLITE
    {
        const string NOM_BASE = "Login.db";
        string Chaine_Connexion;


        public BDD_SQLITE()
        {
            // verifier l'existence du fichier


            var Existe = File.Exists(NOM_BASE);
            if (Existe == false)
            {
                var Le_Fichier = File.Create(NOM_BASE);

                Le_Fichier.Close();
            }

            /// creation chaine de connexion

            var constructeur_chaine =  new SqliteConnectionStringBuilder();

            constructeur_chaine.DataSource = NOM_BASE;

            Chaine_Connexion = constructeur_chaine.ConnectionString;

            Creation_Table();
       
        }

        public void Creation_Table()
        {
            string SQL = @"CREATE TABLE IF NOT EXISTS COMPTES (
                        Id TEXT PRIMARY KEY,
                        Username TEXT,
                        Password TEXT,
                        Salt TEXT,
                        Role INTEGER)
                        ";

            using var Base = new SqliteConnection(Chaine_Connexion);

            Base.Execute(SQL);
        }

        public COMPTE Cherche_Compte(string P_Username)
        {
            string SQL = "SELECT * FROM COMPTES where Username = @USERNAME";

            using var Base = new SqliteConnection(Chaine_Connexion);

            var trouve = Base.QueryFirstOrDefault<COMPTE>(SQL, new { USERNAME = P_Username });

            return trouve;
        }
        //----------------------------------------
        public COMPTE Cherche_Compte(Guid P_Id)
        {
            string SQL = "SELECT * FROM COMPTES where Id = @ID";

            using var Base = new SqliteConnection(Chaine_Connexion);

            var trouve = Base.QueryFirstOrDefault<COMPTE>(SQL, new { ID = P_Id.ToString() });

            return trouve;
        }

        public COMPTE_DTO Ajoute_Compte(string P_Username, string P_Pasword, int P_Role)
        {
            string SQL = "SELECT * FROM COMPTES where Username = @USERNAME";

            using var Base = new SqliteConnection(Chaine_Connexion);

            var Trouve = Base.QueryFirstOrDefault<COMPTE>(SQL, new { USERNAME = P_Username });



            if (Trouve == null)
            {

                var Info = CRYPTO.CRYPTO.Hasher(P_Pasword);

                var Nouveau = new COMPTE()
                {
                    Id = Guid.NewGuid().ToString(),
                    Username = P_Username,
                    Password = Info.Hash,
                    Salt = Info.Sel,
                    Role = P_Role
                };

                SQL = "INSERT INTO COMPTES(Id, Username, Password, Salt, Role) " +
                    " values (@Id, @Username, @Password, @Salt, @Role)";

                Base.Execute(SQL, Nouveau);


                return Nouveau.To_Dto();
            }

            return null;
        }

        public bool Supprime_Compte(Guid P_Id)
        {
            string SQL = "SELECT * FROM COMPTES where Id = @ID";

            using var Base = new SqliteConnection(Chaine_Connexion);

            var trouve = Base.QueryFirstOrDefault<COMPTE>(SQL, new { ID = P_Id.ToString() });

            if (trouve == null) return false;

            else
            {
                SQL = "DELETE FROM COMPTES WHERE Id = @ID";

                Base.Execute(SQL, new { ID = P_Id.ToString() });

                return true;

            }
        }


        public bool Change_Mot_De_Passe(Guid P_Id, string P_Password)
        {
            string SQL = "SELECT * FROM COMPTES where Id = @ID";

            using var Base = new SqliteConnection(Chaine_Connexion);

            var trouve = Base.QueryFirstOrDefault<COMPTE>(SQL, new { ID = P_Id.ToString() });

            if (trouve == null) return false;

            else
            {
                var Info = CRYPTO.CRYPTO.Hasher(P_Password);

                SQL = "UPDATE COMPTES SET Password = @PASSWORD, Salt = @SALT WHERE Id = @ID";

                Base.Execute(SQL, new { PASSWORD = Info.Hash, SALT = Info.Sel, ID = P_Id.ToString() });
                return true;
            }

        }


        public COMPTE_DTO Login(string P_Username, string P_Password)
        {
            string SQL = "SELECT * FROM COMPTES where Username = @USERNAME";

            using var Base = new SqliteConnection(Chaine_Connexion);

            var trouve = Base.QueryFirstOrDefault<COMPTE>(SQL, new { USERNAME = P_Username });

            if (trouve != null)
            {

                var Login_OK = CRYPTO.CRYPTO.Verification(trouve.Salt, trouve.Password, P_Password);

                if (Login_OK) return trouve.To_Dto();
                else return null;
            }

            return null;

        }


        public List<COMPTE_DTO> Get_All_Comptes()
        {
            List<COMPTE_DTO> comptes_retournes = new List<COMPTE_DTO>();

            string SQL = "SELECT * FROM COMPTES";

            using var Base = new SqliteConnection(Chaine_Connexion);

            var comptes = Base.Query<COMPTE>(SQL);

            foreach (var compte in comptes)
            {
                comptes_retournes.Add(new COMPTE_DTO() { Id = Guid.Parse(compte.Id), 
                Role = compte.Role, Username = compte.Username });

            }

            return comptes_retournes;


        }



    }
}

using LIB_BDD_SQLITE;
using LIB_WPF_BOITE_LOGIN;

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IHM_LOGIN;
/// <summary>
/// Interaction logic for CADRE.xaml
/// </summary>
public partial class CADRE : Window
{

    COMPTE_DTO Compte_Actuel;
    bool Menu_Ouvert = false;
    public BDD_SQLITE Bdd;

    public CADRE()
    {
        InitializeComponent();

        // --- la première fois, juste pour créer une base avec deux utilisateurs

        Bdd = new BDD_SQLITE();

        
        Bdd.Ajoute_Compte("Admin", "Admin123!", 500);
        Bdd.Ajoute_Compte("Guest", "", 0);

        Compte_Actuel = null;
        Changer_Taille_Panel_Menu();
        Mise_A_jour_Texte_Info_User();
        Mise_A_Jour_Boutons_Login();

        Afficher_Menu_Fonction_Role();
    }
    //----------------------------
    private void Changer_Taille_Panel_Menu()
    {
        if (Menu_Ouvert==false) Zone_Menu.Width = 55;
        else Zone_Menu.Width = 140;
    }
    //----------------------------

    void Fermer_Menu()
    {
        Menu_Ouvert = false;
        Changer_Taille_Panel_Menu();
    }
    //----------------------------
    void Afficher_Menu_Fonction_Role()
    {
        if (Compte_Actuel==null)  {
            BTN_CPU.Visibility = Visibility.Hidden;
            BTN_CLOCK.Visibility = Visibility.Hidden;
            BTN_MAIL.Visibility = Visibility.Hidden;
            BTN_AJOUTER_COMPTE.Visibility = Visibility.Hidden;
            BTN_SUPPRIMER_COMPTE.Visibility = Visibility.Hidden;
            Fermer_Menu();
        }
        else {
            BTN_CPU.Visibility = Visibility.Visible;
            BTN_CLOCK.Visibility = Visibility.Visible;
            if (Compte_Actuel.Role == 500) { //Admin
                BTN_MAIL.Visibility = Visibility.Visible;
                BTN_AJOUTER_COMPTE.Visibility = Visibility.Visible;
                BTN_SUPPRIMER_COMPTE.Visibility = Visibility.Visible;
            } else {
                BTN_MAIL.Visibility = Visibility.Hidden;
                BTN_AJOUTER_COMPTE.Visibility = Visibility.Hidden;
                BTN_SUPPRIMER_COMPTE.Visibility = Visibility.Hidden;
            }
        }

    }
    //----------------------------

 
    //----------------------------
    private void Cadre_Loaded(object sender, RoutedEventArgs e)
    {
        Phase_Login();
    }
    //----------------------------

    void Phase_Login()
    {
      
        var Boite_Login = new BOITE_LOGIN();
        Boite_Login.Owner = this;
        Boite_Login.ShowDialog();
        if (Boite_Login.Compte_Authentifie != null) {
            Compte_Actuel = Boite_Login.Compte_Authentifie;
        }

        Mise_A_jour_Texte_Info_User();
        Mise_A_Jour_Boutons_Login();

        Afficher_Menu_Fonction_Role();
    }
    //----------------------

    void Mise_A_jour_Texte_Info_User()
    {
        if (Compte_Actuel != null) LBL_Info_User.Content = $"{Compte_Actuel.Username}  - [{Compte_Actuel.Id}]  -  (Role : {Compte_Actuel.Role})";
        else LBL_Info_User.Content = "Personne n'est acuellement connecté";
    }
    //----------------------
    void Mise_A_Jour_Boutons_Login()
    {
        if (Compte_Actuel != null) {
            BTN_Login.Visibility = Visibility.Hidden;
            BTN_Logout.Visibility = Visibility.Visible;
        } else {
            BTN_Login.Visibility = Visibility.Visible;
            BTN_Logout.Visibility = Visibility.Hidden;
        }
    }
    
    //----------------------

    private void BTN_Login_Click(object sender, RoutedEventArgs e)
    {
        Phase_Login();
    }
    //----------------------
    private void BTN_Logout_Click(object sender, RoutedEventArgs e)
    {
        Compte_Actuel = null;
        Mise_A_jour_Texte_Info_User();
        Mise_A_Jour_Boutons_Login();
        Zone_Application.Content = null;

        Afficher_Menu_Fonction_Role();
        Fermer_Menu();
    }
    //----------------------
    private void BTN_Expand_Click(object sender, RoutedEventArgs e)
    {
        Menu_Ouvert = ! Menu_Ouvert;
        Changer_Taille_Panel_Menu();
    }
    //----------------------
    private void BTN_MAIL_Click(object sender, RoutedEventArgs e)
    {
        Zone_Application.Content = new CTRL.CTRL_MAIL();
    }
    //----------------------
    private void BTN_CLOCK_Click(object sender, RoutedEventArgs e)
    {
        Zone_Application.Content = new CTRL.CTRL_CLOCK();
    }
    //----------------------
    private void BTN_CPU_Click(object sender, RoutedEventArgs e)
    {
        Zone_Application.Content = new CTRL.CTRL_CPU();
    }

    private void BTN_SUPPRIMER_COMPTE_Click(object sender, RoutedEventArgs e)
    {
        Zone_Application.Content = new CTRL.CTRL_SUPPR(this);
    }

    private void BTN_AJOUTER_COMPTE_Click(object sender, RoutedEventArgs e)
    {
        Zone_Application.Content = new CTRL.CTRL_ADD();
    }
    //----------------------

}
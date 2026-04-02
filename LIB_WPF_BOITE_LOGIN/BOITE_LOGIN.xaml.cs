using LIB_BDD_SQLITE;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LIB_WPF_BOITE_LOGIN;
/// <summary>
/// Logique d'interaction pour BOITE_LOGIN.xaml
/// </summary>
public partial class BOITE_LOGIN : Window
{


   BDD_SQLITE Base_Login;
    
    public COMPTE_DTO Compte_Authentifie { get; set; }

    public BOITE_LOGIN()
    {
        InitializeComponent();
        Base_Login = new BDD_SQLITE();
        Btn_Connexion.IsEnabled = false;
        LBL_Information.Content = "";
        TBX_Username.Text = "Guest";
    }
    //-----------------------------------
    private void Btn_Connexion_Click(object sender, RoutedEventArgs e)
    {
        var Username = TBX_Username.Text;
        var Password = TBX_Password.Password;
        Compte_Authentifie = Base_Login.Login(Username, Password);
        if (Compte_Authentifie != null) Close();
        else LBL_Information.Content = "Impossible d'ouvrir la session";
    }
    //-----------------------------------
    private void Btn_Annuler_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
    //-----------------------------------
    private void TBX_Username_TextChanged(object sender, TextChangedEventArgs e)
    {
        LBL_Information.Content = string.Empty;
        Btn_Connexion.IsEnabled = (TBX_Username.Text != string.Empty);
    }
    //-----------------------------------
}

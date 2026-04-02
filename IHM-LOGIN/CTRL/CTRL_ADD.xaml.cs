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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IHM_LOGIN.CTRL;

/// <summary>
/// Logique d'interaction pour CTRL_ADD.xaml
/// </summary>
public partial class CTRL_ADD : UserControl
{
    public CTRL_ADD()
    {
        InitializeComponent();
    }

    private void Btn_Ajouter_Click(object sender, RoutedEventArgs e)
    {
        BDD_SQLITE Base = new BDD_SQLITE();

        Base.Ajoute_Compte(Tbx_add_username.Text, Tbx_add_mdp.Password, 1);

    }
}

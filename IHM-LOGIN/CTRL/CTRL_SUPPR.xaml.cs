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

namespace IHM_LOGIN.CTRL
{
    /// <summary>
    /// Logique d'interaction pour CTRL_SUPPR.xaml
    /// </summary>
    public partial class CTRL_SUPPR : UserControl
    {
        public CTRL_SUPPR(CADRE P_cadre)
        {
            InitializeComponent();
            lbx_comptes.ItemsSource = P_cadre.Bdd.Get_All_Comptes();

        }

        private void btn_supprimer_Click(object sender, RoutedEventArgs e)
        {
            BDD_SQLITE Bdd = new BDD_SQLITE();

            var compte = (COMPTE_DTO)lbx_comptes.SelectedItem;

            if (lbx_comptes.SelectedItem != null)
            {
                Bdd.Supprime_Compte(compte.Id);
                lbx_comptes.ItemsSource = Bdd.Get_All_Comptes();
            }

        }
    }
}

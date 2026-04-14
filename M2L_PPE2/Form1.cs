using M2L_PPE2.Utils;
using M2L_PPE2.Forms;
using M2L_PPE2.Models;
using MySql.Data.MySqlClient;

namespace M2L_PPE2
{
    public partial class Form1 : BaseForm
    {
        private Utilisateur? _currentUser;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                Db.EnsureSchemaStep1();
                Db.EnsureSchemaStep2();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la mise à niveau du schéma MySQL (étapes 1-2) :\n" + ex.Message,
                    "Base de données",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Close();
                return;
            }

            if (!DemarrerAuthentification())
            {
                MessageBox.Show(
                    "Connexion annulée ou échouée. L'application va se fermer.",
                    "Connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Close();
                return;
            }

            AppliquerPermissions();
            RafraichirTableauDeBord();
        }

        // Met à jour les indicateurs de statut et les métriques métier du tableau de bord
        private void RafraichirTableauDeBord()
        {
            // 1) Statut connexion base de données
            try
            {
                bool ok = Db.TestConnection();
                sslConnexion.Text = ok ? "Base de données : connectée" : "Base de données : non connectée";
                sslConnexion.ForeColor = ok ? Color.DarkGreen : Color.DarkRed;
            }
            catch
            {
                sslConnexion.Text = "Base de données : non connectée";
                sslConnexion.ForeColor = Color.DarkRed;
            }

            // 2) Utilisateur connecté
            sslUtilisateur.Text = _currentUser == null
                ? "Utilisateur : non connecté"
                : $"Connecté : {_currentUser.LoginUtilisateur} ({_currentUser.RoleUtilisateur})";

            // 3) Métriques métier : statuts équipements + taux de conformité
            try
            {
                using (MySqlConnection cn = Db.CreateConnection())
                {
                    cn.Open();

                    int enAttente    = CompterParStatut(cn, "EN_ATTENTE");
                    int conformes    = CompterParStatut(cn, "INTEGRE");
                    int nonConformes = CompterParStatut(cn, "NON_CONFORME");
                    int horsService  = CompterParStatut(cn, "HORS_SERVICE");
                    int total        = enAttente + conformes + nonConformes + horsService;
                    int nbLigues     = CompterLignes(cn, "ligue");
                    int nbBureaux    = CompterLignes(cn, "bureau");

                    // Tuile En attente : orange si > 0, gris sinon
                    lblEnAttente.Text = $"En attente\r\n{enAttente}";
                    lblEnAttente.ForeColor = enAttente > 0 ? Color.DarkOrange : Color.DimGray;

                    lblConformes.Text = $"Conformes\r\n{conformes}";

                    // Tuile Non conformes : rouge si > 0, gris sinon
                    lblNonConformes.Text = $"Non conformes\r\n{nonConformes}";
                    lblNonConformes.ForeColor = nonConformes > 0 ? Color.DarkRed : Color.DimGray;

                    lblHorsService.Text = $"Hors service\r\n{horsService}";
                    lblTotalEquipements.Text = $"Total équipements\r\n{total}";

                    // Taux de conformité : vert >= 80 %, orange >= 50 %, rouge < 50 %
                    if (total > 0)
                    {
                        int taux = conformes * 100 / total;
                        lblTauxConformite.Text = $"Taux de conformité\r\n{taux} %";
                        lblTauxConformite.ForeColor = taux >= 80 ? Color.DarkGreen
                            : taux >= 50 ? Color.DarkOrange
                            : Color.DarkRed;
                    }
                    else
                    {
                        lblTauxConformite.Text = "Taux de conformité\r\nN/A";
                        lblTauxConformite.ForeColor = Color.DimGray;
                    }

                    lblContexte.Text = $"Ligues : {nbLigues}   |   Bureaux : {nbBureaux}";
                }
            }
            catch
            {
                lblEnAttente.Text = "En attente\r\n?";
                lblConformes.Text = "Conformes\r\n?";
                lblNonConformes.Text = "Non conformes\r\n?";
                lblHorsService.Text = "Hors service\r\n?";
                lblTotalEquipements.Text = "Total équipements\r\n?";
                lblTauxConformite.Text = "Taux de conformité\r\n?";
                lblContexte.Text = "Ligues : ?   |   Bureaux : ?";
            }
        }

        private bool DemarrerAuthentification()
        {
            try
            {
                using (LoginForm f = new LoginForm())
                {
                    DialogResult result = f.ShowDialog();
                    if (result != DialogResult.OK || f.UtilisateurConnecte == null)
                        return false;
                    _currentUser = f.UtilisateurConnecte;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur au démarrage de la connexion :\n" + ex.Message,
                    "Connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        // ADMIN = accès complet, TECHNICIEN = accès limité (pas de gestion des utilisateurs)
        private void AppliquerPermissions()
        {
            bool isAdmin = string.Equals(_currentUser?.RoleUtilisateur, "ADMIN", StringComparison.OrdinalIgnoreCase);
            mnuUtilisateurs.Enabled = isAdmin;
        }

        // Compte les équipements d'un statut donné
        private static int CompterParStatut(MySqlConnection cn, string statut)
        {
            using (MySqlCommand cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM equipement WHERE statut = @statut;", cn))
            {
                cmd.Parameters.AddWithValue("@statut", statut);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Compte le nombre de lignes d'une table autorisée (protection anti-injection)
        private static int CompterLignes(MySqlConnection cn, string table)
        {
            string[] tablesAutorisees = new string[] { "ligue", "bureau", "utilisateur", "equipement" };
            if (!tablesAutorisees.Contains(table))
                throw new ArgumentException("Table non autorisée.");

            using (MySqlCommand cmd = new MySqlCommand($"SELECT COUNT(*) FROM {table};", cn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Méthodes d'ouverture des formulaires (appelées par les handlers du menu)
        private void OuvrirLigues()
        {
            using (LiguesForm f = new LiguesForm())
                f.ShowDialog(this);
            RafraichirTableauDeBord();
        }

        private void OuvrirBureaux()
        {
            using (BureauxForm f = new BureauxForm())
                f.ShowDialog(this);
            RafraichirTableauDeBord();
        }

        private void OuvrirEquipements()
        {
            using (EquipementsForm f = new EquipementsForm())
                f.ShowDialog(this);
            RafraichirTableauDeBord();
        }

        private void OuvrirUtilisateurs()
        {
            using (UtilisateursForm f = new UtilisateursForm())
                f.ShowDialog(this);
            RafraichirTableauDeBord();
        }

        // Handlers du menu — un par métier
        private void mnuLigues_Click(object sender, EventArgs e) => OuvrirLigues();
        private void mnuBureaux_Click(object sender, EventArgs e) => OuvrirBureaux();
        private void mnuEquipements_Click(object sender, EventArgs e) => OuvrirEquipements();
        private void mnuUtilisateurs_Click(object sender, EventArgs e) => OuvrirUtilisateurs();
        private void mnuGestionQuitter_Click(object sender, EventArgs e) => Close();

        // Handler du menu Outils > Tester connexion MySQL
        private void mnuOutilsTestConnexion_Click(object sender, EventArgs e)
        {
            try
            {
                bool ok = Db.TestConnection();
                if (ok)
                    MessageBox.Show("Connexion MySQL : OK", "Test connexion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("Connexion MySQL : échec", "Test connexion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur de connexion MySQL :\n" + ex.Message,
                    "Test connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                RafraichirTableauDeBord();
            }
        }
    }
}

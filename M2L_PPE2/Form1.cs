using M2L_PPE2.Data;
using M2L_PPE2.Forms;
using MySql.Data.MySqlClient;

namespace M2L_PPE2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Astuce BTS : on met à jour l'accueil dès l'ouverture.
            Load += Form1_Load;
        }

        /// <summary>
        /// Chargement de l'accueil : affiche l'état de connexion et quelques compteurs.
        /// Cela rend le menu réellement utile (dashboard simple).
        /// </summary>
        private void Form1_Load(object? sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            // 1) Test connexion
            try
            {
                bool ok = Db.TestConnection();
                lblEtatConnexion.Text = ok ? "Base de données : connectée" : "Base de données : non connectée";
                lblEtatConnexion.ForeColor = ok ? Color.DarkGreen : Color.DarkRed;
            }
            catch
            {
                lblEtatConnexion.Text = "Base de données : non connectée";
                lblEtatConnexion.ForeColor = Color.DarkRed;
            }

            // 2) Compteurs (si la base est atteignable)
            try
            {
                using var cn = Db.CreateConnection();
                cn.Open();

                lblNbLigues.Text = $"Ligues : {Count(cn, "ligue")}";
                lblNbBureaux.Text = $"Bureaux : {Count(cn, "bureau")}";
                lblNbUtilisateurs.Text = $"Utilisateurs : {Count(cn, "utilisateur")}";
            }
            catch
            {
                // Si une table n'existe pas encore (ex: bureau pas créé), on reste simple.
                lblNbLigues.Text = "Ligues : ?";
                lblNbBureaux.Text = "Bureaux : ?";
                lblNbUtilisateurs.Text = "Utilisateurs : ?";
            }
        }

        /// <summary>
        /// Compte les lignes d'une table.
        /// On autorise seulement les tables connues (anti-injection, même en BTS).
        /// </summary>
        private static int Count(MySqlConnection cn, string table)
        {
            string[] allowed = ["ligue", "bureau", "utilisateur"]; 
            if (!allowed.Contains(table))
                throw new ArgumentException("Table non autorisée.");

            using var cmd = new MySqlCommand($"SELECT COUNT(*) FROM {table};", cn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>
        /// Bouton de test de connexion MySQL.
        /// Il permet de valider que WAMP + base + identifiants sont OK avant de coder les CRUD.
        /// </summary>
        private void btnTestConnexion_Click(object sender, EventArgs e)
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
                // Après un test, on rafraîchit l'accueil.
                RefreshDashboard();
            }
        }

        private void btnLigues_Click(object sender, EventArgs e)
        {
            using var f = new LiguesForm();
            f.ShowDialog(this);
           RefreshDashboard();
        }

        private void btnUtilisateurs_Click(object sender, EventArgs e)
        {
            using var f = new UtilisateursForm();
            f.ShowDialog(this);
           RefreshDashboard();
        }

        private void btnBureaux_Click(object sender, EventArgs e)
        {
            using var f = new BureauxForm();
            f.ShowDialog(this);
           RefreshDashboard();
        }

        private void mnuGestionLigues_Click(object sender, EventArgs e)
        {
            btnLigues_Click(sender, e);
        }

        private void mnuGestionBureaux_Click(object sender, EventArgs e)
        {
            btnBureaux_Click(sender, e);
        }

        private void mnuGestionUtilisateurs_Click(object sender, EventArgs e)
        {
            btnUtilisateurs_Click(sender, e);
        }

        private void mnuOutilsTestConnexion_Click(object sender, EventArgs e)
        {
            btnTestConnexion_Click(sender, e);
        }

        private void mnuFichierQuitter_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

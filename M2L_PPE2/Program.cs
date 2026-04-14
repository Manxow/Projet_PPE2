using M2L_PPE2.Forms;

namespace M2L_PPE2
{
    /// <summary>
    /// Point d'entrée principal de l'application WinForms.
    /// C'est ici que tout commence quand on lance le programme.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Initialisation de WinForms (.NET moderne)
            ApplicationConfiguration.Initialize();

            // Active le mode haute résolution (pour les écrans HD)
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            // Lance Form1 comme fenêtre principale de l'application.
            // La connexion (LoginForm) est ouverte ensuite en ShowDialog depuis Form1_Load.
            // Si la connexion est annulée, Form1 se ferme et l'application s'arrête.
            Application.Run(new Form1());
        }
    }
}
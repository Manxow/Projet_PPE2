using System.Drawing;
using System.Windows.Forms;

namespace M2L_PPE2
{
    /// <summary>
    /// Formulaire de base dont héritent tous les formulaires du projet.
    /// Définit des comportements communs : taille minimale, positionnement, échelle.
    /// Cela évite de dupliquer ces réglages dans chaque formulaire.
    /// </summary>
    public class BaseForm : Form
    {
        protected BaseForm()
        {
            // Échelle cohérente basée sur la police (adapte la taille selon la résolution)
            AutoScaleMode = AutoScaleMode.Font;

            // Centrer les fenêtres à l'écran à l'ouverture
            StartPosition = FormStartPosition.CenterScreen;

            // Taille minimale raisonnable pour que le contenu ne dépasse pas la fenêtre
            MinimumSize = new Size(720, 520);

            // Par défaut, on ne force pas l'ajustement automatique de la taille
            AutoSize = false;
        }
    }
}

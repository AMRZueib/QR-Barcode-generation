using System;
using System.Windows.Forms;

namespace barcode_Form
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application. Recreates the main form when the
        /// user changes the interface language so every string and the layout direction
        /// are applied cleanly.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Loc.SetLanguage(AppSettingsStore.LoadLanguage());

            while (true)
            {
                using var form = new FormMain();
                Application.Run(form);

                if (!form.LanguageChangeRequested)
                {
                    break;
                }
            }
        }
    }
}

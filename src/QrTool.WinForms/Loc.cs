using System;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;

namespace barcode_Form
{
    /// <summary>
    /// Looks up localized UI strings and applies language direction to forms.
    /// </summary>
    public static class Loc
    {
        private static readonly ResourceManager Manager =
            new("barcode_Form.Resources.Strings", typeof(Loc).Assembly);

        /// <summary>Current UI language: <c>en</c> or <c>ar</c>.</summary>
        public static string Language { get; private set; } = "en";

        public static bool IsRightToLeft => Language == "ar";

        public static RightToLeft FormRightToLeft =>
            IsRightToLeft ? RightToLeft.Yes : RightToLeft.No;

        public static FlowDirection ContentFlowDirection => FlowDirection.LeftToRight;

        public static ContentAlignment HeaderAlignment =>
            IsRightToLeft ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;

        public static void SetLanguage(string language)
        {
            Language = string.Equals(language, "ar", StringComparison.OrdinalIgnoreCase)
                ? "ar"
                : "en";
        }

        public static string T(string key) =>
            Manager.GetString(key, CultureInfo.GetCultureInfo(Language)) ?? key;

        public static string Format(string key, params object[] args) =>
            string.Format(CultureInfo.InvariantCulture, T(key), args);

        public static void ApplyDirection(Form form)
        {
            form.RightToLeft = FormRightToLeft;
            form.RightToLeftLayout = IsRightToLeft;
        }

        public static void ApplyDirection(UserControl control)
        {
            control.RightToLeft = FormRightToLeft;
        }

        /// <summary>
        /// Gives every interactive control an explicit accessible name and description.
        /// </summary>
        public static void ApplyAccessibility(Control root)
        {
            foreach (Control control in root.Controls)
            {
                if (control is ButtonBase or TextBoxBase or ComboBox or TrackBar or PictureBox
                    or DataGridView)
                {
                    var name = control.AccessibleName;
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        name = CleanMnemonic(control.Text);
                    }

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        name = control.Name;
                    }

                    control.AccessibleName = name;
                    control.AccessibleDescription = T("Accessible.ControlDescription");
                }

                if (control.HasChildren)
                {
                    ApplyAccessibility(control);
                }
            }
        }

        private static string CleanMnemonic(string text) =>
            text?.Replace("&", string.Empty).Trim() ?? string.Empty;
    }
}

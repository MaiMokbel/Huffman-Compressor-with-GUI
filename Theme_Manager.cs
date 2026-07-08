using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lilly_mai_gui
{
    public static class ThemeManager
    {
        public static Color DarkBackground = Color.FromArgb(32, 32, 32);
        public static Color DarkForeground = Color.WhiteSmoke;
        public static Color DarkControl = Color.FromArgb(45, 45, 45);

        public static Color LightBackground = SystemColors.Control;
        public static Color LightForeground = SystemColors.ControlText;
        public static Color LightControl = SystemColors.Window;

        public static void ApplyDarkTheme(Form form)
        {
            form.BackColor = DarkBackground;
            form.ForeColor = DarkForeground;

            foreach (Control control in form.Controls)
            {
                ApplyDarkThemeToControl(control);
            }
        }

        public static void ApplyLightTheme(Form form)
        {
            form.BackColor = LightBackground;
            form.ForeColor = LightForeground;

            foreach (Control control in form.Controls)
            {
                ApplyLightThemeToControl(control);
            }
        }

        private static void ApplyDarkThemeToControl(Control control)
        {
            if (control is Button btn)
            {
                btn.BackColor = DarkControl;
                btn.ForeColor = DarkForeground;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.Gray;
            }
            else if (control is ListView lv)
            {
                lv.BackColor = DarkControl;
                lv.ForeColor = DarkForeground;
            }
            else if (control is NumericUpDown nud)
            {
                nud.BackColor = DarkControl;
                nud.ForeColor = DarkForeground;
            }
            // Add more control types as needed
        }

        private static void ApplyLightThemeToControl(Control control)
        {
            if (control is Button btn)
            {
                btn.BackColor = LightControl;
                btn.ForeColor = LightForeground;
                btn.FlatStyle = FlatStyle.Standard;
            }
            else if (control is ListView lv)
            {
                lv.BackColor = LightControl;
                lv.ForeColor = LightForeground;
            }
            else if (control is NumericUpDown nud)
            {
                nud.BackColor = LightControl;
                nud.ForeColor = LightForeground;
            }
            // Add more control types as needed
        }
    }
}

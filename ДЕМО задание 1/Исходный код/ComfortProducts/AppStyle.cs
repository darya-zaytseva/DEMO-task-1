using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace ComfortProducts
{
    public static class AppStyle
    {
        public static readonly Color MainBackground = Color.White;
        public static readonly Color SecondaryBackground = ColorTranslator.FromHtml("#D2DFFF");
        public static readonly Color Accent = ColorTranslator.FromHtml("#355CBD");

        public static readonly Font MainFont = new Font("Candara", 12F);
        public static readonly Font TitleFont = new Font("Candara", 14F, FontStyle.Bold);

        public static void ApplyToForm(Form form)
        {
            form.Font = MainFont;
            form.BackColor = MainBackground;
            form.Icon = Properties.Resources.AppIcon;
        }

        public static void StyleAccentButton(Button button)
        {
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }
    }
}

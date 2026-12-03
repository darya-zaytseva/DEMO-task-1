using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ComfortProducts.Models;

namespace ComfortProducts
{
    public class ProductCard : Panel
    {
        private readonly ProductListItem item;
        private readonly Action<ProductListItem> editAction;
        private readonly Label timeLabel;
        private readonly Button workshopsButton;

        public ProductCard(
            ProductListItem item,
            Action<ProductListItem> editAction,
            Action<ProductListItem> showWorkshopsAction)
        {
            this.item = item;
            this.editAction = editAction;
            Height = 130;
            Margin = new Padding(0, 0, 0, 10);
            BackColor = AppStyle.SecondaryBackground;
            BorderStyle = BorderStyle.FixedSingle;
            Cursor = Cursors.Hand;
            CreateLabel(item.TypeTitle + " | " + item.Title, AppStyle.TitleFont, 15, 8);
            CreateLabel("Артикул: " + item.Article, AppStyle.MainFont, 15, 40);
            CreateLabel("Минимальная стоимость для партнера: " + item.MinPartnerCost.ToString("N2") + " руб.", AppStyle.MainFont, 15, 66);
            CreateLabel("Основной материал: " + item.MaterialTitle, AppStyle.MainFont, 15, 92);
            timeLabel = CreateLabel("Время изготовления: " + item.ProductionHours + " ч", AppStyle.TitleFont, 0, 8);
            workshopsButton = new Button();
            workshopsButton.Text = "Цеха";
            workshopsButton.Size = new Size(110, 34);
            AppStyle.StyleAccentButton(workshopsButton);
            workshopsButton.Click += (sender, e) => showWorkshopsAction(this.item);
            Controls.Add(workshopsButton);
            Click += (sender, e) => this.editAction(this.item);
            Resize += (sender, e) => PositionRightControls();
            PositionRightControls();
        }

        private Label CreateLabel(string text, Font font, int left, int top)
        {
            var label = new Label();
            label.Text = text;
            label.Font = font;
            label.AutoSize = true;
            label.Location = new Point(left, top);
            label.BackColor = Color.Transparent;
            label.Cursor = Cursors.Hand;
            label.Click += (sender, e) => editAction(item);
            Controls.Add(label);
            return label;
        }

        private void PositionRightControls()
        {
            timeLabel.Left = ClientSize.Width - timeLabel.Width - 20;
            workshopsButton.Left = ClientSize.Width - workshopsButton.Width - 20;
            workshopsButton.Top = 70;
        }
    }
}

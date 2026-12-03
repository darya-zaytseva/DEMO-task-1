using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ComfortProducts.Models;

namespace ComfortProducts
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            AppStyle.ApplyToForm(this);
            AppStyle.StyleAccentButton(addButton);
            headerLabel.ForeColor = AppStyle.Accent;
            Load += MainForm_Load;
            addButton.Click += AddButton_Click;
            productsFlowPanel.SizeChanged += ProductsFlowPanel_SizeChanged;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }
        private void LoadProducts()
        {
            try
            {
                List<ProductListItem> products = ProductRepository.GetProductList();
                productsFlowPanel.SuspendLayout();
                productsFlowPanel.Controls.Clear();
                foreach (ProductListItem product in products)
                {
                    var card = new ProductCard(product, OpenEditForm, OpenWorkshopsForm);
                    productsFlowPanel.Controls.Add(card);
                }
                ResizeCards();
                productsFlowPanel.ResumeLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить список продукции из базы данных.\n" +
                    "Проверьте, что SQL Server запущен, а база FurnitureCompanyDB существует.\n\n" + ex.Message,
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResizeCards()
        {
            int cardWidth = productsFlowPanel.ClientSize.Width
                - productsFlowPanel.Padding.Horizontal
                - SystemInformation.VerticalScrollBarWidth;
            foreach (Control card in productsFlowPanel.Controls)
            {
                card.Width = Math.Max(300, cardWidth);
            }
        }

        private void ProductsFlowPanel_SizeChanged(object sender, EventArgs e)
        {
            ResizeCards();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            using (var editForm = new ProductEditForm())
            {
                editForm.ShowDialog(this);
            }

            LoadProducts();
        }

        private void OpenEditForm(ProductListItem item)
        {
            using (var editForm = new ProductEditForm(item.Id))
            {
                editForm.ShowDialog(this);
            }
            LoadProducts();
        }

        private void OpenWorkshopsForm(ProductListItem item)
        {
            using (var workshopsForm = new WorkshopsForm(item.Id, item.Title))
            {
                workshopsForm.ShowDialog(this);
            }
        }
        private void productsFlowPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static ComfortProducts.Models;

namespace ComfortProducts
{
    public partial class ProductEditForm : Form
    {
        private static readonly CultureInfo RussianCulture = new CultureInfo("ru-RU");
        private int? editedProductId;
        public ProductEditForm()
        {
            InitializeComponent();
            AppStyle.ApplyToForm(this);
            AppStyle.StyleAccentButton(saveButton);
            Load += ProductEditForm_Load;
            saveButton.Click += SaveButton_Click;
            backButton.Click += BackButton_Click;
        }
        public ProductEditForm(int productId) : this()
        {
            editedProductId = productId;
        }
        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            Text = editedProductId == null ? "Комфорт — Добавление продукции" : "Комфорт — Редактирование продукции";
            LoadLookups();
            if (editedProductId != null)
            {
                LoadProduct(editedProductId.Value);
            }
        }
        private void LoadLookups()
        {
            try
            {
                BindComboBox(typeComboBox, ProductRepository.GetProductTypes());
                BindComboBox(materialComboBox, ProductRepository.GetMaterialTypes());
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить списки типов и материалов.\n\n" + ex.Message);
            }
        }
        private static void BindComboBox(ComboBox comboBox, List<LookupItem> items)
        {
            comboBox.DisplayMember = "Title";
            comboBox.ValueMember = "Id";
            comboBox.DataSource = items;
            comboBox.SelectedIndex = -1;
        }
        private void LoadProduct(int productId)
        {
            try
            {
                Product product = ProductRepository.GetProductById(productId);
                if (product == null)
                {
                    ShowError("Продукт не найден в базе данных. Закройте форму и обновите список.");
                    Close();
                    return;
                }
                articleTextBox.Text = product.Article;
                titleTextBox.Text = product.Title;
                costTextBox.Text = product.MinPartnerCost.ToString("0.00", RussianCulture);
                typeComboBox.SelectedValue = product.ProductTypeId;
                materialComboBox.SelectedValue = product.MaterialTypeId;
            }
            catch (Exception ex)
            {
                ShowError("Не удалось загрузить данные продукта.\n\n" + ex.Message);
            }
        }
        private void SaveButton_Click(object sender, EventArgs e)
        {
            Product product;
            if (!TryReadForm(out product))
            {
                return;
            }
            try
            {
                if (editedProductId == null)
                {
                    ProductRepository.InsertProduct(product);
                }
                else
                {
                    product.Id = editedProductId.Value;
                    ProductRepository.UpdateProduct(product);
                }
                MessageBox.Show("Данные продукта сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось сохранить продукт. Проверьте введённые данные и подключение к базе.\n\n" + ex.Message);
            }
        }
        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        private bool TryReadForm(out Product product)
        {
            product = null;
            string article = articleTextBox.Text.Trim();
            string title = titleTextBox.Text.Trim();
            if (article.Length == 0)
            {
                return ShowValidationError("Введите артикул продукции.", articleTextBox);
            }
            if (typeComboBox.SelectedValue == null)
            {
                return ShowValidationError("Выберите тип продукции из списка.", typeComboBox);
            }
            if (title.Length == 0)
            {
                return ShowValidationError("Введите наименование продукции.", titleTextBox);
            }
            decimal cost;
            string costText = costTextBox.Text.Trim().Replace('.', ',');
            NumberStyles styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
            if (!decimal.TryParse(costText, styles, RussianCulture, out cost))
            {
                return ShowValidationError("Стоимость должна быть числом, например 15990,50.", costTextBox);
            }
            if (cost < 0)
            {
                return ShowValidationError("Стоимость не может быть отрицательной. Введите число 0 или больше.", costTextBox);
            }
            if (Math.Round(cost, 2) != cost)
            {
                return ShowValidationError("Укажите стоимость не более чем с двумя знаками после запятой.", costTextBox);
            }
            if (cost > 9999999999.99m)
            {
                return ShowValidationError("Слишком большая стоимость. Максимум 9 999 999 999,99.", costTextBox);
            }
            if (materialComboBox.SelectedValue == null)
            {
                return ShowValidationError("Выберите основной материал из списка.", materialComboBox);
            }
            product = new Product();
            product.Article = article;
            product.Title = title;
            product.ProductTypeId = (int)typeComboBox.SelectedValue;
            product.MaterialTypeId = (int)materialComboBox.SelectedValue;
            product.MinPartnerCost = cost;
            return true;
        }
        private static bool ShowValidationError(string message, Control field)
        {
            MessageBox.Show(message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
            return false;
        }
        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

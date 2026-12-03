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
    public partial class WorkshopsForm : Form
    {
        private int productId;
        private string productTitle;
        public WorkshopsForm()
        {
            InitializeComponent();
            AppStyle.ApplyToForm(this);
            AppStyle.StyleAccentButton(backButton);
            Load += WorkshopsForm_Load;
            backButton.Click += BackButton_Click;
        }
        public WorkshopsForm(int productId, string productTitle) : this()
        {
            this.productId = productId;
            this.productTitle = productTitle;
        }
        private void WorkshopsForm_Load(object sender, EventArgs e)
        {
            productTitleLabel.Text = productTitle;
            ConfigureGrid();
            LoadWorkshops();
        }
        private void ConfigureGrid()
        {
            workshopsGrid.AutoGenerateColumns = false;
            workshopsGrid.AllowUserToAddRows = false;
            workshopsGrid.AllowUserToDeleteRows = false;
            workshopsGrid.ReadOnly = true;
            workshopsGrid.RowHeadersVisible = false;
            workshopsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            workshopsGrid.BackgroundColor = AppStyle.MainBackground;
            workshopsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            workshopsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            workshopsGrid.EnableHeadersVisualStyles = false;
            workshopsGrid.ColumnHeadersDefaultCellStyle.BackColor = AppStyle.Accent;
            workshopsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            workshopsGrid.AlternatingRowsDefaultCellStyle.BackColor = AppStyle.SecondaryBackground;
            AddColumn("Название цеха", "WorkshopTitle", 60, null);
            AddColumn("Количество человек", "WorkerCount", 20, null);
            AddColumn("Время в цехе, ч", "ProductionTime", 20, "0.##");
        }
        private void AddColumn(string header, string propertyName, float fillWeight, string format)
        {
            var column = new DataGridViewTextBoxColumn();
            column.HeaderText = header;
            column.DataPropertyName = propertyName;
            column.FillWeight = fillWeight;
            column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            if (format != null)
            {
                column.DefaultCellStyle.Format = format;
            }
            workshopsGrid.Columns.Add(column);
        }
        private void LoadWorkshops()
        {
            try
            {
                List<WorkshopListItem> workshops = ProductRepository.GetWorkshopsOfProduct(productId);
                workshopsGrid.DataSource = workshops;
                workshopsGrid.ClearSelection();
                int totalHours = ProductionTimeCalculator.CalculateTotalHours(workshops.Select(workshop => workshop.ProductionTime));
                totalTimeLabel.Text = "Общее время изготовления: " + totalHours + " ч";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить список цехов.\n\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BackButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ClassLibrary1;

namespace bakanov
{
    /// <summary>
    /// Логика взаимодействия для PartnerWindow.xaml
    /// </summary>
    public partial class PartnerWindow : Window
    {
        private IProfile appLogic;
        private Partner currentPartner;
        private bool isNew;
        private bool historyModified = false;


        public PartnerWindow(IProfile logic)
        {
            InitializeComponent();
            appLogic = logic;
            currentPartner = new Partner();
            isNew = true;
            Title = "Добавление партнера";

            LoadTypes();

            HistoryGroupBox.IsEnabled = false;
            HistoryGroupBox.Header = "История (Сохраните партнера для добавления)";
        }

        public PartnerWindow(IProfile logic, Partner partner)
        {
            InitializeComponent();
            appLogic = logic;
            currentPartner = partner;
            isNew = false;
            Title = $"Редактирование: {partner.Name}";

            LoadTypes();
            FillData();

            LoadHistoryPanel();
        }


        private void LoadTypes()
        {
            CbType.ItemsSource = appLogic.GetPartnerTypes().ToList();
            if (isNew) CbType.SelectedIndex = 0;
        }

        private void FillData()
        {
            TbName.Text = currentPartner.Name;
            CbType.SelectedValue = currentPartner.PartnerTypeId;
            TbDirector.Text = currentPartner.DirectorName;
            TbPhone.Text = currentPartner.Phone;
            TbEmail.Text = currentPartner.Email;
            TbAddress.Text = currentPartner.Address;
            TbRating.Text = currentPartner.Rating.ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbName.Text))
            {
                MessageBox.Show("Заполните имя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TbRating.Text, out int rating) || rating < 0)
            {
                MessageBox.Show("Рейтинг должен быть целым числом >= 0.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            currentPartner.Name = TbName.Text;
            currentPartner.PartnerTypeId = (int)CbType.SelectedValue;
            currentPartner.DirectorName = TbDirector.Text;
            currentPartner.Phone = TbPhone.Text;
            currentPartner.Email = TbEmail.Text;
            currentPartner.Address = TbAddress.Text;
            currentPartner.Rating = rating;

            try
            {
                if (isNew) appLogic.AddPartner(currentPartner);
                else appLogic.UpdatePartner(currentPartner);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DialogResult = historyModified;
            }
            catch
            {
                Close();
            }
        }



        private PartnerProduct selectedHistory = null;

        private void LoadHistoryPanel()
        {
            CbProduct.ItemsSource = appLogic.GetProducts().ToList();
            ClearHistoryForm();
            RefreshHistoryGrid();
        }

        private void RefreshHistoryGrid()
        {
            HistoryDataGrid.ItemsSource = appLogic.GetPartnerHistory(currentPartner).ToList();
        }

        private void HistoryDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HistoryDataGrid.SelectedItem is PartnerProduct history)
            {
                selectedHistory = history;
                CbProduct.SelectedValue = history.ProductId;
                TbQuantity.Text = history.Quantity.ToString();
                DpSaleDate.SelectedDate = history.SaleDate;

                BtnAddHistory.Content = "Изменить"; 
                BtnClearSelection.IsEnabled = true; 
            }
        }

        private void BtnClearSelection_Click(object sender, RoutedEventArgs e)
        {
            ClearHistoryForm();
        }

        private void ClearHistoryForm()
        {
            HistoryDataGrid.SelectedItem = null;
            selectedHistory = null;
            CbProduct.SelectedItem = null;
            TbQuantity.Text = "";
            DpSaleDate.SelectedDate = DateTime.Now;

            BtnAddHistory.Content = "Добавить";
            BtnClearSelection.IsEnabled = false;
        }

        private void BtnAddHistory_Click(object sender, RoutedEventArgs e)
        {
            if (CbProduct.SelectedValue == null || !int.TryParse(TbQuantity.Text, out int qty) || qty <= 0 || DpSaleDate.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля корректно (кол-во > 0).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (selectedHistory == null)
                {
                    var newHistory = new PartnerProduct
                    {
                        PartnerId = currentPartner.Id,
                        ProductId = (int)CbProduct.SelectedValue,
                        Quantity = qty,
                        SaleDate = DpSaleDate.SelectedDate.Value
                    };
                    appLogic.AddHistory(newHistory);
                }
                else
                {
                    selectedHistory.ProductId = (int)CbProduct.SelectedValue;
                    selectedHistory.Quantity = qty;
                    selectedHistory.SaleDate = DpSaleDate.SelectedDate.Value;
                    appLogic.UpdateHistory(selectedHistory);
                }

                ClearHistoryForm();
                RefreshHistoryGrid();
                historyModified = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeleteHistory_Click(object sender, RoutedEventArgs e)
        {
            if (selectedHistory != null)
            {
                appLogic.RemoveHistory(selectedHistory);
                ClearHistoryForm();
                RefreshHistoryGrid();
                historyModified = true;
            }
            else
            {
                MessageBox.Show("Сначала выберите запись для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}

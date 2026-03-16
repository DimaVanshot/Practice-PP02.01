using ClassLibrary1;
using Microsoft.Win32;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace bakanov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private IProfile appLogic;

        public MainWindow()
        {
            InitializeComponent();
            appLogic = new Profile(new ApplicationContext());
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                int? selectedId = (PartnersListBox.SelectedItem as Partner)?.Id;

                PartnersListBox.ItemsSource = null;
                HistoryDataGrid.ItemsSource = null;

                var partners = appLogic.GetPartners().ToList();
                PartnersListBox.ItemsSource = partners;

                if (selectedId.HasValue)
                {
                    var targetPartner = partners.FirstOrDefault(p => p.Id == selectedId.Value);

                    if (targetPartner != null)
                    {
                        PartnersListBox.SelectedItem = targetPartner;

                        HistoryDataGrid.ItemsSource = appLogic.GetPartnerHistory(targetPartner).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PartnersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PartnersListBox.SelectedItem is Partner selectedPartner)
            {
                try
                {
                    HistoryDataGrid.ItemsSource = appLogic.GetPartnerHistory(selectedPartner);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка истории: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddPartner_Click(object sender, RoutedEventArgs e)
        {
            var window = new PartnerWindow(appLogic);
            window.ShowDialog();

            LoadPartners();
        }

        private void EditPartner_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersListBox.SelectedItem is Partner selectedPartner)
            {
                var window = new PartnerWindow(appLogic, selectedPartner);
                window.ShowDialog();

                LoadPartners();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите партнера для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void DeletePartner_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersListBox.SelectedItem is Partner selectedPartner)
            {
                var result = MessageBox.Show($"Вы действительно хотите удалить партнера '{selectedPartner.Name}'?\nЭто действие нельзя отменить!",
                                             "Удаление",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        appLogic.RemovePartner(selectedPartner);
                        MessageBox.Show("Партнер успешно удален.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadPartners();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите партнера для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ExtractData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt";
                saveFileDialog.Title = "Извлечение данных о партнерах";
                saveFileDialog.FileName = "PartnersExport.csv";

                if (saveFileDialog.ShowDialog() == true)
                {
                    appLogic.ExtractDataToFile(saveFileDialog.FileName);
                    MessageBox.Show($"Данные успешно извлечены и сохранены в файл:\n{saveFileDialog.FileName}",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при извлечении данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void EditHistoryFromMain_Click(object sender, RoutedEventArgs e)
        {
            if (PartnersListBox.SelectedItem is Partner selectedPartner)
            {
                var window = new PartnerWindow(appLogic, selectedPartner);
                window.ShowDialog();

                LoadPartners();
            }
        }
    }
}

using berestov.Models;
using berestov.Windows;
using System.Linq;
using System.Windows;
using WarehouseSimple.Services;

namespace berestov
{
    public partial class MainWindow : Window
    {
        private OrganisationService _orgService = new OrganisationService();
        private WarehouseService _whService = new WarehouseService();
        private ProductService _prodService = new ProductService();

        private Organisation _currentOrganisation;
        private Warehouse _currentWarehouse;

        public MainWindow()
        {
            InitializeComponent();
            DataStore.InitTestData();
            LoadOrganisations();
        }

        private void LoadOrganisations()
        {
            lstOrganisations.ItemsSource = _orgService.GetAll();
        }

        private void LoadWarehouses(int orgId)
        {
            lstWarehouses.ItemsSource = _whService.GetByOrganisationId(orgId);
        }

        private void LoadProducts(int warehouseId)
        {
            dgProducts.ItemsSource = _prodService.GetByWarehouseId(warehouseId);
        }

        private void LstOrganisations_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _currentOrganisation = lstOrganisations.SelectedItem as Organisation;
            if (_currentOrganisation != null)
            {
                LoadWarehouses(_currentOrganisation.Id);
            }
            else
            {
                lstWarehouses.ItemsSource = null;
                dgProducts.ItemsSource = null;
            }
        }

        private void LstWarehouses_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _currentWarehouse = lstWarehouses.SelectedItem as Warehouse;
            if (_currentWarehouse != null)
            {
                LoadProducts(_currentWarehouse.Id);
            }
            else
            {
                dgProducts.ItemsSource = null;
            }
        }

        private void BtnAddOrganisation_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddEditOrganisationWindow();
            if (dialog.ShowDialog() == true)
            {
                _orgService.Add(new Organisation { Name = dialog.OrganisationName });
                LoadOrganisations();
            }
        }

        private void BtnEditOrganisation_Click(object sender, RoutedEventArgs e)
        {
            if (_currentOrganisation == null) return;
            var dialog = new AddEditOrganisationWindow(_currentOrganisation.Name);
            if (dialog.ShowDialog() == true)
            {
                _currentOrganisation.Name = dialog.OrganisationName;
                _orgService.Update(_currentOrganisation);
                LoadOrganisations();
            }
        }

        private void BtnDeleteOrganisation_Click(object sender, RoutedEventArgs e)
        {
            if (_currentOrganisation == null) return;

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите название организации \"{_currentOrganisation.Name}\" для подтверждения:",
                "Подтверждение удаления", "");

            if (input == _currentOrganisation.Name)
            {
                _orgService.Delete(_currentOrganisation.Id);
                LoadOrganisations();
                _currentOrganisation = null;
                lstWarehouses.ItemsSource = null;
                dgProducts.ItemsSource = null;
            }
            else
            {
                MessageBox.Show("Название не совпадает. Удаление отменено.", "Ошибка");
            }
        }

        private void BtnAddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (_currentOrganisation == null)
            {
                MessageBox.Show("Сначала выберите организацию.");
                return;
            }
            var dialog = new AddEditWarehouseWindow();
            if (dialog.ShowDialog() == true)
            {
                _whService.Add(new Warehouse
                {
                    Name = dialog.WarehouseName,
                    OrganisationId = _currentOrganisation.Id
                });
                LoadWarehouses(_currentOrganisation.Id);
            }
        }

        private void BtnEditWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (_currentWarehouse == null) return;
            var dialog = new AddEditWarehouseWindow(_currentWarehouse.Name);
            if (dialog.ShowDialog() == true)
            {
                _currentWarehouse.Name = dialog.WarehouseName;
                _whService.Update(_currentWarehouse);
                LoadWarehouses(_currentOrganisation.Id);
            }
        }

        private void BtnDeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (_currentWarehouse == null) return;
            if (MessageBox.Show($"Удалить склад \"{_currentWarehouse.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _whService.Delete(_currentWarehouse.Id);
                LoadWarehouses(_currentOrganisation.Id);
                _currentWarehouse = null;
            }
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_currentWarehouse == null)
            {
                MessageBox.Show("Сначала выберите склад.");
                return;
            }
            var dialog = new AddEditProductWindow();
            if (dialog.ShowDialog() == true)
            {
                dialog.Product.WarehouseId = _currentWarehouse.Id;
                _prodService.Add(dialog.Product);
                LoadProducts(_currentWarehouse.Id);
            }
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgProducts.SelectedItem as Product;
            if (selected == null) return;
            var dialog = new AddEditProductWindow(selected);
            if (dialog.ShowDialog() == true)
            {
                _prodService.Update(dialog.Product);
                LoadProducts(_currentWarehouse.Id);
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgProducts.SelectedItem as Product;
            if (selected == null) return;
            if (MessageBox.Show($"Удалить товар \"{selected.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _prodService.Delete(selected.Id);
                LoadProducts(_currentWarehouse.Id);
            }
        }

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция импорта CSV может быть добавлена позже.", "Информация");
        }
    }
}
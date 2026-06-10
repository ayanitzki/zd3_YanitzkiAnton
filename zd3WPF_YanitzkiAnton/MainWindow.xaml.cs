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
using zd3_YanitzkiAnton;

namespace zd3WPF_YanitzkiAnton
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Product product = new Product();

        public MainWindow()
        {
            InitializeComponent();
        }
        private void RefreshGrid()
        {
            ProductsDataGrid.ItemsSource = null;
            ProductsDataGrid.ItemsSource = product.GetSortedRelatedProducts();

            InfoTextBlock.Text = "Выберите товар в таблице, чтобы посмотреть его характеристики";
        }

        private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selectedProduct)
            {
                InfoTextBlock.Text = selectedProduct.PrintInfo();
            }
        }

        private void TypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AgedPanel == null)
            {
                return;
            }
            if (TypeComboBox.SelectedIndex == 1)
            {
                AgedPanel.Visibility = Visibility.Visible;
            }
            else
            {
                AgedPanel.Visibility = Visibility.Collapsed;
            }
        }
        private void AddByObj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameTextBox.Text;
                double price = double.Parse(PriceTextBox.Text);
                int quant = int.Parse(QuantTextBox.Text);
                string article = ArticleTextBox.Text;
                string category = CategoryTextBox.Text;

                if (TypeComboBox.SelectedIndex == 0)
                {
                    Product p = new Product(name, price, quant, article, category);
                    product.AddProduct(p);
                }
                else
                {
                    int year = int.Parse(YearTextBox.Text);
                    int warranty = int.Parse(WarrantyTextBox.Text);
                    bool fragile = FragileCheckBox.IsChecked ?? false;

                    AgedProduct ap = new AgedProduct(name, price, quant, article, category, year, warranty, fragile);
                    product.AddProduct(ap);
                }

                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода параметров. Проверьте числовые поля");
            }
        }

        private void AddByParams_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (TypeComboBox.SelectedIndex == 1)
                {
                    MessageBox.Show("По параметрам можно добавить только обычный продукт");
                    return;
                }
                product.AddProduct(
                    NameTextBox.Text,
                    double.Parse(PriceTextBox.Text),
                    int.Parse(QuantTextBox.Text),
                    ArticleTextBox.Text,
                    CategoryTextBox.Text
                );
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода параметров!");
            }
        }

        private void RemoveByArticle_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selected)
            {
                product.RemoveProduct(selected.Article);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Сначала выделите нужную строку в таблице!");
            }
        }

        private void RemoveByRef_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem is Product selected)
            {
                product.RemoveProduct(selected);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Сначала выделите нужную строку в таблице!");
            }
        }

        private void RemoveByIndex_Click(object sender, RoutedEventArgs e)
        {
            int index = ProductsDataGrid.SelectedIndex;
            if (index >= 0)
            {
                product.RemoveProduct(index);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Сначала выделите нужную строку в таблице!");
            }
        }

        private void ClearInputs_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Clear();
            ArticleTextBox.Clear();
            CategoryTextBox.Clear();
            PriceTextBox.Clear();
            QuantTextBox.Clear();
            if (YearTextBox != null) YearTextBox.Clear();
            if (WarrantyTextBox != null) WarrantyTextBox.Clear();
            if (FragileCheckBox != null) FragileCheckBox.IsChecked = false;
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}

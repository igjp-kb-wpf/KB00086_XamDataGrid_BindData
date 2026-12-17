using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace XamDataGrid_BindData_CS
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime RegisteredDate { get; set; }
        public bool IsInStock { get; set; }
    }

    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Product> Products { get; set; } 
            = new ObservableCollection<Product>();

        public MainWindow()
        {
            InitializeComponent();

            this.Products.Add(
                new Product {
                    Id = 1,
                    Name = "オレンジジュース",
                    RegisteredDate = new DateTime(2017, 02, 04),
                    IsInStock = true
                }
            );
            this.Products.Add(
                new Product {
                    Id = 2,
                    Name = "グレープフルーツジュース",
                    RegisteredDate = new DateTime(2017, 02, 04),
                    IsInStock = true
                }
            );
            this.Products.Add(
                new Product {
                    Id = 3,
                    Name = "トマトジュース",
                    RegisteredDate = new DateTime(2017, 02, 11),
                    IsInStock = true
                }
            );
            this.Products.Add(
                new Product {
                    Id = 4,
                    Name = "マンゴージュース",
                    RegisteredDate = new DateTime(2017, 02, 17),
                    IsInStock = true
                }
            );

            //DataContext にバインドデータを設定
            this.DataContext = this.Products;
            
            //コードビハインドで XamDataGrid の DataSource プロパティにデータをバインドする場合
            //this.xamDataGrid1.DataSource = this.Products;
        }
    }
}

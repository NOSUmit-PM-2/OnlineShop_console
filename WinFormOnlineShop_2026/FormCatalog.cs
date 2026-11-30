using OnlineShop;
using System.Windows.Forms;

namespace WinFormOnlineShop_2026
{
    public partial class FormCatalog : Form
    {
        Catalog catalog = new Catalog();
        Catalog basket = new Catalog();
        bool indicatorSortByName = true;
        bool indicatorSortByPrice = true;
        public FormCatalog()
        {
            InitializeComponent();
            catalog.Add(new Product("Вертолет", 100, "Игрушка веселая"));
            catalog.Add(new Product("Майка", 1005, "С принтом"));
            catalog.Add(new Product("Тапки", 250, "Пляжные"));
            catalog.Add(new Product("Бублик", 5, "Вкусный"));
            catalog.Add(new Product("Тетрадь", 17, "По информатике"));
            catalog.Add(new Product("Азбука", 67, "Учиться"));
            ShowCatalog();
            listBoxCatalog.SelectedIndex = 0;
            labelProductName.Text = catalog[1].Name;
            labelDescription.Text = catalog[1].Description;
            labelDescription.Text += "\n" + "Цена товара: " + catalog[1].Price;
        }
        void ShowCatalog()
        {
            listBoxCatalog.Items.Clear();
            foreach (Product product in catalog)
                listBoxCatalog.Items.Add($"{product.Name} | {product.Price} рублей");
        }
        void ShowProduct(int index)
        {
            labelProductName.Text = catalog[index + 1].Name;
            labelDescription.Text = catalog[index + 1].Description;
            labelDescription.Text += "\n" + "Цена товара: " + catalog[index + 1].Price;
        }

        private void listBoxCatalog_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowProduct(listBoxCatalog.SelectedIndex);
        }
        void AddOrIncrease(Catalog basket, Product product)
        {
            bool flag = false;
            for (int i = 1; i < basket.Count() + 1; i++)
            {
                if (basket[i].Name == product.Name)
                {
                    basket[i].IncreaseQuantity();
                    flag = true;
                }
            }
            if (flag) { return; }
            if (!flag)
                basket.Add(new Product(product.Name, product.Price, product.Description, product.Quantity));
        }
        private void buttonAddToBasket_Click(object sender, EventArgs e)
        {
            AddOrIncrease(basket, catalog[listBoxCatalog.SelectedIndex + 1]);
            MessageBox.Show($"Товар {catalog[listBoxCatalog.SelectedIndex + 1].Name} добавлен в корзину.", "Добавление в корзину", MessageBoxButtons.OK);
        }

        private void buttonOpenBasket_Click(object sender, EventArgs e)
        {
            FormBasket formbasket = new FormBasket(basket);
            formbasket.ShowDialog();
        }

        private void FormCatalog_Load(object sender, EventArgs e)
        {

        }

        private void buttonSortByName_Click(object sender, EventArgs e)
        {
            if (indicatorSortByName)
            {
                catalog.NameSort();
                indicatorSortByName = false;
                ShowCatalog();
            }
            else
            {
                catalog.NameSortReverse();
                indicatorSortByName = true;
                ShowCatalog();
            }
        }

        private void buttonSortByPrice_Click(object sender, EventArgs e)
        {
            if (indicatorSortByPrice)
            {
                catalog.PriceSort();
                indicatorSortByPrice = false;
                ShowCatalog();
            }
            else
            {
                catalog.PriceSortReverse();
                indicatorSortByPrice = true;
                ShowCatalog();
            }
        }
    }
}

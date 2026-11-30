using OnlineShop;

namespace WinFormOnlineShop_2026
{
    public partial class FormCatalog : Form
    {
        Catalog catalog = new Catalog();
        Cart cart = new Cart();
        public FormCatalog()
        {
            InitializeComponent();
            catalog.Add(new Product("Вертолет", 100, "игрушка веселая"));
            catalog.Add(new Product("Майка", 1005, "с принтом"));
            catalog.Add(new Product("Тапки", 250, "пляжные"));
            catalog.Add(new Product("Тетрадь", 17, "по информатике"));
            ShowCatalog();

            if (listBoxCatalog.Items.Count > 0)
            {
                listBoxCatalog.SelectedIndex = 0;
            }
        }

        void ShowCatalog()
        {
            listBoxCatalog.Items.Clear();
            int i = 0;
            foreach (Product product in catalog)
                listBoxCatalog.Items.Add($"{++i} {product}");

            if (listBoxCatalog.Items.Count > 0)
            {
                listBoxCatalog.SelectedIndex = 0;
            }
        }

        private void listBoxCatalog_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxCatalog.SelectedIndex != -1)
            {
                int catalogIndex = listBoxCatalog.SelectedIndex + 1;
                Product selectedProduct = catalog[catalogIndex];
                labelProductName.Text = selectedProduct.Name;
                labelDescription.Text = selectedProduct.Description;
                labelPrice.Text = $"{selectedProduct.Price} руб.";
            }
        }

        private void buttonShowCart_Click(object sender, EventArgs e)
        {
            FormCart formCart = new FormCart(cart);
            formCart.Show();
        }

        private void buttonAddToCart_Click(object sender, EventArgs e)
        {
            if (listBoxCatalog.SelectedIndex != -1)
            {
                int catalogIndex = listBoxCatalog.SelectedIndex + 1;
                Product selectedProduct = catalog[catalogIndex];
                cart.Add(selectedProduct);
                MessageBox.Show($"Товар   {selectedProduct.Name}   добавлен в корзину!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void buttonSortName_Click(object sender, EventArgs e)
        {
            catalog.SortByName();
            ShowCatalog();
        }

        private void buttonSortPrice_Click(object sender, EventArgs e)
        {
            catalog.SortByPrice();
            ShowCatalog();
        }
    }
}

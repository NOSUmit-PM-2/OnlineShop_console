using OnlineShop;

namespace WinFormOnlineShop_2026
{
    public partial class FormCatalog : Form
    {
        Catalog catalog = new Catalog();
        Cart userCart = new Cart();
        Product choosenProduct = null;
        bool SortByName = true;
        bool SortByPrice = true;

        public FormCatalog()
        {
            InitializeComponent();
            catalog.Add(new Product("Вертолет", 100, "игрушка"));
            catalog.Add(new Product("Майка", 1005, "с принтом"));
            catalog.Add(new Product("Тетрадь", 17, "в клетку"));
            catalog.Add(new Product("Тапки", 250, "пляжные"));
            catalog.Add(new Product("Карандаш", 17, "хороший"));
            catalog.Add(new Product("Борщ", 403, "красный"));

            ShowCatalog();
        }

        void ShowCatalog()
        {
            listBoxCatalog.Items.Clear();
            int i = 0;
            foreach (Product product in catalog)
                listBoxCatalog.Items.Add($"{++i} {product}");
        }

        private void listBoxCatalog_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxCatalog.SelectedItem != choosenProduct)
            {
                string text = listBoxCatalog.SelectedItem.ToString();
                int index = int.Parse(text.Split(' ')[0]);

                choosenProduct = catalog[index];
                labelProductName.Text = $"{choosenProduct.Name} - {choosenProduct.Price}";
                labelDescription.Text = choosenProduct.Description;
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            CartItem cartItem = new CartItem(choosenProduct);
            if (choosenProduct != null)
            {
                if (!userCart.Contains(cartItem.Product))
                    userCart.Add(choosenProduct);
                else
                    cartItem.Count++;

            }
        }

        private void buttonCart_Click(object sender, EventArgs e)
        {
            UserCart cartForm = new UserCart(userCart);
            cartForm.Show();
        }

        private void buttonSortByLetters_Click(object sender, EventArgs e)
        {
            IComparer<Product> comparer;

            if (SortByName)
                comparer = new ProductNameComparer();
            else
                comparer = new ReverseProductComparer<Product>(new ProductNameComparer());

            catalog.Sort(comparer);
            SortByName = !SortByName;

            ShowCatalog();
        }

        private void buttonSortByPrice_Click(object sender, EventArgs e)
        {
            IComparer<Product> comparer;
            if (SortByPrice)
                comparer = new ProductPriceComparer();
            else
                comparer = new ReverseProductComparer<Product>(new ProductPriceComparer());

            catalog.Sort(comparer);
            SortByPrice = !SortByPrice;

            ShowCatalog();
        }
    }
}

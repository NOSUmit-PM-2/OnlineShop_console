namespace WinFormOnlineShop_2026
{
    partial class FormCatalog
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelCatalog = new Panel();
            listBoxCatalog = new ListBox();
            label1 = new Label();
            splitter1 = new Splitter();
            panelProduct = new Panel();
            buttonSortByPrice = new Button();
            buttonSortByName = new Button();
            buttonOpenBasket = new Button();
            buttonAddToBasket = new Button();
            labelDescription = new Label();
            labelProductName = new Label();
            label2 = new Label();
            panelCatalog.SuspendLayout();
            panelProduct.SuspendLayout();
            SuspendLayout();
            // 
            // panelCatalog
            // 
            panelCatalog.Controls.Add(listBoxCatalog);
            panelCatalog.Controls.Add(label1);
            panelCatalog.Dock = DockStyle.Left;
            panelCatalog.Location = new Point(0, 0);
            panelCatalog.Name = "panelCatalog";
            panelCatalog.Size = new Size(252, 450);
            panelCatalog.TabIndex = 0;
            // 
            // listBoxCatalog
            // 
            listBoxCatalog.FormattingEnabled = true;
            listBoxCatalog.ItemHeight = 15;
            listBoxCatalog.Location = new Point(27, 63);
            listBoxCatalog.Name = "listBoxCatalog";
            listBoxCatalog.Size = new Size(179, 349);
            listBoxCatalog.TabIndex = 1;
            listBoxCatalog.SelectedIndexChanged += listBoxCatalog_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 30);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 0;
            label1.Text = "Список товаров";
            // 
            // splitter1
            // 
            splitter1.Location = new Point(252, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(3, 450);
            splitter1.TabIndex = 1;
            splitter1.TabStop = false;
            // 
            // panelProduct
            // 
            panelProduct.BackColor = SystemColors.ControlLight;
            panelProduct.Controls.Add(buttonSortByPrice);
            panelProduct.Controls.Add(buttonSortByName);
            panelProduct.Controls.Add(buttonOpenBasket);
            panelProduct.Controls.Add(buttonAddToBasket);
            panelProduct.Controls.Add(labelDescription);
            panelProduct.Controls.Add(labelProductName);
            panelProduct.Controls.Add(label2);
            panelProduct.Dock = DockStyle.Fill;
            panelProduct.Location = new Point(255, 0);
            panelProduct.Name = "panelProduct";
            panelProduct.Size = new Size(545, 450);
            panelProduct.TabIndex = 2;
            // 
            // buttonSortByPrice
            // 
            buttonSortByPrice.Location = new Point(6, 41);
            buttonSortByPrice.Name = "buttonSortByPrice";
            buttonSortByPrice.Size = new Size(147, 23);
            buttonSortByPrice.TabIndex = 7;
            buttonSortByPrice.Text = "Сортировать по цене";
            buttonSortByPrice.UseVisualStyleBackColor = true;
            buttonSortByPrice.Click += buttonSortByPrice_Click;
            // 
            // buttonSortByName
            // 
            buttonSortByName.Location = new Point(6, 12);
            buttonSortByName.Name = "buttonSortByName";
            buttonSortByName.Size = new Size(147, 23);
            buttonSortByName.TabIndex = 6;
            buttonSortByName.Text = "Сортировать по имени";
            buttonSortByName.UseVisualStyleBackColor = true;
            buttonSortByName.Click += buttonSortByName_Click;
            // 
            // buttonOpenBasket
            // 
            buttonOpenBasket.Location = new Point(111, 389);
            buttonOpenBasket.Name = "buttonOpenBasket";
            buttonOpenBasket.Size = new Size(286, 38);
            buttonOpenBasket.TabIndex = 5;
            buttonOpenBasket.Text = "Открыть корзину";
            buttonOpenBasket.UseVisualStyleBackColor = true;
            buttonOpenBasket.Click += buttonOpenBasket_Click;
            // 
            // buttonAddToBasket
            // 
            buttonAddToBasket.Location = new Point(111, 291);
            buttonAddToBasket.Name = "buttonAddToBasket";
            buttonAddToBasket.Size = new Size(286, 80);
            buttonAddToBasket.TabIndex = 4;
            buttonAddToBasket.Text = "Добавить в корзину";
            buttonAddToBasket.UseVisualStyleBackColor = true;
            buttonAddToBasket.Click += buttonAddToBasket_Click;
            // 
            // labelDescription
            // 
            labelDescription.BackColor = SystemColors.ActiveCaption;
            labelDescription.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelDescription.ForeColor = SystemColors.ActiveCaptionText;
            labelDescription.Location = new Point(111, 143);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(286, 132);
            labelDescription.TabIndex = 3;
            labelDescription.Text = "Название товара";
            // 
            // labelProductName
            // 
            labelProductName.AutoSize = true;
            labelProductName.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelProductName.Location = new Point(111, 103);
            labelProductName.Name = "labelProductName";
            labelProductName.Size = new Size(186, 30);
            labelProductName.TabIndex = 2;
            labelProductName.Text = "Название товара";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(111, 75);
            label2.Name = "label2";
            label2.Size = new Size(98, 15);
            label2.TabIndex = 1;
            label2.Text = "Карточка товара";
            // 
            // FormCatalog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelProduct);
            Controls.Add(splitter1);
            Controls.Add(panelCatalog);
            Name = "FormCatalog";
            Text = "Каталог";
            Load += FormCatalog_Load;
            panelCatalog.ResumeLayout(false);
            panelCatalog.PerformLayout();
            panelProduct.ResumeLayout(false);
            panelProduct.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCatalog;
        private Splitter splitter1;
        private Panel panelProduct;
        private ListBox listBoxCatalog;
        private Label label1;
        private Label labelProductName;
        private Label label2;
        private Label labelDescription;
        private Button buttonOpenBasket;
        private Button buttonAddToBasket;
        private Button buttonSortByPrice;
        private Button buttonSortByName;
    }
}

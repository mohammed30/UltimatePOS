using Guna.UI2.WinForms;
using Newtonsoft.Json;
using UltimatePOS.Core.Entities;
using UltimatePOS.WinForms.Controls;
using UltimatePOS.WinForms.Helpers;

namespace UltimatePOS.WinForms.Views;

public class POSView : UserControl
{
    private FlowLayoutPanel _categoryFilterPanel;
    private FlowLayoutPanel _productPanel;
    private DataGridView _cartGrid;
    private Guna2TextBox _txtSearch;
    private Label _lblTotal;
    private List<SaleItem> _cartItems = new();
    private decimal _total = 0;
    private List<Product> _allProducts = new();

    public POSView()
    {
        InitializeComponent();
        LoadCategories();
        LoadProducts();
    }

    private Label _lblSubtotal;
    private Label _lblDiscount;
    private Guna2Button _btnCharge;

    private void InitializeComponent()
    {
        this.Dock = DockStyle.Fill;
        this.BackColor = Color.White;

        // Cart Side (Right)
        var cartPanel = new Guna2Panel
        {
            Dock = DockStyle.Right,
            Width = 400,
            FillColor = Color.FromArgb(250, 248, 245),
            BorderThickness = 1,
            BorderColor = Color.LightGray,
            Padding = new Padding(15)
        };

        // Left Container (Search + Filter + Products)
        var leftPanel = new Guna2Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20)
        };

        // Top Search Bar
        _txtSearch = new Guna2TextBox
        {
            PlaceholderText = "Search by name, SKU or scan barcode...",
            Height = 45,
            Dock = DockStyle.Top,
            BorderRadius = 10,
            FillColor = Color.FromArgb(245, 245, 245),
            Margin = new Padding(0, 0, 0, 15)
        };
        _txtSearch.TextChanged += (s, e) => FilterProducts(_txtSearch.Text);

        // Category Filter Panel
        _categoryFilterPanel = new FlowLayoutPanel
        {
            Height = 60,
            Dock = DockStyle.Top,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 10, 0, 0)
        };

        // Product Panel
        _productPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent
        };

        // Cart UI Elements
        var lblTicket = new Label
        {
            Text = "The Ticket",
            Font = new Font("Segoe UI", 18, FontStyle.Italic | FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 76, 61),
            Dock = DockStyle.Top,
            Height = 50
        };

        _cartGrid = new DataGridView
        {
            Dock = DockStyle.Top,
            Height = 400,
            BackgroundColor = Color.FromArgb(250, 248, 245),
            BorderStyle = BorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        _cartGrid.Columns.Add("Name", "Product");
        _cartGrid.Columns.Add("Qty", "Qty");
        _cartGrid.Columns.Add("Price", "Price");

        // Totals Area
        var totalsPanel = new Guna2Panel { Dock = DockStyle.Bottom, Height = 250 };

        _lblSubtotal = new Label
        {
            Text = "Subtotal: $0.00",
            Font = new Font("Segoe UI", 10),
            Location = new Point(10, 10),
            AutoSize = true
        };

        _lblTotal = new Label
        {
            Text = "Total: $0.00",
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 76, 61),
            Location = new Point(10, 40),
            AutoSize = true
        };

        // Action Buttons
        var btnDiscount = CreateActionBtn("Discount", 10, 100);
        var btnCustom = CreateActionBtn("Custom", 190, 100);
        var btnSplit = CreateActionBtn("Split Pay", 10, 150);
        var btnCredit = CreateActionBtn("Credit", 190, 150);

        _btnCharge = new Guna2Button
        {
            Text = "Charge — $0.00",
            FillColor = Color.FromArgb(120, 115, 110),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Size = new Size(360, 50),
            Location = new Point(10, 200),
            BorderRadius = 10
        };
        _btnCharge.HoverState.FillColor = Color.FromArgb(41, 76, 61);
        _btnCharge.Click += (s, e) => ProcessSale();

        totalsPanel.Controls.Add(_lblSubtotal);
        totalsPanel.Controls.Add(_lblTotal);
        totalsPanel.Controls.Add(btnDiscount);
        totalsPanel.Controls.Add(btnCustom);
        totalsPanel.Controls.Add(btnSplit);
        totalsPanel.Controls.Add(btnCredit);
        totalsPanel.Controls.Add(_btnCharge);

        cartPanel.Controls.Add(_cartGrid);
        cartPanel.Controls.Add(totalsPanel);
        cartPanel.Controls.Add(lblTicket);

        leftPanel.Controls.Add(_productPanel);
        leftPanel.Controls.Add(_categoryFilterPanel);
        leftPanel.Controls.Add(_txtSearch);

        this.Controls.Add(leftPanel);
        this.Controls.Add(cartPanel);
    }

    private Guna2Button CreateActionBtn(string text, int x, int y)
    {
        return new Guna2Button
        {
            Text = text,
            Size = new Size(170, 40),
            Location = new Point(x, y),
            BorderRadius = 5,
            FillColor = Color.White,
            ForeColor = Color.Black,
            BorderThickness = 1,
            BorderColor = Color.LightGray,
            Font = new Font("Segoe UI", 9)
        };
    }

    private async void LoadCategories()
    {
        using var client = new HttpClient();
        try
        {
            var response = await client.GetStringAsync("http://localhost:5094/api/products/categories");
            var categories = JsonConvert.DeserializeObject<List<Category>>(response);

            _categoryFilterPanel.Controls.Clear();
            AddFilterButton("All", "الكل", 0);
            foreach (var cat in categories)
            {
                AddFilterButton(cat.NameEn, cat.NameAr, cat.Id);
            }
        }
        catch { }
    }

    private void AddFilterButton(string nameEn, string nameAr, int categoryId)
    {
        var btn = new Guna2Button
        {
            Text = LanguageManager.IsArabic ? nameAr : nameEn,
            FillColor = Color.FromArgb(245, 245, 245),
            ForeColor = Color.Black,
            BorderRadius = 15,
            Size = new Size(100, 35),
            Font = new Font("Segoe UI", 9),
            Margin = new Padding(5),
            ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton,
            Checked = categoryId == 0 // "All" is selected by default
        };
        
        // Hover State
        btn.HoverState.FillColor = Color.FromArgb(230, 230, 230);
        
        // Checked State (Selected)
        btn.CheckedState.FillColor = Color.FromArgb(41, 76, 61);
        btn.CheckedState.ForeColor = Color.White;

        btn.Click += (s, e) => FilterByCategory(categoryId);
        _categoryFilterPanel.Controls.Add(btn);
    }

    private void FilterByCategory(int categoryId)
    {
        var filtered = categoryId == 0 ? _allProducts : _allProducts.Where(p => p.CategoryId == categoryId).ToList();
        DisplayProducts(filtered);
    }

    private void FilterProducts(string query)
    {
        var filtered = _allProducts.Where(p => 
            p.NameEn.Contains(query, StringComparison.OrdinalIgnoreCase) || 
            p.NameAr.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (p.SKU != null && p.SKU.Contains(query, StringComparison.OrdinalIgnoreCase))
        ).ToList();
        DisplayProducts(filtered);
    }

    private async void LoadProducts()
    {
        using var client = new HttpClient();
        try
        {
            var response = await client.GetStringAsync("http://localhost:5094/api/products");
            _allProducts = JsonConvert.DeserializeObject<List<Product>>(response);
            DisplayProducts(_allProducts);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error loading products: " + ex.Message);
        }
    }

    private void DisplayProducts(List<Product> products)
    {
        _productPanel.Controls.Clear();
        foreach (var p in products)
        {
            var card = new ProductCard(p);
            card.OnAddToCart += (s, prod) => AddToCart(prod);
            _productPanel.Controls.Add(card);
        }
    }

    private void AddToCart(Product product)
    {
        var existing = _cartItems.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            _cartItems.Add(new SaleItem
            {
                ProductId = product.Id,
                Product = product,
                Quantity = 1,
                UnitPrice = product.Price
            });
        }
        UpdateCartUI();
    }

    private void UpdateCartUI()
    {
        _cartGrid.Rows.Clear();
        _total = 0;
        foreach (var item in _cartItems)
        {
            _cartGrid.Rows.Add(LanguageManager.IsArabic ? item.Product?.NameAr : item.Product?.NameEn, item.Quantity, item.TotalPrice.ToString("C"));
            _total += item.TotalPrice;
        }
        
        _lblSubtotal.Text = $"Subtotal: {_total:C}";
        _lblTotal.Text = $"Total: {_total:C}";
        _btnCharge.Text = $"Charge — {_total:C}";
        
        if (_total > 0)
            _btnCharge.FillColor = Color.FromArgb(41, 76, 61); // Green when active
        else
            _btnCharge.FillColor = Color.FromArgb(120, 115, 110); // Gray when empty
    }

    private async void ProcessSale()
    {
        if (!_cartItems.Any()) return;

        var sale = new Sale
        {
            SaleItems = _cartItems,
            TotalAmount = _total,
            Subtotal = _total,
            Discount = 0
        };

        using var client = new HttpClient();
        var content = new StringContent(JsonConvert.SerializeObject(sale), System.Text.Encoding.UTF8, "application/json");
        var response = await client.PostAsync("http://localhost:5094/api/sales", content);

        if (response.IsSuccessStatusCode)
        {
            MessageBox.Show(LanguageManager.IsArabic ? "تمت العملية بنجاح!" : "Sale processed successfully!");
            _cartItems.Clear();
            UpdateCartUI();
            LoadProducts(); // Refresh stock
        }
        else
        {
            MessageBox.Show("Error: " + await response.Content.ReadAsStringAsync());
        }
    }
}

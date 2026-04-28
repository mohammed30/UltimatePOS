using Guna.UI2.WinForms;
using UltimatePOS.Core.Entities;
using UltimatePOS.WinForms.Helpers;

namespace UltimatePOS.WinForms.Controls;

public class ProductCard : Guna2Panel
{
    private Product _product;
    public event EventHandler<Product>? OnAddToCart;

    public ProductCard(Product product)
    {
        _product = product;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        this.Size = new Size(180, 220);
        this.BorderRadius = 15;
        this.FillColor = Color.FromArgb(250, 248, 245); // Light beige
        this.BorderThickness = 1;
        this.BorderColor = Color.FromArgb(230, 225, 220);
        this.Margin = new Padding(10);
        this.Cursor = Cursors.Hand;

        var lblCategory = new Label
        {
            Text = LanguageManager.IsArabic ? _product.Category?.NameAr : _product.Category?.NameEn,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 8),
            Location = new Point(15, 15),
            AutoSize = true
        };

        var lblName = new Label
        {
            Text = LanguageManager.IsArabic ? _product.NameAr : _product.NameEn,
            ForeColor = Color.Black,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Location = new Point(15, 40),
            Size = new Size(150, 45),
            TextAlign = ContentAlignment.TopLeft
        };

        var lblPrice = new Label
        {
            Text = $"${_product.Price:F2}",
            ForeColor = Color.FromArgb(41, 76, 61), // Dark Green
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            Location = new Point(15, 180),
            AutoSize = true
        };

        var lblStock = new Label
        {
            Text = $"{_product.StockQuantity} left",
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 8),
            Location = new Point(120, 185),
            AutoSize = true
        };

        this.Controls.Add(lblCategory);
        this.Controls.Add(lblName);
        this.Controls.Add(lblPrice);
        this.Controls.Add(lblStock);

        this.Click += (s, e) => OnAddToCart?.Invoke(this, _product);
        foreach (Control ctrl in this.Controls)
        {
            ctrl.Click += (s, e) => OnAddToCart?.Invoke(this, _product);
        }
    }
}

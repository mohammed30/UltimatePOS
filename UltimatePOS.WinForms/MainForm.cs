using Guna.UI2.WinForms;
using UltimatePOS.WinForms.Helpers;
using UltimatePOS.WinForms.Views;

namespace UltimatePOS.WinForms;

public partial class MainForm : Form
{
    private Guna2Panel _sidebar;
    private Guna2Panel _contentPanel;
    private Guna2Button _btnLang;

    public MainForm()
    {
        SetupUI();
        ShowView(new POSView());
    }

    private void SetupUI()
    {
        this.Size = new Size(1300, 850);
        this.WindowState = FormWindowState.Maximized;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Creative Teq POS";
        this.BackColor = Color.White;

        // Sidebar
        _sidebar = new Guna2Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            FillColor = Color.FromArgb(250, 248, 245),
            BorderThickness = 1,
            BorderColor = Color.FromArgb(230, 225, 220)
        };

        var logo = new Label
        {
            Text = "Creative Teq POS",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 76, 61),
            Location = new Point(20, 20),
            Size = new Size(180, 60)
        };
        _sidebar.Controls.Add(logo);

        AddMenuButton("Sell", 100, true);
        AddMenuButton("Invoices", 160, false);
        AddMenuButton("Products", 220, false);
        AddMenuButton("Customers", 280, false);
        AddMenuButton("Dashboard", 340, false);

        // Language Toggle
        _btnLang = new Guna2Button
        {
            Text = "العربية",
            Size = new Size(100, 40),
            Location = new Point(50, 750),
            BorderRadius = 10,
            FillColor = Color.FromArgb(41, 76, 61)
        };
        _btnLang.Click += (s, e) => ToggleLanguage();
        _sidebar.Controls.Add(_btnLang);

        // Content
        _contentPanel = new Guna2Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        this.Controls.Add(_contentPanel);
        this.Controls.Add(_sidebar);
    }

    private void AddMenuButton(string text, int y, bool active)
    {
        var btn = new Guna2Button
        {
            Text = text,
            Size = new Size(180, 50),
            Location = new Point(20, y),
            BorderRadius = 10,
            FillColor = active ? Color.FromArgb(41, 76, 61) : Color.Transparent,
            ForeColor = active ? Color.White : Color.FromArgb(41, 76, 61),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Left,
            ImageOffset = new Point(10, 0)
        };
        _sidebar.Controls.Add(btn);
    }

    private void ShowView(Control view)
    {
        _contentPanel.Controls.Clear();
        view.Dock = DockStyle.Fill;
        _contentPanel.Controls.Add(view);
    }

    private void ToggleLanguage()
    {
        string newLang = LanguageManager.CurrentLanguage == "en" ? "ar" : "en";
        LanguageManager.SetLanguage(newLang);
        
        // Refresh UI
        this.Controls.Clear();
        SetupUI();
        ShowView(new POSView());
        
        // Handle RTL
        if (newLang == "ar")
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
        }
        else
        {
            this.RightToLeft = RightToLeft.No;
            this.RightToLeftLayout = false;
        }
    }
}

using System.Diagnostics;

namespace CaesarCipher;

public partial class MainForm : Form
{
    //  Цветовая палитра 
    private static readonly Color Navy800 = Color.FromArgb(26, 39, 68);    // #1A2744
    private static readonly Color Navy700 = Color.FromArgb(27, 57, 104);   // #1B3968
    private static readonly Color Navy600 = Color.FromArgb(36, 76, 136);   // #244C88
    private static readonly Color Navy500 = Color.FromArgb(45, 95, 168);   // #2D5FA8
    private static readonly Color Navy100 = Color.FromArgb(213, 220, 233); // #D5DCE9
    private static readonly Color Navy50 = Color.FromArgb(238, 241, 247); // #EEF1F7

    private static readonly Color Gold500 = Color.FromArgb(201, 168, 76);  // #C9A84C
    private static readonly Color Gold400 = Color.FromArgb(212, 168, 50);  // #D4A832
    private static readonly Color Gold300 = Color.FromArgb(231, 191, 86);  // #E7BF56
    private static readonly Color Gold100 = Color.FromArgb(249, 237, 204); // #F9EDCC
    private static readonly Color Gold50 = Color.FromArgb(253, 248, 237); // #FDF8ED

    private static readonly Color BgLight = Color.FromArgb(240, 242, 248); // #F0F2F8

    public MainForm()
    {
        InitializeComponent();
        ApplyTheme();
        LoadIcon();
    }

    private void LoadIcon()
    {
        try
        {
            string icoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "app_icon.ico");
            string pngPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "app_icon.png");

            if (File.Exists(icoPath))
            {
                this.Icon = new Icon(icoPath);
            }

            if (File.Exists(pngPath))
            {
                picLogo.Image = Image.FromFile(pngPath);
            }
        }
        catch
        {

        }
    }

    private void ApplyTheme()
    {
        // Форма
        this.BackColor = BgLight;

        // Вкладка «Рабочая панель»
        tabWork.BackColor = Navy50;
        tabWork.ForeColor = Navy800;

        // Вкладка «Информация»
        tabInfo.BackColor = Navy50;
        tabInfo.ForeColor = Navy800;

        // Сам TabControl
        mainTabControl.BackColor = BgLight;

        // Панель заголовка
        headerPanel.BackColor = Navy800;

        // Кнопки
        btnEncrypt.BackColor = Navy700;
        btnEncrypt.ForeColor = Color.White;
        btnEncrypt.FlatStyle = FlatStyle.Flat;
        btnEncrypt.FlatAppearance.BorderSize = 0;

        btnDecrypt.BackColor = Gold500;
        btnDecrypt.ForeColor = Navy800;
        btnDecrypt.FlatStyle = FlatStyle.Flat;
        btnDecrypt.FlatAppearance.BorderSize = 0;

        btnClear.BackColor = Navy100;
        btnClear.ForeColor = Navy700;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.FlatAppearance.BorderSize = 0;

        btnCopy.BackColor = Navy100;
        btnCopy.ForeColor = Navy700;
        btnCopy.FlatStyle = FlatStyle.Flat;
        btnCopy.FlatAppearance.BorderSize = 0;

        btnSwap.BackColor = Gold100;
        btnSwap.ForeColor = Navy700;
        btnSwap.FlatStyle = FlatStyle.Flat;
        btnSwap.FlatAppearance.BorderSize = 0;

        // Текстовые поля
        txtInput.BackColor = Color.White;
        txtInput.ForeColor = Navy800;
        txtInput.BorderStyle = BorderStyle.FixedSingle;

        txtResult.BackColor = Gold50;
        txtResult.ForeColor = Navy800;
        txtResult.BorderStyle = BorderStyle.FixedSingle;

        // Поле ключа
        numKey.BackColor = Color.White;
        numKey.ForeColor = Navy800;

        // Лейблы
        lblInput.ForeColor = Navy800;
        lblKey.ForeColor = Navy800;
        lblResult.ForeColor = Navy800;
        lblKeyInfo.ForeColor = Navy600;

        // LinkLabel - ссылка на Википедию
        linkWikipedia.LinkColor = Navy500;
        linkWikipedia.ActiveLinkColor = Gold400;
        linkWikipedia.VisitedLinkColor = Navy600;

        // Информационные лейблы
        lblInfoTitle.ForeColor = Navy800;
        lblInfoDesc.ForeColor = Navy600;
        lblStep1Title.ForeColor = Navy800;
        lblStep1Text.ForeColor = Color.FromArgb(80, 80, 100);
        lblStep2Title.ForeColor = Navy800;
        lblStep2Text.ForeColor = Color.FromArgb(80, 80, 100);
        lblStep3Title.ForeColor = Navy800;
        lblStep3Text.ForeColor = Color.FromArgb(80, 80, 100);
        lblStep4Title.ForeColor = Navy800;
        lblStep4Text.ForeColor = Color.FromArgb(80, 80, 100);
        lblSecurityTitle.ForeColor = Color.FromArgb(180, 100, 20);
        lblSecurityText.ForeColor = Color.FromArgb(140, 90, 30);
        pnlSecurity.BackColor = Color.FromArgb(255, 248, 230);
    }

    //  Кнопка «Зашифровать» 
    private void btnEncrypt_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtInput.Text))
        {
            MessageBox.Show("Введите текст для шифрования!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtInput.Focus();
            return;
        }

        int key = (int)numKey.Value;
        string result = CaesarCipherLogic.Process(txtInput.Text, key, decrypt: false);
        txtResult.Text = result;
        lblResultStatus.Text = "✓ Зашифровано";
        lblResultStatus.ForeColor = Navy700;
    }

    //  Кнопка «Расшифровать» 
    private void btnDecrypt_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtInput.Text))
        {
            MessageBox.Show("Введите текст для расшифровки!", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtInput.Focus();
            return;
        }

        int key = (int)numKey.Value;
        string result = CaesarCipherLogic.Process(txtInput.Text, key, decrypt: true);
        txtResult.Text = result;
        lblResultStatus.Text = "✓ Расшифровано";
        lblResultStatus.ForeColor = Gold500;
    }

    //  Кнопка «Очистить» 
    private void btnClear_Click(object sender, EventArgs e)
    {
        txtInput.Clear();
        txtResult.Clear();
        lblResultStatus.Text = "";
    }

    //  Кнопка «Копировать» 
    private void btnCopy_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtResult.Text))
        {
            Clipboard.SetText(txtResult.Text);
            MessageBox.Show("Результат скопирован в буфер обмена!", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    //  Кнопка «Перенести → Ввод» 
    private void btnSwap_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtResult.Text))
        {
            txtInput.Text = txtResult.Text;
            txtResult.Clear();
            lblResultStatus.Text = "";
        }
    }

    //  Ссылка на Википедию 
    private void linkWikipedia_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://ru.wikipedia.org/wiki/Шифр_Цезаря",
                UseShellExecute = true
            });
            linkWikipedia.LinkVisited = true;
        }
        catch
        {
            MessageBox.Show("Не удалось открыть ссылку в браузере.", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    //  Подсчёт символов 
    private void txtInput_TextChanged(object sender, EventArgs e)
    {
        lblCharCount.Text = $"Символов: {txtInput.Text.Length}";
    }

    private void txtResult_TextChanged(object sender, EventArgs e)
    {

    }
}

namespace CaesarCipher
{
    partial class MainForm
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
            mainTabControl = new TabControl();
            tabWork = new TabPage();
            pnlInputCard = new Panel();
            lblInput = new Label();
            txtInput = new TextBox();
            lblCharCount = new Label();
            pnlKeyCard = new Panel();
            lblKey = new Label();
            numKey = new NumericUpDown();
            lblKeyInfo = new Label();
            btnEncrypt = new Button();
            btnDecrypt = new Button();
            btnClear = new Button();
            pnlResultCard = new Panel();
            lblResult = new Label();
            lblResultStatus = new Label();
            txtResult = new TextBox();
            btnCopy = new Button();
            btnSwap = new Button();
            tabInfo = new TabPage();
            lblInfoTitle = new Label();
            lblInfoDesc = new Label();
            lblStep1Num = new Label();
            lblStep1Title = new Label();
            lblStep1Text = new Label();
            lblStep2Num = new Label();
            lblStep2Title = new Label();
            lblStep2Text = new Label();
            lblStep3Num = new Label();
            lblStep3Title = new Label();
            lblStep3Text = new Label();
            lblStep4Num = new Label();
            lblStep4Title = new Label();
            lblStep4Text = new Label();
            pnlSecurity = new Panel();
            lblSecurityTitle = new Label();
            lblSecurityText = new Label();
            linkWikipedia = new LinkLabel();
            headerPanel = new Panel();
            lblHeaderTitle = new Label();
            lblHeaderSubtitle = new Label();
            picLogo = new PictureBox();
            mainTabControl.SuspendLayout();
            tabWork.SuspendLayout();
            pnlInputCard.SuspendLayout();
            pnlKeyCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numKey).BeginInit();
            pnlResultCard.SuspendLayout();
            tabInfo.SuspendLayout();
            pnlSecurity.SuspendLayout();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // mainTabControl
            // 
            mainTabControl.Controls.Add(tabWork);
            mainTabControl.Controls.Add(tabInfo);
            mainTabControl.Dock = DockStyle.Fill;
            mainTabControl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            mainTabControl.ItemSize = new Size(200, 36);
            mainTabControl.Location = new Point(0, 60);
            mainTabControl.Name = "mainTabControl";
            mainTabControl.Padding = new Point(12, 6);
            mainTabControl.SelectedIndex = 0;
            mainTabControl.Size = new Size(630, 622);
            mainTabControl.SizeMode = TabSizeMode.Fixed;
            mainTabControl.TabIndex = 0;
            // 
            // tabWork
            // 
            tabWork.Controls.Add(pnlInputCard);
            tabWork.Controls.Add(pnlKeyCard);
            tabWork.Controls.Add(btnEncrypt);
            tabWork.Controls.Add(btnDecrypt);
            tabWork.Controls.Add(btnClear);
            tabWork.Controls.Add(pnlResultCard);
            tabWork.Location = new Point(4, 40);
            tabWork.Name = "tabWork";
            tabWork.Padding = new Padding(16);
            tabWork.Size = new Size(622, 578);
            tabWork.TabIndex = 0;
            tabWork.Text = "🔒 Рабочая панель";
            tabWork.UseVisualStyleBackColor = true;
            // 
            // pnlInputCard
            // 
            pnlInputCard.BackColor = Color.White;
            pnlInputCard.Controls.Add(lblInput);
            pnlInputCard.Controls.Add(txtInput);
            pnlInputCard.Controls.Add(lblCharCount);
            pnlInputCard.Location = new Point(16, 16);
            pnlInputCard.Name = "pnlInputCard";
            pnlInputCard.Padding = new Padding(12);
            pnlInputCard.Size = new Size(590, 200);
            pnlInputCard.TabIndex = 0;
            // 
            // lblInput
            // 
            lblInput.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblInput.ForeColor = Color.FromArgb(26, 39, 68);
            lblInput.Location = new Point(12, 10);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(200, 24);
            lblInput.TabIndex = 0;
            lblInput.Text = "1. Исходный текст";
            // 
            // txtInput
            // 
            txtInput.Font = new Font("Segoe UI", 10F);
            txtInput.Location = new Point(12, 40);
            txtInput.Multiline = true;
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = ScrollBars.Vertical;
            txtInput.Size = new Size(564, 120);
            txtInput.TabIndex = 1;
            txtInput.TextChanged += txtInput_TextChanged;
            // 
            // lblCharCount
            // 
            lblCharCount.Font = new Font("Segoe UI", 9F);
            lblCharCount.ForeColor = Color.Gray;
            lblCharCount.Location = new Point(12, 166);
            lblCharCount.Name = "lblCharCount";
            lblCharCount.Size = new Size(200, 20);
            lblCharCount.TabIndex = 2;
            lblCharCount.Text = "Символов: 0";
            // 
            // pnlKeyCard
            // 
            pnlKeyCard.BackColor = Color.White;
            pnlKeyCard.Controls.Add(lblKey);
            pnlKeyCard.Controls.Add(numKey);
            pnlKeyCard.Controls.Add(lblKeyInfo);
            pnlKeyCard.Location = new Point(16, 226);
            pnlKeyCard.Name = "pnlKeyCard";
            pnlKeyCard.Padding = new Padding(12);
            pnlKeyCard.Size = new Size(590, 80);
            pnlKeyCard.TabIndex = 1;
            // 
            // lblKey
            // 
            lblKey.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKey.ForeColor = Color.FromArgb(26, 39, 68);
            lblKey.Location = new Point(12, 10);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(140, 24);
            lblKey.TabIndex = 0;
            lblKey.Text = "2. Ключ сдвига";
            // 
            // numKey
            // 
            numKey.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numKey.Location = new Point(160, 8);
            numKey.Maximum = new decimal(new int[] { 25, 0, 0, 0 });
            numKey.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numKey.Name = "numKey";
            numKey.Size = new Size(80, 34);
            numKey.TabIndex = 1;
            numKey.TextAlign = HorizontalAlignment.Center;
            numKey.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblKeyInfo
            // 
            lblKeyInfo.Font = new Font("Segoe UI", 9F);
            lblKeyInfo.ForeColor = Color.FromArgb(36, 76, 136);
            lblKeyInfo.Location = new Point(260, 12);
            lblKeyInfo.Name = "lblKeyInfo";
            lblKeyInfo.Size = new Size(320, 40);
            lblKeyInfo.TabIndex = 2;
            lblKeyInfo.Text = "Каждая буква сдвигается на N позиций в алфавите";
            // 
            // btnEncrypt
            // 
            btnEncrypt.Cursor = Cursors.Hand;
            btnEncrypt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEncrypt.Location = new Point(16, 320);
            btnEncrypt.Name = "btnEncrypt";
            btnEncrypt.Size = new Size(190, 44);
            btnEncrypt.TabIndex = 2;
            btnEncrypt.Text = "🔒 Зашифровать";
            btnEncrypt.Click += btnEncrypt_Click;
            // 
            // btnDecrypt
            // 
            btnDecrypt.Cursor = Cursors.Hand;
            btnDecrypt.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDecrypt.Location = new Point(216, 320);
            btnDecrypt.Name = "btnDecrypt";
            btnDecrypt.Size = new Size(190, 44);
            btnDecrypt.TabIndex = 3;
            btnDecrypt.Text = "🔓 Расшифровать";
            btnDecrypt.Click += btnDecrypt_Click;
            // 
            // btnClear
            // 
            btnClear.Cursor = Cursors.Hand;
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.Location = new Point(416, 320);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 44);
            btnClear.TabIndex = 4;
            btnClear.Text = "Очистить";
            btnClear.Click += btnClear_Click;
            // 
            // pnlResultCard
            // 
            pnlResultCard.BackColor = Color.FromArgb(253, 248, 237);
            pnlResultCard.Controls.Add(lblResult);
            pnlResultCard.Controls.Add(lblResultStatus);
            pnlResultCard.Controls.Add(txtResult);
            pnlResultCard.Controls.Add(btnCopy);
            pnlResultCard.Controls.Add(btnSwap);
            pnlResultCard.Location = new Point(16, 380);
            pnlResultCard.Name = "pnlResultCard";
            pnlResultCard.Padding = new Padding(12);
            pnlResultCard.Size = new Size(590, 170);
            pnlResultCard.TabIndex = 5;
            // 
            // lblResult
            // 
            lblResult.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResult.ForeColor = Color.FromArgb(26, 39, 68);
            lblResult.Location = new Point(12, 8);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(100, 24);
            lblResult.TabIndex = 0;
            lblResult.Text = "Результат";
            // 
            // lblResultStatus
            // 
            lblResultStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblResultStatus.ForeColor = Color.FromArgb(27, 57, 104);
            lblResultStatus.Location = new Point(112, 10);
            lblResultStatus.Name = "lblResultStatus";
            lblResultStatus.Size = new Size(200, 20);
            lblResultStatus.TabIndex = 1;
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Consolas", 11F);
            txtResult.Location = new Point(12, 36);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.ScrollBars = ScrollBars.Vertical;
            txtResult.Size = new Size(564, 90);
            txtResult.TabIndex = 2;
            txtResult.TextChanged += txtResult_TextChanged;
            // 
            // btnCopy
            // 
            btnCopy.Cursor = Cursors.Hand;
            btnCopy.Font = new Font("Segoe UI", 9F);
            btnCopy.Location = new Point(320, 132);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(130, 30);
            btnCopy.TabIndex = 3;
            btnCopy.Text = "📋 Копировать";
            btnCopy.Click += btnCopy_Click;
            // 
            // btnSwap
            // 
            btnSwap.Cursor = Cursors.Hand;
            btnSwap.Font = new Font("Segoe UI", 9F);
            btnSwap.Location = new Point(456, 132);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(120, 30);
            btnSwap.TabIndex = 4;
            btnSwap.Text = "⇄ Перенести";
            btnSwap.Click += btnSwap_Click;
            // 
            // tabInfo
            // 
            tabInfo.Controls.Add(lblInfoTitle);
            tabInfo.Controls.Add(lblInfoDesc);
            tabInfo.Controls.Add(lblStep1Num);
            tabInfo.Controls.Add(lblStep1Title);
            tabInfo.Controls.Add(lblStep1Text);
            tabInfo.Controls.Add(lblStep2Num);
            tabInfo.Controls.Add(lblStep2Title);
            tabInfo.Controls.Add(lblStep2Text);
            tabInfo.Controls.Add(lblStep3Num);
            tabInfo.Controls.Add(lblStep3Title);
            tabInfo.Controls.Add(lblStep3Text);
            tabInfo.Controls.Add(lblStep4Num);
            tabInfo.Controls.Add(lblStep4Title);
            tabInfo.Controls.Add(lblStep4Text);
            tabInfo.Controls.Add(pnlSecurity);
            tabInfo.Controls.Add(linkWikipedia);
            tabInfo.Location = new Point(4, 40);
            tabInfo.Name = "tabInfo";
            tabInfo.Padding = new Padding(16);
            tabInfo.Size = new Size(622, 578);
            tabInfo.TabIndex = 1;
            tabInfo.Text = "📖 Информация";
            tabInfo.UseVisualStyleBackColor = true;
            // 
            // lblInfoTitle
            // 
            lblInfoTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblInfoTitle.ForeColor = Color.FromArgb(26, 39, 68);
            lblInfoTitle.Location = new Point(16, 16);
            lblInfoTitle.Name = "lblInfoTitle";
            lblInfoTitle.Size = new Size(580, 30);
            lblInfoTitle.TabIndex = 0;
            lblInfoTitle.Text = "🛡️ Шифр Цезаря";
            // 
            // lblInfoDesc
            // 
            lblInfoDesc.Font = new Font("Segoe UI", 10F);
            lblInfoDesc.ForeColor = Color.FromArgb(36, 76, 136);
            lblInfoDesc.Location = new Point(16, 49);
            lblInfoDesc.Name = "lblInfoDesc";
            lblInfoDesc.Size = new Size(580, 56);
            lblInfoDesc.TabIndex = 1;
            lblInfoDesc.Text = "Один из древнейших методов шифрования, названный в честь римского полководца Юлия Цезаря.";
            // 
            // lblStep1Num
            // 
            lblStep1Num.BackColor = Color.FromArgb(27, 57, 104);
            lblStep1Num.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStep1Num.ForeColor = Color.White;
            lblStep1Num.Location = new Point(17, 103);
            lblStep1Num.Name = "lblStep1Num";
            lblStep1Num.Size = new Size(30, 32);
            lblStep1Num.TabIndex = 2;
            lblStep1Num.Text = "1";
            lblStep1Num.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblStep1Title
            // 
            lblStep1Title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStep1Title.Location = new Point(57, 103);
            lblStep1Title.Name = "lblStep1Title";
            lblStep1Title.Size = new Size(300, 24);
            lblStep1Title.TabIndex = 3;
            lblStep1Title.Text = "Введите исходный текст";
            // 
            // lblStep1Text
            // 
            lblStep1Text.Font = new Font("Segoe UI", 9F);
            lblStep1Text.Location = new Point(57, 127);
            lblStep1Text.Name = "lblStep1Text";
            lblStep1Text.Size = new Size(540, 71);
            lblStep1Text.TabIndex = 4;
            lblStep1Text.Text = "В поле ввода на вкладке «Рабочая панель» введите текст,\nкоторый вы хотите зашифровать или расшифровать.\nПоддерживаются русский и английский алфавиты.";
            // 
            // lblStep2Num
            // 
            lblStep2Num.BackColor = Color.FromArgb(201, 168, 76);
            lblStep2Num.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStep2Num.ForeColor = Color.FromArgb(26, 39, 68);
            lblStep2Num.Location = new Point(16, 193);
            lblStep2Num.Name = "lblStep2Num";
            lblStep2Num.Size = new Size(30, 30);
            lblStep2Num.TabIndex = 5;
            lblStep2Num.Text = "2";
            lblStep2Num.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblStep2Title
            // 
            lblStep2Title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStep2Title.Location = new Point(56, 193);
            lblStep2Title.Name = "lblStep2Title";
            lblStep2Title.Size = new Size(300, 22);
            lblStep2Title.TabIndex = 6;
            lblStep2Title.Text = "Выберите ключ сдвига";
            // 
            // lblStep2Text
            // 
            lblStep2Text.Font = new Font("Segoe UI", 9F);
            lblStep2Text.Location = new Point(56, 217);
            lblStep2Text.Name = "lblStep2Text";
            lblStep2Text.Size = new Size(540, 61);
            lblStep2Text.TabIndex = 7;
            lblStep2Text.Text = "Установите число от 1 до 25. Это число определяет,\nна сколько позиций в алфавите будут сдвигаться буквы.\nКлюч «3» — исторический ключ Юлия Цезаря.";
            // 
            // lblStep3Num
            // 
            lblStep3Num.BackColor = Color.FromArgb(27, 57, 104);
            lblStep3Num.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStep3Num.ForeColor = Color.White;
            lblStep3Num.Location = new Point(16, 278);
            lblStep3Num.Name = "lblStep3Num";
            lblStep3Num.Size = new Size(30, 30);
            lblStep3Num.TabIndex = 8;
            lblStep3Num.Text = "3";
            lblStep3Num.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblStep3Title
            // 
            lblStep3Title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStep3Title.Location = new Point(56, 278);
            lblStep3Title.Name = "lblStep3Title";
            lblStep3Title.Size = new Size(300, 22);
            lblStep3Title.TabIndex = 9;
            lblStep3Title.Text = "Нажмите кнопку действия";
            // 
            // lblStep3Text
            // 
            lblStep3Text.Font = new Font("Segoe UI", 9F);
            lblStep3Text.Location = new Point(56, 302);
            lblStep3Text.Name = "lblStep3Text";
            lblStep3Text.Size = new Size(540, 56);
            lblStep3Text.TabIndex = 10;
            lblStep3Text.Text = "Нажмите «Зашифровать» для кодирования или\n«Расшифровать» для декодирования. Результат\nпоявится в блоке ниже.";
            // 
            // lblStep4Num
            // 
            lblStep4Num.BackColor = Color.FromArgb(201, 168, 76);
            lblStep4Num.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblStep4Num.ForeColor = Color.FromArgb(26, 39, 68);
            lblStep4Num.Location = new Point(17, 366);
            lblStep4Num.Name = "lblStep4Num";
            lblStep4Num.Size = new Size(30, 30);
            lblStep4Num.TabIndex = 11;
            lblStep4Num.Text = "4";
            lblStep4Num.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblStep4Title
            // 
            lblStep4Title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStep4Title.Location = new Point(57, 366);
            lblStep4Title.Name = "lblStep4Title";
            lblStep4Title.Size = new Size(300, 22);
            lblStep4Title.TabIndex = 12;
            lblStep4Title.Text = "Используйте результат";
            // 
            // lblStep4Text
            // 
            lblStep4Text.Font = new Font("Segoe UI", 9F);
            lblStep4Text.Location = new Point(57, 390);
            lblStep4Text.Name = "lblStep4Text";
            lblStep4Text.Size = new Size(540, 40);
            lblStep4Text.TabIndex = 13;
            lblStep4Text.Text = "Скопируйте результат в буфер обмена или\nперенесите в поле ввода для дальнейшей обработки.";
            // 
            // pnlSecurity
            // 
            pnlSecurity.BorderStyle = BorderStyle.FixedSingle;
            pnlSecurity.Controls.Add(lblSecurityTitle);
            pnlSecurity.Controls.Add(lblSecurityText);
            pnlSecurity.Location = new Point(17, 440);
            pnlSecurity.Name = "pnlSecurity";
            pnlSecurity.Size = new Size(590, 72);
            pnlSecurity.TabIndex = 14;
            // 
            // lblSecurityTitle
            // 
            lblSecurityTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSecurityTitle.ForeColor = Color.FromArgb(180, 100, 20);
            lblSecurityTitle.Location = new Point(10, 8);
            lblSecurityTitle.Name = "lblSecurityTitle";
            lblSecurityTitle.Size = new Size(570, 20);
            lblSecurityTitle.TabIndex = 0;
            lblSecurityTitle.Text = "⚠️ Важно: шифр Цезаря не обеспечивает реальной защиты!";
            // 
            // lblSecurityText
            // 
            lblSecurityText.Font = new Font("Segoe UI", 9F);
            lblSecurityText.Location = new Point(10, 30);
            lblSecurityText.Name = "lblSecurityText";
            lblSecurityText.Size = new Size(570, 40);
            lblSecurityText.TabIndex = 1;
            lblSecurityText.Text = "Он легко взламывается перебором (25 вариантов) или частотным анализом.\nДанное приложение создано исключительно в образовательных целях.";
            // 
            // linkWikipedia
            // 
            linkWikipedia.Font = new Font("Segoe UI", 10F, FontStyle.Underline);
            linkWikipedia.Location = new Point(17, 524);
            linkWikipedia.Name = "linkWikipedia";
            linkWikipedia.Size = new Size(400, 24);
            linkWikipedia.TabIndex = 15;
            linkWikipedia.TabStop = true;
            linkWikipedia.Text = "🔗 Подробнее в Википедии: Шифр Цезаря";
            linkWikipedia.LinkClicked += linkWikipedia_LinkClicked;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(26, 39, 68);
            headerPanel.Controls.Add(lblHeaderTitle);
            headerPanel.Controls.Add(lblHeaderSubtitle);
            headerPanel.Controls.Add(picLogo);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(630, 60);
            headerPanel.TabIndex = 1;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(58, 4);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(400, 35);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "Шифр Цезаря";
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.Font = new Font("Segoe UI", 9F);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(213, 220, 233);
            lblHeaderSubtitle.Location = new Point(62, 36);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(400, 20);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "Инструмент шифрования и расшифровки текста";
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Location = new Point(14, 10);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(42, 42);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(240, 242, 248);
            ClientSize = new Size(630, 682);
            Controls.Add(mainTabControl);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Шифр Цезаря";
            mainTabControl.ResumeLayout(false);
            tabWork.ResumeLayout(false);
            pnlInputCard.ResumeLayout(false);
            pnlInputCard.PerformLayout();
            pnlKeyCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numKey).EndInit();
            pnlResultCard.ResumeLayout(false);
            pnlResultCard.PerformLayout();
            tabInfo.ResumeLayout(false);
            pnlSecurity.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // ─── Элементы формы ───
        private TabControl mainTabControl;
        private TabPage tabWork;
        private TabPage tabInfo;

        // Панель заголовка
        private Panel headerPanel;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private PictureBox picLogo;

        // Вкладка «Рабочая панель»
        private Panel pnlInputCard;
        private Label lblInput;
        private TextBox txtInput;
        private Label lblCharCount;

        private Panel pnlKeyCard;
        private Label lblKey;
        private NumericUpDown numKey;
        private Label lblKeyInfo;

        private Button btnEncrypt;
        private Button btnDecrypt;
        private Button btnClear;

        private Panel pnlResultCard;
        private Label lblResult;
        private TextBox txtResult;
        private Label lblResultStatus;
        private Button btnCopy;
        private Button btnSwap;

        // Вкладка «Информация»
        private Label lblInfoTitle;
        private Label lblInfoDesc;

        private Label lblStep1Num;
        private Label lblStep1Title;
        private Label lblStep1Text;

        private Label lblStep2Num;
        private Label lblStep2Title;
        private Label lblStep2Text;

        private Label lblStep3Num;
        private Label lblStep3Title;
        private Label lblStep3Text;

        private Label lblStep4Num;
        private Label lblStep4Title;
        private Label lblStep4Text;

        private Panel pnlSecurity;
        private Label lblSecurityTitle;
        private Label lblSecurityText;

        private LinkLabel linkWikipedia;
    }
}

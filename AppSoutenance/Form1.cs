using AppSoutenance.Helpers;
using AppSoutenance.Services;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace AppSoutenance
{
    public partial class fmrConnection : Form
    {
        private readonly AuthentificationService _authService;
        private FormValidator _validator = null!;
        private bool _isLoading = false;
        private Color _emailBorderColor = UITheme.BorderColor;
        private Color _passwordBorderColor = UITheme.BorderColor;

        public fmrConnection()
        {
            InitializeComponent();
            _authService = new AuthentificationService();
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.DoubleBuffered = true;

            // Carte : coins arrondis
            pnlCard.Paint += PnlCard_Paint;

            // Icone cercle
            pnlIcon.Paint += PnlIcon_Paint;

            // Champs de saisie
            StyleInputPanel(pnlEmail, txtEmail);
            StyleInputPanel(pnlPassword, txtPassword);

            // Boutons
            ApplyModernButtonStyle(btnLogin, UITheme.PrimaryColor, UITheme.PrimaryDarkColor);
            ApplyOutlineButtonStyle(btnCancel);

            // Focus effects
            txtEmail.GotFocus += (s, e) => SetInputFocus(pnlEmail, true);
            txtEmail.LostFocus += (s, e) => SetInputFocus(pnlEmail, false);
            txtPassword.GotFocus += (s, e) => SetInputFocus(pnlPassword, true);
            txtPassword.LostFocus += (s, e) => SetInputFocus(pnlPassword, false);

            pnlEmail.Paint += InputPanel_Paint;
            pnlPassword.Paint += InputPanel_Paint;

            _validator = new FormValidator(this);
            lblError.ForeColor = UITheme.DangerColor;
            lblError.Visible = false;

            txtEmail.Focus();
        }

        private void PnlCard_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = UITheme.RoundedRect(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 16))
            {
                panel.Region = new Region(path);
            }
        }

        private void PnlIcon_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(2, 2, panel.Width - 4, panel.Height - 4);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                UITheme.PrimaryColor,
                UITheme.PrimaryDarkColor,
                45f))
            {
                e.Graphics.FillEllipse(brush, rect);
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(79, 70, 229),
                Color.FromArgb(49, 46, 129),
                45f))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            // Cercles decoratifs
            using (SolidBrush circleBrush = new SolidBrush(Color.FromArgb(18, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(circleBrush, -100, -100, 350, 350);
                e.Graphics.FillEllipse(circleBrush, this.Width - 180, this.Height - 180, 320, 320);
                e.Graphics.FillEllipse(circleBrush, this.Width - 120, -60, 200, 200);
                e.Graphics.FillEllipse(circleBrush, -60, this.Height - 120, 220, 220);
            }
        }

        private void InputPanel_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color borderColor = panel == pnlEmail ? _emailBorderColor : _passwordBorderColor;
            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            using (GraphicsPath path = UITheme.RoundedRect(rect, 10))
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                    e.Graphics.FillPath(brush, path);

                using (Pen pen = new Pen(borderColor, borderColor == UITheme.PrimaryColor ? 2 : 1))
                    e.Graphics.DrawPath(pen, path);
            }
        }

        private void StyleInputPanel(Panel panel, TextBox textBox)
        {
            panel.BackColor = Color.Transparent;
            textBox.BackColor = Color.White;
        }

        private void SetInputFocus(Panel panel, bool focused)
        {
            if (panel == pnlEmail)
                _emailBorderColor = focused ? UITheme.PrimaryColor : UITheme.BorderColor;
            else
                _passwordBorderColor = focused ? UITheme.PrimaryColor : UITheme.BorderColor;

            panel.Invalidate();
        }

        private void ApplyModernButtonStyle(Button button, Color normalColor, Color hoverColor)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = normalColor;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;

            button.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = UITheme.RoundedRect(new Rectangle(0, 0, button.Width - 1, button.Height - 1), 10))
                    button.Region = new Region(path);
            };

            button.MouseEnter += (s, e) => button.BackColor = hoverColor;
            button.MouseLeave += (s, e) => button.BackColor = normalColor;
        }

        private void ApplyOutlineButtonStyle(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.White;
            button.ForeColor = UITheme.TextSecondaryColor;
            button.Cursor = Cursors.Hand;

            button.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, button.Width - 1, button.Height - 1);

                using (GraphicsPath path = UITheme.RoundedRect(rect, 10))
                {
                    button.Region = new Region(path);
                    using (Pen pen = new Pen(UITheme.BorderColor, 2))
                        e.Graphics.DrawPath(pen, path);
                }
            };

            button.MouseEnter += (s, e) =>
            {
                button.BackColor = UITheme.BackgroundDarkColor;
                button.ForeColor = UITheme.TextPrimaryColor;
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = Color.White;
                button.ForeColor = UITheme.TextSecondaryColor;
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (_isLoading) return;

            _validator.ClearErrors();

            bool isValid = true;
            isValid &= _validator.RequiredField(txtEmail, "Email");
            isValid &= _validator.RequiredField(txtPassword, "Mot de passe");

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                isValid &= _validator.ValidEmail(txtEmail);

            if (!isValid)
            {
                ShowError(_validator.GetFirstError());
                return;
            }

            SetLoading(true);

            try
            {
                var result = _authService.Authentifier(txtEmail.Text.Trim(), txtPassword.Text);

                if (result.IsSuccess)
                {
                    HideError();
                    var mainForm = new FmrMBI();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    ShowError(result.Message);
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowError("Erreur de connexion. Verifiez votre connexion a la base de donnees.");
                System.Diagnostics.Debug.WriteLine($"Erreur: {ex.Message}\nDetails: {ex.InnerException?.Message}");
            }
            finally
            {
                SetLoading(false);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageHelper.ConfirmExit())
                Application.Exit();
        }

        private void SetLoading(bool loading)
        {
            _isLoading = loading;
            btnLogin.Enabled = !loading;
            btnLogin.Text = loading ? "Connexion en cours..." : "Se connecter";
            txtEmail.Enabled = !loading;
            txtPassword.Enabled = !loading;
            this.Cursor = loading ? Cursors.WaitCursor : Cursors.Default;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;

            var originalEmailLoc = pnlEmail.Location;
            var originalPasswordLoc = pnlPassword.Location;
            var timer = new Timer { Interval = 50 };
            int count = 0;

            timer.Tick += (s, e) =>
            {
                count++;
                int offset = count % 2 == 0 ? 3 : -3;

                if (count <= 4)
                {
                    pnlEmail.Location = new Point(originalEmailLoc.X + offset, originalEmailLoc.Y);
                    pnlPassword.Location = new Point(originalPasswordLoc.X + offset, originalPasswordLoc.Y);
                }
                else
                {
                    pnlEmail.Location = originalEmailLoc;
                    pnlPassword.Location = originalPasswordLoc;
                    timer.Stop();
                }
            };
            timer.Start();
        }

        private void HideError()
        {
            lblError.Visible = false;
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPassword.Focus();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void fmrConnection_Load(object sender, EventArgs e)
        {
            this.Opacity = 0;
            var timer = new Timer { Interval = 15 };
            timer.Tick += (s, args) =>
            {
                if (this.Opacity < 1)
                    this.Opacity += 0.08;
                else
                {
                    this.Opacity = 1;
                    timer.Stop();
                }
            };
            timer.Start();

            CenterCard();
        }

        private void CenterCard()
        {
            pnlCard.Location = new Point(
                (this.ClientSize.Width - pnlCard.Width) / 2,
                (this.ClientSize.Height - pnlCard.Height) / 2 - 15
            );
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterCard();
        }
    }
}

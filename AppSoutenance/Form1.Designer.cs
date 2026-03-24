namespace AppSoutenance
{
    partial class fmrConnection
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            pnlIcon = new Panel();
            lblIcon = new Label();
            lblAppName = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblEmail = new Label();
            pnlEmail = new Panel();
            txtEmail = new TextBox();
            lblEmailIcon = new Label();
            lblPassword = new Label();
            pnlPassword = new Panel();
            txtPassword = new TextBox();
            lblPasswordIcon = new Label();
            lblError = new Label();
            btnLogin = new Button();
            btnCancel = new Button();
            lblCopyright = new Label();

            pnlCard.SuspendLayout();
            pnlIcon.SuspendLayout();
            pnlEmail.SuspendLayout();
            pnlPassword.SuspendLayout();
            SuspendLayout();

            // pnlCard
            pnlCard.BackColor = Color.White;
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(pnlPassword);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(pnlEmail);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblAppName);
            pnlCard.Controls.Add(pnlIcon);
            pnlCard.Location = new Point(230, 85);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(440, 510);
            pnlCard.TabIndex = 0;

            // pnlIcon - cercle logo
            pnlIcon.BackColor = Color.Transparent;
            pnlIcon.Controls.Add(lblIcon);
            pnlIcon.Location = new Point(188, 25);
            pnlIcon.Name = "pnlIcon";
            pnlIcon.Size = new Size(64, 64);
            pnlIcon.TabIndex = 0;

            // lblIcon
            lblIcon.Dock = DockStyle.Fill;
            lblIcon.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblIcon.ForeColor = Color.White;
            lblIcon.Location = new Point(0, 0);
            lblIcon.Name = "lblIcon";
            lblIcon.Size = new Size(64, 64);
            lblIcon.TabIndex = 0;
            lblIcon.Text = "S";
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;

            // lblAppName
            lblAppName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAppName.ForeColor = Color.FromArgb(99, 102, 241);
            lblAppName.Location = new Point(0, 97);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(440, 22);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "SEN SOUTENANCE";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitle.Location = new Point(40, 126);
            lblTitle.Name = "lblTitle";
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Connexion";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(40, 172);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.TabIndex = 3;
            lblSubtitle.Text = "Entrez vos identifiants pour acceder au systeme";

            // lblEmail
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(40, 210);
            lblEmail.Name = "lblEmail";
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Adresse email";

            // pnlEmail
            pnlEmail.BackColor = Color.White;
            pnlEmail.Controls.Add(txtEmail);
            pnlEmail.Controls.Add(lblEmailIcon);
            pnlEmail.Location = new Point(40, 233);
            pnlEmail.Name = "pnlEmail";
            pnlEmail.Size = new Size(360, 50);
            pnlEmail.TabIndex = 1;

            // lblEmailIcon
            lblEmailIcon.BackColor = Color.FromArgb(248, 250, 252);
            lblEmailIcon.Font = new Font("Segoe UI", 12F);
            lblEmailIcon.ForeColor = Color.FromArgb(148, 163, 184);
            lblEmailIcon.Location = new Point(0, 0);
            lblEmailIcon.Name = "lblEmailIcon";
            lblEmailIcon.Size = new Size(48, 50);
            lblEmailIcon.TabIndex = 0;
            lblEmailIcon.Text = "@";
            lblEmailIcon.TextAlign = ContentAlignment.MiddleCenter;

            // txtEmail
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.ForeColor = Color.FromArgb(15, 23, 42);
            txtEmail.Location = new Point(52, 13);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 25);
            txtEmail.TabIndex = 1;
            txtEmail.KeyDown += txtEmail_KeyDown;

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(71, 85, 105);
            lblPassword.Location = new Point(40, 296);
            lblPassword.Name = "lblPassword";
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Mot de passe";

            // pnlPassword
            pnlPassword.BackColor = Color.White;
            pnlPassword.Controls.Add(txtPassword);
            pnlPassword.Controls.Add(lblPasswordIcon);
            pnlPassword.Location = new Point(40, 319);
            pnlPassword.Name = "pnlPassword";
            pnlPassword.Size = new Size(360, 50);
            pnlPassword.TabIndex = 2;

            // lblPasswordIcon
            lblPasswordIcon.BackColor = Color.FromArgb(248, 250, 252);
            lblPasswordIcon.Font = new Font("Segoe UI", 13F);
            lblPasswordIcon.ForeColor = Color.FromArgb(148, 163, 184);
            lblPasswordIcon.Location = new Point(0, 0);
            lblPasswordIcon.Name = "lblPasswordIcon";
            lblPasswordIcon.Size = new Size(48, 50);
            lblPasswordIcon.TabIndex = 0;
            lblPasswordIcon.Text = "●";
            lblPasswordIcon.TextAlign = ContentAlignment.MiddleCenter;

            // txtPassword
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.ForeColor = Color.FromArgb(15, 23, 42);
            txtPassword.Location = new Point(52, 13);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(300, 25);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.KeyDown += txtPassword_KeyDown;

            // lblError
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(239, 68, 68);
            lblError.Location = new Point(40, 381);
            lblError.Name = "lblError";
            lblError.Size = new Size(360, 20);
            lblError.TabIndex = 8;
            lblError.Text = "";
            lblError.TextAlign = ContentAlignment.MiddleLeft;
            lblError.Visible = false;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(99, 102, 241);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 408);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(360, 48);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Se connecter";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;

            // btnCancel
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatAppearance.BorderSize = 2;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(100, 116, 139);
            btnCancel.Location = new Point(40, 465);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(360, 38);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Quitter l'application";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // lblCopyright
            lblCopyright.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblCopyright.Font = new Font("Segoe UI", 9F);
            lblCopyright.ForeColor = Color.FromArgb(180, 200, 255);
            lblCopyright.Location = new Point(0, 650);
            lblCopyright.Name = "lblCopyright";
            lblCopyright.Size = new Size(900, 25);
            lblCopyright.TabIndex = 1;
            lblCopyright.Text = "© 2025 Sen Soutenance - Systeme de Gestion des Soutenances";
            lblCopyright.TextAlign = ContentAlignment.MiddleCenter;

            // fmrConnection
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(67, 56, 202);
            ClientSize = new Size(900, 680);
            ControlBox = false;
            Controls.Add(lblCopyright);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "fmrConnection";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sen Soutenance - Connexion";
            Load += fmrConnection_Load;

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlIcon.ResumeLayout(false);
            pnlEmail.ResumeLayout(false);
            pnlEmail.PerformLayout();
            pnlPassword.ResumeLayout(false);
            pnlPassword.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Panel pnlIcon;
        private Label lblIcon;
        private Label lblAppName;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private Panel pnlEmail;
        private TextBox txtEmail;
        private Label lblEmailIcon;
        private Label lblPassword;
        private Panel pnlPassword;
        private TextBox txtPassword;
        private Label lblPasswordIcon;
        private Label lblError;
        private Button btnLogin;
        private Button btnCancel;
        private Label lblCopyright;
    }
}

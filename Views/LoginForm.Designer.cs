namespace AcademicWorkloadSystem.Views
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlLeft = new Panel();
            lblAppTitle = new Label();
            lblSubtitle = new Label();
            pnlRight = new Panel();
            lblWelcome = new Label();
            lblSignIn = new Label();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            lblError = new Label();
            lblVersion = new Label();
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();

            // pnlLeft
            pnlLeft.BackColor = Color.FromArgb(30, 58, 138);
            pnlLeft.Controls.Add(lblAppTitle);
            pnlLeft.Controls.Add(lblSubtitle);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Size = new Size(320, 520);

            // lblAppTitle
            lblAppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(30, 180);
            lblAppTitle.Size = new Size(260, 80);
            lblAppTitle.Text = "Academic\nWorkload System";
            lblAppTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(147, 197, 253);
            lblSubtitle.Location = new Point(30, 270);
            lblSubtitle.Size = new Size(260, 40);
            lblSubtitle.Text = "Smart Performance Management";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // pnlRight
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(lblWelcome);
            pnlRight.Controls.Add(lblSignIn);
            pnlRight.Controls.Add(lblEmail);
            pnlRight.Controls.Add(txtEmail);
            pnlRight.Controls.Add(lblPassword);
            pnlRight.Controls.Add(txtPassword);
            pnlRight.Controls.Add(chkShowPassword);
            pnlRight.Controls.Add(btnLogin);
            pnlRight.Controls.Add(lblError);
            pnlRight.Controls.Add(lblVersion);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Padding = new Padding(40, 0, 40, 0);

            // lblWelcome
            lblWelcome.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(30, 58, 138);
            lblWelcome.Location = new Point(40, 80);
            lblWelcome.Size = new Size(280, 40);
            lblWelcome.Text = "Welcome Back";

            // lblSignIn
            lblSignIn.Font = new Font("Segoe UI", 10F);
            lblSignIn.ForeColor = Color.Gray;
            lblSignIn.Location = new Point(40, 125);
            lblSignIn.Size = new Size(280, 20);
            lblSignIn.Text = "Sign in to your account";

            // lblEmail
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(55, 65, 81);
            lblEmail.Location = new Point(40, 175);
            lblEmail.Size = new Size(280, 18);
            lblEmail.Text = "Email Address";

            // txtEmail
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(40, 196);
            txtEmail.Size = new Size(280, 30);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.PlaceholderText = "Enter your email";

            // lblPassword
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(55, 65, 81);
            lblPassword.Location = new Point(40, 248);
            lblPassword.Size = new Size(280, 18);
            lblPassword.Text = "Password";

            // txtPassword
            txtPassword.Font = new Font("Segoe UI", 11F);
            txtPassword.Location = new Point(40, 269);
            txtPassword.Size = new Size(280, 30);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Enter your password";

            // chkShowPassword
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.Gray;
            chkShowPassword.Location = new Point(40, 308);
            chkShowPassword.Size = new Size(120, 20);
            chkShowPassword.Text = "Show password";
            chkShowPassword.CheckedChanged += (s, e) =>
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(30, 58, 138);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 345);
            btnLogin.Size = new Size(280, 44);
            btnLogin.Text = "Sign In";
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.Click += btnLogin_Click;

            // lblError
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.FromArgb(220, 38, 38);
            lblError.Location = new Point(40, 400);
            lblError.Size = new Size(280, 20);
            lblError.Text = "";
            lblError.TextAlign = ContentAlignment.MiddleCenter;

            // lblVersion
            lblVersion.Font = new Font("Segoe UI", 8F);
            lblVersion.ForeColor = Color.LightGray;
            lblVersion.Location = new Point(40, 480);
            lblVersion.Size = new Size(280, 16);
            lblVersion.Text = "v1.0.0  |  Academic Workload System";
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;

            // LoginForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 520);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login — Academic Workload System";
            AcceptButton = btnLogin;

            pnlLeft.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlLeft;
        private Panel pnlRight;
        private Label lblAppTitle;
        private Label lblSubtitle;
        private Label lblWelcome;
        private Label lblSignIn;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;
        private Label lblError;
        private Label lblVersion;
    }
}

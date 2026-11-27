using AcademicWorkloadSystem.Controllers;

namespace AcademicWorkloadSystem.Views
{
    public partial class LoginForm : Form
    {
        private readonly AuthController _auth = new();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter your email and password.";
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Signing in...";

            try
            {
                if (_auth.Login(email, password))
                {
                    var dashboard = new MainDashboard();
                    dashboard.Show();
                    Hide();
                }
                else
                {
                    lblError.Text = "Invalid email or password. Please try again.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Connection error. Check database settings.";
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Sign In";
            }
        }
    }
}

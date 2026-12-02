
using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Cortis
{
    public partial class LoginPage : ContentPage
    {
        private readonly AuthService authService = new();

        public LoginPage()
        {
            InitializeComponent();

            LoginButton.Clicked += OnLoginClicked;
            RegisterButton.Clicked += OnRegisterClicked;
        }

        // 로그인 버튼
        private async void OnLoginClicked(
            object sender, EventArgs e)
        {
            await AuthenticateAsync(false);
        }

        // 회원가입 버튼
        private async void OnRegisterClicked(
            object sender, EventArgs e)
        {
            await AuthenticateAsync(true);
        }

        // 로그인 및 회원가입 처리
        private async Task AuthenticateAsync(bool isRegister)
        {
            string email = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text ?? "";

            LoginStatusLabel.TextColor =
                Color.FromArgb("#DC2626");

            // 이메일 입력 확인
            if (string.IsNullOrWhiteSpace(email))
            {
                LoginStatusLabel.Text =
                    "이메일을 입력해주세요.";
                return;
            }

            // 비밀번호 입력 확인
            if (string.IsNullOrWhiteSpace(password))
            {
                LoginStatusLabel.Text =
                    "비밀번호를 입력해주세요.";
                return;
            }

            if (isRegister && password.Length < 6)
            {
                LoginStatusLabel.Text =
                    "비밀번호는 6자 이상 입력해주세요.";
                return;
            }

            // 로딩 시작
            LoginButton.IsEnabled = false;
            RegisterButton.IsEnabled = false;

            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            LoginStatusLabel.Text = "";

            try
            {
                if (isRegister)
                {
                    await authService.RegisterAsync(
                        email, password);

                    await DisplayAlert(
                        "회원가입 완료",
                        "Cortis 회원가입을 환영합니다!",
                        "확인");
                }
                else
                {
                    await authService.LoginAsync(
                        email, password);
                }

                PasswordEntry.Text = "";

                // 인증 성공 후 기존 홈 화면 이동
                if (Window != null)
                {
                    Window.Page = new AppShell();
                }
            }
            catch (HttpRequestException)
            {
                LoginStatusLabel.Text =
                    "인터넷 연결을 확인해주세요.";
            }
            catch (Exception ex)
            {
                LoginStatusLabel.Text = ex.Message;
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;

                LoginButton.IsEnabled = true;
                RegisterButton.IsEnabled = true;
            }
        }
    }
}

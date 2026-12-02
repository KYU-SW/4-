
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cortis
{
    public class AuthService
    {
        // Firebase 웹 API 키 입력
        private const string ApiKey =
            "AIzaSyA59owWarT9DvQit0ggu_uzIWgDUtOxWCk";

        private static readonly HttpClient client =
            new HttpClient();

        // 현재 로그인한 사용자 정보
        public static AuthUser? CurrentUser
        {
            get;
            private set;
        }

        // 회원가입
        public async Task<AuthUser> RegisterAsync(
            string email, string password)
        {
            return await AuthenticateAsync(
                "signUp", email, password);
        }

        // 로그인
        public async Task<AuthUser> LoginAsync(
            string email, string password)
        {
            return await AuthenticateAsync(
                "signInWithPassword", email, password);
        }

        // Firebase 인증 요청
        private async Task<AuthUser> AuthenticateAsync(
            string method,
            string email,
            string password)
        {
            string url =
                $"https://identitytoolkit.googleapis.com/v1/accounts:{method}?key={ApiKey}";

            var request = new
            {
                email = email,
                password = password,
                returnSecureToken = true
            };

            using var response =
                await client.PostAsJsonAsync(url, request);

            string json =
                await response.Content.ReadAsStringAsync();

            using var document =
                JsonDocument.Parse(json);

            var root = document.RootElement;

            if (!response.IsSuccessStatusCode)
            {
                string error = root
                    .GetProperty("error")
                    .GetProperty("message")
                    .GetString() ?? "";

                string message = error switch
                {
                    "EMAIL_EXISTS" =>
                        "이미 가입된 이메일입니다.",

                    "INVALID_LOGIN_CREDENTIALS" =>
                        "이메일 또는 비밀번호가 올바르지 않습니다.",

                    "INVALID_PASSWORD" =>
                        "이메일 또는 비밀번호가 올바르지 않습니다.",

                    "EMAIL_NOT_FOUND" =>
                        "이메일 또는 비밀번호가 올바르지 않습니다.",

                    "INVALID_EMAIL" =>
                        "올바른 이메일을 입력하세요.",

                    _ => "인증에 실패했습니다."
                };

                throw new Exception(message);
            }

            var user = new AuthUser
            {
                UserId = root
                    .GetProperty("localId")
                    .GetString() ?? "",

                Email = root
                    .GetProperty("email")
                    .GetString() ?? "",

                IdToken = root
                    .GetProperty("idToken")
                    .GetString() ?? "",

                RefreshToken = root
                    .GetProperty("refreshToken")
                    .GetString() ?? ""
            };

            CurrentUser = user;

            return user;
        }

        // 로그아웃
        public static void Logout()
        {
            CurrentUser = null;
        }
    }

    // 사용자 정보
    public class AuthUser
    {
        public string UserId { get; set; } = "";

        public string Email { get; set; } = "";

        public string IdToken { get; set; } = "";

        public string RefreshToken { get; set; } = "";
    }
}

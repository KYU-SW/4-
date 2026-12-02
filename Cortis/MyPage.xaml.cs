
using System;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Cortis
{
    public partial class MyPage : ContentPage
    {
        private readonly StudyService studyService = new();

        private int loadVersion = 0;

        public MyPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            AccountEmailLabel.Text =
                AuthService.CurrentUser?.Email ?? "";

            await LoadStudyHistoryAsync();
        }

        // 최근 7일 학습 기록 조회
        private async Task LoadStudyHistoryAsync()
        {
            int version = ++loadVersion;

            HistoryLayout.Children.Clear();

            TotalSessionLabel.Text = "-";
            TotalSolvedLabel.Text = "-";
            TotalWrongLabel.Text = "-";

            HistoryLayout.Children.Add(new Label
            {
                Text = "학습 기록을 불러오는 중...",
                TextColor = Color.FromArgb("#64748B")
            });

            try
            {
                var history =
                    await studyService.GetHistoryAsync();

                if (version != loadVersion)
                    return;

                HistoryLayout.Children.Clear();

                int totalSessions = 0;
                int totalSolved = 0;
                int totalWrong = 0;

                // 최근 7일 기록 표시
                for (int i = 0; i < 7; i++)
                {
                    DateTime date =
                        DateTime.Today.AddDays(-i);

                    string keyDate =
                        date.ToString("yyyy-MM-dd");

                    history.TryGetValue(
                        keyDate, out var record);

                    int sessions = record?.Sessions ?? 0;
                    int solved = record?.Solved ?? 0;
                    int wrong = record?.Wrong ?? 0;

                    totalSessions += sessions;
                    totalSolved += solved;
                    totalWrong += wrong;

                    string studyText =
                        solved == 0
                        ? "학습 없음"
                        : $"실습 {sessions}회 · " +
                          $"{solved}문제 해결 · " +
                          $"오답 {wrong}회";

                    var dateLabel = new Label
                    {
                        Text = date.ToString("M월 d일"),
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold,
                        TextColor = Color.FromArgb("#172033")
                    };

                    var resultLabel = new Label
                    {
                        Text = studyText,
                        FontSize = 14,
                        TextColor = Color.FromArgb("#64748B")
                    };

                    var layout = new VerticalStackLayout
                    {
                        Spacing = 4
                    };

                    layout.Children.Add(dateLabel);
                    layout.Children.Add(resultLabel);

                    var border = new Border
                    {
                        BackgroundColor =
                            Color.FromArgb("#F8FAFC"),

                        Stroke =
                            Color.FromArgb("#E2E8F0"),

                        StrokeThickness = 1,

                        Padding = new Thickness(14),

                        Content = layout
                    };

                    HistoryLayout.Children.Add(border);
                }

                TotalSessionLabel.Text =
                    totalSessions.ToString();

                TotalSolvedLabel.Text =
                    totalSolved.ToString();

                TotalWrongLabel.Text =
                    totalWrong.ToString();
            }
            catch (Exception)
            {
                if (version != loadVersion)
                    return;

                HistoryLayout.Children.Clear();

                HistoryLayout.Children.Add(new Label
                {
                    Text = "학습 기록을 불러오지 못했습니다. 인터넷 연결을 확인해주세요.",

                    TextColor = Color.FromArgb("#DC2626"),

                    FontSize = 14
                });
            }
        }

        // 로그아웃
        private async void OnLogoutClicked(
            object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert(
                "로그아웃",
                "정말 로그아웃하시겠습니까?",
                "로그아웃",
                "취소");

            if (!confirm)
                return;

            var window = Window;

            if (window == null)
                return;

            loadVersion++;

            AuthService.Logout();

            window.Page = new LoginPage();
        }
    }
}

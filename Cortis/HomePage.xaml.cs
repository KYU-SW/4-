using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Cortis
{
    public partial class HomePage : ContentPage
    {
        private readonly StudyService studyService = new();

        private int loadVersion = 0;

        public HomePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadTodayStudyStatusAsync();
        }

        private async Task LoadTodayStudyStatusAsync()
        {
            int version = ++loadVersion;

            DateLabel.Text =
                DateTime.Today.ToString("yyyy년 M월 d일");

            StatusLabel.Text = "불러오는 중";

            StatusLabel.TextColor =
                Color.FromArgb("#2563EB");

            StatusBorder.BackgroundColor =
                Color.FromArgb("#EEF2FF");

            SessionCountLabel.Text = "-";
            SolvedCountLabel.Text = "-";
            WrongCountLabel.Text = "-";

            ProgressTextLabel.Text = "- / 3 문제";
            TodayProgressBar.Progress = 0;

            try
            {
                StudyRecord record =
                    await studyService.GetTodayAsync();

                if (version != loadVersion)
                    return;

                int sessions = record.Sessions;
                int solved = record.Solved;
                int wrong = record.Wrong;

                SessionCountLabel.Text =
                    sessions.ToString();

                SolvedCountLabel.Text =
                    solved.ToString();

                WrongCountLabel.Text =
                    wrong.ToString();

                ProgressTextLabel.Text =
                    $"{Math.Min(solved, 3)} / 3 문제";

                TodayProgressBar.Progress =
                    Math.Clamp(solved / 3.0, 0.0, 1.0);

                if (solved >= 3)
                {
                    StatusLabel.Text = "학습 완료";

                    StatusLabel.TextColor =
                        Color.FromArgb("#15803D");

                    StatusBorder.BackgroundColor =
                        Color.FromArgb("#DCFCE7");
                }
                else if (solved > 0)
                {
                    StatusLabel.Text = "학습 중";

                    StatusLabel.TextColor =
                        Color.FromArgb("#D97706");

                    StatusBorder.BackgroundColor =
                        Color.FromArgb("#FEF3C7");
                }
                else
                {
                    StatusLabel.Text = "학습 전";

                    StatusLabel.TextColor =
                        Color.FromArgb("#2563EB");

                    StatusBorder.BackgroundColor =
                        Color.FromArgb("#EEF2FF");
                }
            }
            catch (Exception)
            {
                if (version != loadVersion)
                    return;

                StatusLabel.Text = "조회 실패";

                StatusLabel.TextColor =
                    Color.FromArgb("#DC2626");

                StatusBorder.BackgroundColor =
                    Color.FromArgb("#FEE2E2");

                DateLabel.Text =
                    "연결 확인 후 홈에 다시 들어오세요.";
            }
        }

        private async void OnStartPracticeClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(PracticePage));
        }
    }
}

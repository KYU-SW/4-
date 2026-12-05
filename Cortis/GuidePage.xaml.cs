
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Cortis
{
    public partial class GuidePage : ContentPage
    {
        private readonly FirebaseService firebaseService = new();

        private List<FirebaseDevice> devices = new();

        private List<FirebaseError> errors = new();

        private bool isLoading = false;

        public GuidePage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (devices.Count == 0)
            {
                await LoadGuideAsync();
            }
        }

        // Firebase 가이드 데이터 불러오기
        private async Task LoadGuideAsync()
        {
            if (isLoading)
                return;

            isLoading = true;

            DevicePicker.IsEnabled = false;
            ErrorPicker.IsEnabled = false;

            GuideStatusLabel.Text =
                "가이드를 불러오는 중...";

            try
            {
                var data =
                    await firebaseService.GetMedicalDevicesAsync();

                if (data == null || data.Count == 0)
                {
                    throw new Exception();
                }

                DevicePicker.ItemsSource = null;
                ErrorPicker.ItemsSource = null;

                devices = data.Values
                    .Where(d => d.Errors != null &&
                                d.Errors.Count > 0)
                    .ToList();

                if (devices.Count == 0)
                {
                    throw new Exception();
                }

                DevicePicker.ItemsSource =
                    devices.Select(d => d.Name).ToList();

                DevicePicker.SelectedIndex = 0;

                GuideStatusLabel.Text =
                    $"의료기기 {devices.Count}종의 가이드를 확인할 수 있습니다.";
            }
            catch (Exception)
            {
                GuideStatusLabel.Text =
                    "가이드를 불러오지 못했습니다.";

                GuideTitleLabel.Text = "조회 실패";

                GuideTextLabel.Text =
                    "인터넷 연결을 확인하고 새로고침해주세요.";
            }
            finally
            {
                isLoading = false;

                DevicePicker.IsEnabled = true;
                ErrorPicker.IsEnabled = true;
            }
        }

        // 의료기기 선택
        private void OnDeviceChanged(
            object? sender, EventArgs e)
        {
            int index = DevicePicker.SelectedIndex;

            if (index < 0 || index >= devices.Count)
                return;

            FirebaseDevice device = devices[index];

            ErrorPicker.ItemsSource = null;

            errors = device.Errors.Values.ToList();

            ErrorPicker.ItemsSource =
                errors.Select(x => x.ErrorName).ToList();

            // 의료기기 사진 표시
            GuideDeviceImage.Source = device.Name switch
            {
                "혈압계" => "bp.png",

                "심전도 모니터" => "ecg.png",

                "산소포화도계" => "spo2.png",

                "산소포화도 측정기" => "spo2.png",

                "수액펌프" => "infusion_pump.png",

                "인공호흡기" => "ventilator.png",

                _ => null
            };

            if (errors.Count > 0)
            {
                ErrorPicker.SelectedIndex = 0;
            }
        }

        // 오류 유형 선택
        private void OnErrorChanged(
            object? sender, EventArgs e)
        {
            int index = ErrorPicker.SelectedIndex;

            if (index < 0 || index >= errors.Count)
                return;

            FirebaseError error = errors[index];

            GuideTitleLabel.Text = error.ErrorName;

            GuideTextLabel.Text = error.Solution;
        }

        // 가이드 새로고침
        private async void OnRefreshClicked(
            object? sender, EventArgs e)
        {
            await LoadGuideAsync();
        }
    }
}

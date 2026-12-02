using System;
using System.Collections.Generic;
using Microsoft.Maui.Storage;
using System.Linq;
using System.Threading.Tasks;

namespace Cortis
{
    public partial class PracticePage : ContentPage
    {
        // ==========================================
        // 오류 정보
        // ==========================================
        private class ErrorScenario
        {
            public string ErrorName { get; set; } = "";

            public string Situation { get; set; } = "";

            public string Solution { get; set; } = "";

            public string[] WrongChoices { get; set; }
                = Array.Empty<string>();
        }


        // ==========================================
        // 의료기기 정보
        // ==========================================
        private class MedicalDevice
        {
            public string Name { get; set; } = "";

            public List<ErrorScenario> Errors { get; set; }
                = new List<ErrorScenario>();
        }

        private void SaveStudyResultOld ()


        {
            string today =
                DateTime.Today.ToString("yyyy-MM-dd");

            int savedSessions =
                Preferences.Default.Get(
                    $"Session_{today}",
                    0);

            int savedSolved =
                Preferences.Default.Get(
                    $"Solved_{today}",
                    0);

            int savedWrong =
                Preferences.Default.Get(
                    $"Wrong_{today}",
                    0);


            // 실습 완료 횟수 +1
            Preferences.Default.Set(
                $"Session_{today}",
                savedSessions + 1);


            // 한 실습에서 3문제를 해결했으므로 +3
            Preferences.Default.Set(
                $"Solved_{today}",
                savedSolved + questions.Count);


            // 이번 실습의 오답 횟수 추가
            Preferences.Default.Set(
                $"Wrong_{today}",
                savedWrong + wrongCount);
        }

        // ==========================================
        // 실제 출제될 문제
        // ==========================================
        private class PracticeQuestion
        {
            public string DeviceName { get; set; } = "";

            public ErrorScenario Scenario { get; set; }
                = new ErrorScenario();
        }


        private List<PracticeQuestion> questions =
            new List<PracticeQuestion>();


        private List<Button> answerButtons =
            new List<Button>();


        private int currentIndex = 0;

        private int wrongCount = 0;


        public PracticePage()
        {
            InitializeComponent();

            answerButtons = new List<Button>
    {
        AnswerButton1,
        AnswerButton2,
        AnswerButton3,
        AnswerButton4
    };

            foreach (Button button in answerButtons)
            {
                button.IsEnabled = false;
            }

            NextButton.IsVisible = false;
        }


        // ==========================================
        // 의료기기 데이터
        // ==========================================
        private List<MedicalDevice> CreateDevices()
        {
            return new List<MedicalDevice>
            {
                // ==================================
                // 혈압계
                // ==================================
                new MedicalDevice
                {
                    Name = "혈압계",

                    Errors = new List<ErrorScenario>
                    {
                        new ErrorScenario
                        {
                            ErrorName =
                                "커프 이상",

                            Situation =
                                "혈압 측정을 시작했지만 측정값이 제대로 나오지 않습니다.\n\n" +
                                "커프의 위치나 착용 상태에 문제가 있는 것으로 보입니다.",

                            Solution =
                                "환자 움직임을 멈추고 커프 위치·크기·튜브 연결과 " +
                                "공기 누출을 확인한 뒤 올바른 자세에서 재측정합니다.",

                            WrongChoices = new[]
                            {
                                "환자 움직임",
                                "전극 탈락",
                                "센서 이탈"
                            }
                        },


                        new ErrorScenario
                        {
                            ErrorName =
                                "환자 움직임",

                            Situation =
                                "혈압을 측정하는 동안 환자가 계속 움직이고 있으며 " +
                                "측정값이 정상적으로 표시되지 않습니다.",

                            Solution =
                                "환자 움직임을 멈추고 커프 위치·크기·튜브 연결과 " +
                                "공기 누출을 확인한 뒤 올바른 자세에서 재측정합니다.",

                            WrongChoices = new[]
                            {
                                "커프 이상",
                                "수액 라인 폐색",
                                "회로 누출"
                            }
                        }
                    }
                },


                // ==================================
                // 심전도 모니터
                // ==================================
                new MedicalDevice
                {
                    Name = "심전도 모니터",

                    Errors = new List<ErrorScenario>
                    {
                        new ErrorScenario
                        {
                            ErrorName =
                                "전극 탈락",

                            Situation =
                                "심전도 파형이 정상적으로 표시되지 않고 있습니다.\n\n" +
                                "환자에게 부착된 전극 일부가 떨어져 있습니다.",

                            Solution =
                                "환자 상태와 맥박을 먼저 확인하고 전극 부착 상태·" +
                                "피부 접촉·케이블 연결을 점검한 뒤 필요하면 " +
                                "전극을 교체하고 재측정합니다.",

                            WrongChoices = new[]
                            {
                                "환자 움직임",
                                "센서 이탈",
                                "회로 분리"
                            }
                        },


                        new ErrorScenario
                        {
                            ErrorName =
                                "환자 움직임",

                            Situation =
                                "심전도 측정 중 환자가 움직이면서 " +
                                "파형이 크게 흔들리고 심박수 표시가 불안정합니다.",

                            Solution =
                                "환자 상태와 맥박을 먼저 확인하고 전극 부착 상태·" +
                                "피부 접촉·케이블 연결을 점검한 뒤 필요하면 " +
                                "전극을 교체하고 재측정합니다.",

                            WrongChoices = new[]
                            {
                                "전극 탈락",
                                "공기 유입",
                                "저관류"
                            }
                        }
                    }
                },


                // ==================================
                // 산소포화도계
                // ==================================
                new MedicalDevice
                {
                    Name = "산소포화도계",

                    Errors = new List<ErrorScenario>
                    {
                        new ErrorScenario
                        {
                            ErrorName =
                                "센서 이탈",

                            Situation =
                                "산소포화도 값이 정상적으로 표시되지 않습니다.\n\n" +
                                "손가락에 부착되어 있던 센서가 올바른 위치에서 벗어났습니다.",

                            Solution =
                                "환자의 호흡 상태를 확인한 후 센서 위치·방향·손가락 온도·" +
                                "움직임·외부광을 점검하고 다른 부위나 센서로 재측정합니다.",

                            WrongChoices = new[]
                            {
                                "저관류",
                                "전극 탈락",
                                "회로 폐색"
                            }
                        },


                        new ErrorScenario
                        {
                            ErrorName =
                                "저관류",

                            Situation =
                                "센서는 정상적으로 부착되어 있지만 산소포화도 신호가 " +
                                "약하고 측정값이 불안정하게 표시됩니다.\n\n" +
                                "손가락의 혈류가 좋지 않은 상태입니다.",

                            Solution =
                                "환자의 호흡 상태를 확인한 후 센서 위치·방향·손가락 온도·" +
                                "움직임·외부광을 점검하고 다른 부위나 센서로 재측정합니다.",

                            WrongChoices = new[]
                            {
                                "센서 이탈",
                                "커프 이상",
                                "공기 유입"
                            }
                        }
                    }
                },


                // ==================================
                // 수액펌프
                // ==================================
                new MedicalDevice
                {
                    Name = "수액펌프",

                    Errors = new List<ErrorScenario>
                    {
                        new ErrorScenario
                        {
                            ErrorName =
                                "수액 라인 폐색",

                            Situation =
                                "수액이 정상적으로 주입되지 않고 " +
                                "폐색 경고가 발생했습니다.",

                            Solution =
                                "펌프를 안전하게 정지하고 수액 라인의 꺾임·클램프·" +
                                "연결부·공기·폐색을 확인한 뒤 제조사 절차에 따라 " +
                                "조치하고 재개합니다. 원인을 확인할 수 없으면 사용을 " +
                                "중지하고 담당 의료진 또는 정비 담당자에게 보고합니다.",

                            WrongChoices = new[]
                            {
                                "공기 유입",
                                "주입속도 오류",
                                "센서 이탈"
                            }
                        },


                        new ErrorScenario
                        {
                            ErrorName =
                                "공기 유입",

                            Situation =
                                "수액펌프가 작동 중이지만 수액 라인에서 " +
                                "공기가 감지되어 경고가 발생했습니다.",

                            Solution =
                                "펌프를 안전하게 정지하고 수액 라인의 꺾임·클램프·" +
                                "연결부·공기·폐색을 확인한 뒤 제조사 절차에 따라 " +
                                "조치하고 재개합니다. 원인을 확인할 수 없으면 사용을 " +
                                "중지하고 담당 의료진 또는 정비 담당자에게 보고합니다.",

                            WrongChoices = new[]
                            {
                                "수액 라인 폐색",
                                "주입속도 오류",
                                "전극 탈락"
                            }
                        },


                        new ErrorScenario
                        {
                            ErrorName =
                                "주입속도 오류",

                            Situation =
                                "설정된 수액 주입 속도와 실제 주입 상태가 " +
                                "일치하지 않는 것으로 확인되었습니다.",

                            Solution =
                                "펌프를 안전하게 정지하고 수액 라인의 상태와 설정값을 " +
                                "확인한 뒤 제조사 절차에 따라 점검하고 재개합니다. " +
                                "원인을 확인할 수 없으면 사용을 중지하고 담당자에게 보고합니다.",

                            WrongChoices = new[]
                            {
                                "공기 유입",
                                "수액 라인 폐색",
                                "회로 분리"
                            }
                        }
                    }
                },


                // ==================================
                // 인공호흡기
                // ==================================
                new MedicalDevice
                {
                    Name = "인공호흡기",

                    Errors = new List<ErrorScenario>
                    {
                        new ErrorScenario
                        {
                            ErrorName =
                                "회로 분리",

                            Situation =
                                "인공호흡기 사용 중 환자에게 연결된 호흡 회로가 " +
                                "분리되어 환기 경고가 발생했습니다.",

                            Solution =
                                "환자 상태와 산소화를 먼저 확인하고 회로 분리·누출·" +
                                "꺾임·분비물·필터·산소 공급을 점검합니다. 필요하면 " +
                                "대체 환기를 준비하고 담당자에게 즉시 알립니다.",

                            WrongChoices = new[]
                            {
                                "회로 누출",
                                "회로 폐색",
                                "커프 이상"
                            }
                        },


                        new ErrorScenario
                        {
                            ErrorName =
                                "회로 누출",

                            Situation =
                                "호흡 회로는 연결되어 있지만 공기가 새면서 " +
                                "설정된 환기가 정상적으로 전달되지 않고 있습니다.",

                            Solution =
                                "환자 상태와 산소화를 먼저 확인하고 회로 분리·누출·" +
                                "꺾임·분비물·필터·산소 공급을 점검합니다. 필요하면 " +
                                "대체 환기를 준비하고 담당자에게 즉시 알립니다.",

                            WrongChoices = new[]
                            {
                                "회로 분리",
                                "회로 폐색",
                                "저관류"
                            }
                        },


                        new ErrorScenario
                        {
                            ErrorName =
                                "회로 폐색",

                            Situation =
                                "인공호흡기에서 기도압이 높게 나타나고 " +
                                "공기 흐름이 원활하지 않은 상태입니다.",

                            Solution =
                                "환자 상태와 산소화를 먼저 확인하고 회로 분리·누출·" +
                                "꺾임·분비물·필터·산소 공급을 점검합니다. 필요하면 " +
                                "대체 환기를 준비하고 담당자에게 즉시 알립니다.",

                            WrongChoices = new[]
                            {
                                "회로 분리",
                                "회로 누출",
                                "센서 이탈"
                            }
                        }
                    }
                }
            };
        }


        // ==========================================
        // 5개 중 의료기기 3개 랜덤 선택
        // 각 의료기기에서 오류 1개 랜덤 선택
        // ==========================================

        private bool isLoading = false;

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (isLoading || questions.Count > 0)
                return;

            isLoading = true;

            DeviceNameLabel.Text = "데이터 불러오는 중...";
            SituationLabel.Text = "Firebase에 연결하고 있습니다.";

            try
            {
                FirebaseService service = new FirebaseService();

                var data = await service.GetMedicalDevicesAsync();

                if (data == null)
                {
                    throw new Exception(
                        "Firebase 데이터를 불러오지 못했습니다.");
                }

                // 의료기기 데이터 가져오기
                var devices = data.Values
                    .Where(d => d != null &&
                                d.Errors != null &&
                                d.Errors.Count > 0)
                    .ToList();

                if (devices.Count < 3)
                {
                    throw new Exception(
                        "의료기기 데이터가 부족합니다.");
                }

                // 전체 오류 이름 가져오기
                var allErrorNames = devices
                    .SelectMany(d => d.Errors.Values)
                    .Select(e => e.ErrorName)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Distinct()
                    .ToList();

                if (allErrorNames.Count < 4)
                {
                    throw new Exception(
                        "문제 선택지 데이터가 부족합니다.");
                }

                Shuffle(devices);

                questions.Clear();

                // 서로 다른 의료기기 3개 랜덤 선택
                for (int i = 0; i < 3; i++)
                {
                    var device = devices[i];

                    var errors = device.Errors.Values.ToList();

                    var error = errors[
                        Random.Shared.Next(errors.Count)];

                    // 오답 선택지 만들기
                    var wrongChoices = errors
                        .Select(e => e.ErrorName)
                        .Where(name => name != error.ErrorName)
                        .Distinct()
                        .ToList();

                    Shuffle(wrongChoices);

                    var extraChoices = allErrorNames
                        .Where(name =>
                            name != error.ErrorName &&
                            !wrongChoices.Contains(name))
                        .ToList();

                    Shuffle(extraChoices);

                    wrongChoices.AddRange(extraChoices);

                    questions.Add(new PracticeQuestion
                    {
                        DeviceName = device.Name,

                        Scenario = new ErrorScenario
                        {
                            ErrorName = error.ErrorName,
                            Situation = error.Situation,
                            Solution = error.Solution,
                            WrongChoices = wrongChoices
                                .Take(3)
                                .ToArray()
                        }
                    });
                }

                currentIndex = 0;
                wrongCount = 0;

                ShowQuestion();

                StatusLabel.Text =
                    "Firebase 문제를 불러왔습니다. 답을 선택하세요.";
            }
            catch (Exception ex)
            {
                questions.Clear();

                foreach (Button button in answerButtons)
                {
                    button.IsEnabled = false;
                }

                NextButton.IsVisible = false;

                DeviceNameLabel.Text = "연결 실패";
                SituationLabel.Text = "홈으로 돌아간 후 다시 시도하세요.";
                StatusLabel.Text = "데이터 불러오기 실패";

                await DisplayAlert(
                    "Firebase 연결 오류",
                    ex.Message,
                    "확인");
            }
            finally
            {
                isLoading = false;
            }
        }



        // ==========================================
        // 문제 표시
        // ==========================================
        private void ShowQuestion()
        {
            PracticeQuestion question =
                questions[currentIndex];


            ProgressLabel.Text =
                $"문제 {currentIndex + 1} / {questions.Count}";


            PracticeProgressBar.Progress =
                (double)currentIndex /
                questions.Count;


            WrongCountLabel.Text =
                $"오답 {wrongCount}회";


            DeviceNameLabel.Text =
                question.DeviceName;
            switch (question.DeviceName)
            {
                case "혈압계":
                    DeviceImage.Source = "bp.png";
                    break;

                case "심전도 모니터":
                    DeviceImage.Source = "ecg.png";
                    break;

                case "산소포화도계":
                    DeviceImage.Source = "spo2.png";
                    break;

                case "수액펌프":
                    DeviceImage.Source = "infusion_pump.png";
                    break;

                case "인공호흡기":
                    DeviceImage.Source = "ventilator.png";
                    break;

                default:
                    DeviceImage.Source = null;
                    break;
            }


            SituationLabel.Text =
                question.Scenario.Situation;


            StatusLabel.Text =
                "상황을 확인하고 답을 선택하세요.";


            StatusLabel.TextColor =
                Color.FromArgb("#64748B");


            SolutionBorder.IsVisible =
                false;


            NextButton.IsVisible =
                false;


            // ======================================
            // 정답 + 오답 3개
            // ======================================
            List<string> choices =
                new List<string>();


            choices.Add(
                question.Scenario.ErrorName);


            foreach (
                string wrong
                in question.Scenario.WrongChoices)
            {
                choices.Add(wrong);
            }


            Shuffle(choices);


            // ======================================
            // 버튼에 선택지 넣기
            // ======================================
            for (
                int i = 0;
                i < answerButtons.Count;
                i++)
            {
                Button button =
                    answerButtons[i];


                button.Text =
                    $"{i + 1}. {choices[i]}";


                button.CommandParameter =
                    choices[i];


                button.BackgroundColor =
                    Color.FromArgb("#2563EB");


                button.TextColor =
                    Colors.White;


                button.IsEnabled =
                    true;
            }
        }


        // ==========================================
        // 답 선택
        // ==========================================
        private void OnAnswerClicked(
            object sender,
            EventArgs e)
        {
            if (sender is not Button button)
                return;


            if (button.CommandParameter
                is not string selectedAnswer)
                return;


            PracticeQuestion question =
                questions[currentIndex];


            // ======================================
            // 오답
            // ======================================
            if (selectedAnswer !=
                question.Scenario.ErrorName)
            {
                wrongCount++;


                WrongCountLabel.Text =
                    $"오답 {wrongCount}회";


                button.BackgroundColor =
                    Color.FromArgb("#DC2626");


                button.IsEnabled =
                    false;


                StatusLabel.Text =
                    "오답입니다. 상황을 다시 확인하고 다른 답을 선택하세요.";


                StatusLabel.TextColor =
                    Color.FromArgb("#DC2626");


                return;
            }


            // ======================================
            // 정답
            // ======================================
            foreach (
                Button answerButton
                in answerButtons)
            {
                answerButton.IsEnabled =
                    false;
            }


            button.BackgroundColor =
                Color.FromArgb("#16A34A");


            StatusLabel.Text =
                "정답입니다! 오류를 정확하게 확인했습니다.";


            StatusLabel.TextColor =
                Color.FromArgb("#15803D");


            CorrectAnswerLabel.Text =
                $"정답 : {question.Scenario.ErrorName}";


            SolutionLabel.Text =
                question.Scenario.Solution;


            SolutionBorder.IsVisible =
                true;


            PracticeProgressBar.Progress =
                (double)(currentIndex + 1) /
                questions.Count;


            // 마지막 문제
            if (currentIndex ==
                questions.Count - 1)
            {
                NextButton.Text =
                    "실습 완료";
            }
            else
            {
                NextButton.Text =
                    "다음 문제";
            }


            NextButton.IsVisible =
                true;
        }

        // ==========================================
        // 학습 기록 저장
        // ==========================================
        private void SaveStudyResult()
        {
            string today =
                DateTime.Today.ToString("yyyy-MM-dd");


            int savedSessions =
                Preferences.Default.Get(
                    $"Session_{today}",
                    0);


            int savedSolved =
                Preferences.Default.Get(
                    $"Solved_{today}",
                    0);


            int savedWrong =
                Preferences.Default.Get(
                    $"Wrong_{today}",
                    0);


            // 완료 실습 횟수 +1
            Preferences.Default.Set(
                $"Session_{today}",
                savedSessions + 1);


            // 해결한 문제 수 누적
            Preferences.Default.Set(
                $"Solved_{today}",
                savedSolved + questions.Count);


            // 오답 횟수 누적
            Preferences.Default.Set(
                $"Wrong_{today}",
                savedWrong + wrongCount);
        }


        // ==========================================
        // 다음 문제 / 실습 완료
        // ==========================================
        private async void OnNextClicked(
            object sender,
            EventArgs e)
        {
            // 마지막 문제인 경우
            if (currentIndex == questions.Count - 1)
            {
                // 학습 기록 저장

                if (!NextButton.IsEnabled)
                    return;

                NextButton.IsEnabled = false;

                try
                {
                    StudyService studyService = new();

                    await studyService.SaveResultAsync(
                        questions.Count,
                        wrongCount);
                }
                catch (Exception ex)
                {
                    NextButton.IsEnabled = true;

                    await DisplayAlert(
                        "저장 실패",
                        ex.Message,
                        "확인");

                    return;
                }



                await DisplayAlert(
                    "실습 완료",
                    $"{questions.Count}개의 문제를 모두 해결했습니다.\n" +
                    $"오답 {wrongCount}회\n\n" +
                    "학습 기록이 저장되었습니다.",
                    "확인");


                await Shell.Current.GoToAsync("..");

                return;
            }


            // 다음 문제로 이동
            currentIndex++;

            ShowQuestion();


            // 화면 맨 위로 이동
            if (Content is ScrollView scrollView)
            {
                await scrollView.ScrollToAsync(
                    0,
                    0,
                    false);
            }
        }


        // ==========================================
        // 랜덤 섞기
        // ==========================================
        private static void Shuffle<T>(
            IList<T> list)
        {
            for (
                int i = list.Count - 1;
                i > 0;
                i--)
            {
                int randomIndex =
                    Random.Shared.Next(
                        i + 1);


                T temp =
                    list[i];


                list[i] =
                    list[randomIndex];


                list[randomIndex] =
                    temp;
            }
        }
    }
}
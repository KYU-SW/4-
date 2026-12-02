
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace Cortis
{
    public class StudyService
    {
        private const string FirebaseUrl =
            "https://corits-1f759-default-rtdb.firebaseio.com/";

        private static readonly HttpClient client = new();

        private static readonly JsonSerializerOptions options =
            new()
            {
                PropertyNameCaseInsensitive = true
            };

        // 현재 로그인한 사용자의 데이터 주소
        private string GetUserUrl(string path)
        {
            var user = AuthService.CurrentUser;

            if (user == null)
            {
                throw new Exception(
                    "로그인이 필요합니다.");
            }

            return FirebaseUrl
                + $"users/{user.UserId}/{path}.json"
                + $"?auth={Uri.EscapeDataString(user.IdToken)}";
        }

        // 기존 값에 숫자를 더하기
        private static object Increment(int value)
        {
            return new Dictionary<string, object>
            {
                [".sv"] = new { increment = value }
            };
        }

        // 학습 결과 저장
        public async Task SaveResultAsync(
            int solved, int wrong)
        {
            string today =
                DateTime.Today.ToString("yyyy-MM-dd");

            string url =
                GetUserUrl($"studyHistory/{today}");

            var updates = new
            {
                sessions = Increment(1),
                solved = Increment(solved),
                wrong = Increment(wrong)
            };

            using var request =
                new HttpRequestMessage(
                    HttpMethod.Patch, url);

            request.Content =
                JsonContent.Create(updates);

            using var response =
                await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    "학습 기록 저장 실패: "
                    + (int)response.StatusCode);
            }
        }

        // 오늘의 학습 기록 불러오기
        public async Task<StudyRecord> GetTodayAsync()
        {
            string today =
                DateTime.Today.ToString("yyyy-MM-dd");

            string url =
                GetUserUrl($"studyHistory/{today}");

            string json =
                await client.GetStringAsync(url);

            return JsonSerializer.Deserialize<StudyRecord>(
                json, options) ?? new StudyRecord();
        }

        // 전체 학습 기록 불러오기
        public async Task<Dictionary<string, StudyRecord>>
            GetHistoryAsync()
        {
            string url =
                GetUserUrl("studyHistory");

            string json =
                await client.GetStringAsync(url);

            return JsonSerializer.Deserialize<
                Dictionary<string, StudyRecord>>(
                    json, options) ?? new();
        }
    }

    // 학습 기록 데이터 구조
    public class StudyRecord
    {
        public int Sessions { get; set; }

        public int Solved { get; set; }

        public int Wrong { get; set; }
    }
}

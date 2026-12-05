<p align="center"><img src="app-icon.png" width="100" alt="Cortis icon" /></p>
<h1 align="center">Cortis | 의료기기 오류 대응 학습 앱</h1>
<p align="center">Medical Device Error Response Training · .NET MAUI / Firebase</p>

## 1. 프로젝트 배경 및 필요성
의료IT공학 및 의료기기 관련 전공 학생은 실습 장비와 실습 시간의 제약 때문에 다양한 장비 오류를 반복 경험하기 어렵다. 실제 환자가 연결된 장비에서 시행착오를 겪는 것은 안전상 적절하지 않다. Cortis는 증상 기반 모의 문항과 오류 대응 가이드를 제공해, 실습 전 오류 원인 판단과 안전한 점검 순서를 익히도록 설계한 교육용 Android 앱이다. 실제 환자 진단·치료나 장비 제어를 목적으로 하지 않는다.

**학습 대상:** 의료기기 사용을 처음 배우는 전공 학생 및 초보 학습자. **학습 목표:** (1) 5종 장비의 대표 오류를 관찰 증상으로 구분 (2) 사용 전 확인 및 대응 절차 설명 (3) 고위험 장비에서 임의 조작을 피하고 보고 기준 이해 (4) 하루 3문제 목표와 최근 7일 기록을 통해 반복 학습.

## 2. 주요 기능 및 구현
| 기능 | 구현 내용 | 주요 파일 |
|---|---|---|
| 회원가입·로그인·로그아웃 | 이메일 인증, UID 및 ID 토큰 기반 접근 | `LoginPage.xaml.cs`, `AuthService.cs`, `MyPage.xaml.cs` |
| 랜덤 실습 | 서로 다른 의료기기 3종 × 오류 1개, 4지선다 | `PracticePage.xaml.cs` |
| 정오답 피드백 | 오답 재시도, 정답 후 상세 가이드 | `PracticePage.xaml` / `.cs` |
| 의료기기 가이드 | 기기·오류 선택 후 동일한 원격 해설 조회 | `GuidePage.xaml` / `.cs` |
| 학습 목표 | 오늘 해결 문제 수 기준 3문제 목표 및 실습·오답 통계 | `HomePage.xaml.cs` |
| 개인별 기록 | 날짜별 실습·해결·오답 수 저장, 최근 7일 합산 | `StudyService.cs`, `MyPage.xaml.cs` |

## 3. 기술 아키텍처
![Cortis software architecture](docs/images/architecture.png)

.NET MAUI XAML 화면과 C# 코드 비하인드 방식이다. UI와 서비스 클래스의 역할을 분리하며, 별도의 MVVM 프레임워크나 AI 모델은 사용하지 않는다.

```mermaid
flowchart LR
  L[LoginPage] --> A[AuthService]
  A --> FA[Firebase Authentication]
  L --> S[AppShell]
  S --> H[HomePage]
  S --> G[GuidePage]
  S --> M[MyPage]
  H --> P[PracticePage]
  P --> F[FirebaseService]
  G --> F
  F --> D[(medicalDevices)]
  P --> T[StudyService]
  H --> T
  M --> T
  T --> U[(users / UID / studyHistory)]
```

### 데이터 우선순위와 예외 동작
- 신규 실습 시작 시 `FirebaseService.GetMedicalDevicesAsync()`가 `medicalDevices.json`을 HTTP GET으로 조회한다. 현재 실행 경로는 **Firebase 우선이 아니라 Firebase 전용**이다. 기존 `CreateDevices()`의 로컬 문항과 `SaveStudyResult()`의 Preferences 기록 함수는 이전 구현의 잔존 코드이며 자동 대체 경로가 아니다.
- 유효한 기기 3종 미만 또는 전체 고유 오류명 4개 미만, 네트워크·역직렬화 실패 시 문제 출제를 중단하고 선택 버튼을 비활성화하며 연결 오류를 안내한다. 이미 출제된 세트는 페이지 내 메모리에 유지된다.
- 무작위로 기기 3종과 각 오류 하나를 뽑고 동일 기기의 다른 오류를 우선 오답 후보로 선정한다. 부족하면 다른 기기 후보로 보충한다. 제공 데이터는 각 기기 4개 고유 오류를 포함하므로 정상 데이터에서는 같은 기기 보기 4개가 구성된다.
- 정답 선택 시 `SolutionLabel`에 해설을 표시하고 마지막 문제 완료 시 `StudyService.SaveResultAsync()`를 호출한다. 서버 측 increment를 이용해 실습 1회, 해결 문제 수, 오답 수를 날짜별로 누적한다. 오답 수는 오답 선택 횟수이며 정답률과 동일한 지표가 아니다.
- 저장 실패 시 오류 메시지와 재시도 버튼을 제공한다. 홈·마이는 조회 실패를 표시한다. 자동 오프라인 대체, ID 토큰 자동 갱신, 네트워크 응답 유실 시 완전한 멱등 저장은 아직 구현하지 않았다. 기존 로컬 기록은 자동 이전하지 않는다.

```mermaid
flowchart TD
  A[실습 시작] --> B[Firebase 문항 조회]
  B --> C{조회 및 데이터 조건 충족?}
  C -->|아니오| X[연결 오류 / 홈에서 재시도]
  C -->|예| D[3종 기기 / 각 1문항]
  D --> E[4지선다 답변]
  E --> F{정답?}
  F -->|아니오| G[오답 횟수 증가]
  G --> E
  F -->|예| H[판단 근거 / 대응 가이드]
  H --> I{3문제 완료?}
  I -->|아니오| E
  I -->|예| J[UID별 기록 저장]
  J --> K{저장 성공?}
  K -->|아니오| R[오류 안내 및 재시도]
  R --> J
  K -->|예| L[홈 및 마이 기록 조회]
```

## 4. 학습 콘텐츠와 근거
| 의료기기 | 오류 유형 | 수 |
|---|---|---:|
| 혈압계 | 커프·공기압, 움직임, 배터리, 측정 자세 | 4 |
| 심전도 모니터 | 전극 접촉, 근육 잡음, 케이블, 전기 간섭 | 4 |
| 산소포화도계 | 센서 위치, 저관류, 외부광, 움직임 | 4 |
| 수액펌프 | 라인 폐색, 공기 감지, 설정 불일치, 배터리 | 4 |
| 인공호흡기 | 회로 분리, 누출, 폐색, 산소 공급 | 4 |
| 합계 | 증상 중심 모의 시나리오 | 20 |

문항은 관찰 가능한 증상과 조건을 제시하고, 정답 뒤에 판단 근거 → 사용 전 확인 → 오류 대응 절차 → 주의사항 → 교육용 안내를 제공한다. AHA, FDA 및 제조사 공식 자료의 적용 범위를 [20문항 근거 매핑 및 검수 기록](docs/CONTENT_REVIEW.md)에 정리했다. 특정 모델의 알람 코드나 의료적 진단을 그대로 재현한 것은 아니다. 전문 의료진·의공 담당자의 최종 검수는 아직 필요하다.

**예시 (수액펌프):** 환자와 연결하지 않은 실습용 펌프에서 주입 중단과 압력 상승이 관찰되는 상황을 통해 라인 폐색 가능성을 판단한다. 가이드에서는 의료진 보고와 모의 점검 절차, 임의 조작 금지를 학습한다.

## 5. 데이터 구조 및 보안
```text
medicalDevices/{deviceId}/name
medicalDevices/{deviceId}/errors/{errorId}/errorName
medicalDevices/{deviceId}/errors/{errorId}/situation
medicalDevices/{deviceId}/errors/{errorId}/solution
users/{uid}/studyHistory/{yyyy-MM-dd}/sessions
users/{uid}/studyHistory/{yyyy-MM-dd}/solved
users/{uid}/studyHistory/{yyyy-MM-dd}/wrong
```
원격 문항은 [data/medicalDevices.json](data/medicalDevices.json)의 구조를 사용한다. 데이터베이스는 Firestore가 아닌 Realtime Database다. 사용자 인증은 Firebase Authentication REST API이며, 인증된 UID를 이용한 데이터 접근 규칙으로 개인별 기록을 구분한다. [설정 및 보안 규칙 예시](docs/SETUP.md)를 참고한다. 의료기기 데이터의 공개 읽기는 허용하되 클라이언트 쓰기는 금지하는 설계이다. 실제 서버의 규칙은 운영자가 확인해야 한다.

## 6. 실제 앱 화면
| 홈 (이전 버전) | 실습 (이전 버전) | 마이 (이전 버전) | 상세 오류 가이드 (개선 후) |
|:---:|:---:|:---:|:---:|
|<img src="home.png" width="180" alt="홈"/>|<img src="practice.png" width="180" alt="실습"/>|<img src="my.png" width="180" alt="마이"/>|<img src="docs/images/guide-result.png" width="180" alt="수액펌프 대응 가이드"/>|

기존 3개 이미지는 개발 중 캡처이며 최신 개인별 기록 화면을 보증하지 않는다. 개선 후 가이드 사진은 실제 에뮬레이터 실습 화면이다. 최종 로그인·홈·가이드 탭·마이 화면은 추가 캡처 예정이며 [검증 기록](docs/TEST_REPORT.md)에 증거 경로를 남긴다.

## 7. 차별성 및 기대효과
| 비교 | Hamilton VenTrainer | 제조사별 사용 안내 (B. Braun 교육 자료 등) | Cortis |
|---|---|---|---|
| 목적 | 인공호흡기 조작 시뮬레이션 | 제품 사용 및 안전 교육 | 여러 기기의 오류 원인 판단 입문 교육 |
| 주요 방식 | 실제와 유사한 기기 인터페이스 | 설명서·교육 동영상 | 증상 기반 4지선다·상세 해설 |
| 범위 | Hamilton 인공호흡기 중심 | 제조사 제품 중심 | 5종 기기의 공통 오류 20개 |
| 기록 | 해당 자료에서 직접 비교하지 않음 | 해당 자료에서 직접 비교하지 않음 | 개인별 일일 목표·7일 기록 |

출처: [Hamilton VenTrainer](https://www.hamilton-medical.com/en_US/Academy/VenTrainer.html), [B. Braun Training](https://www.bbraun.ie/en/products-and-solutions/therapies/infusion-therapy/training.html). 기능의 우월성이나 독점성은 주장하지 않는다. Cortis는 조작 시뮬레이터를 대체하지 않고 초기 학습과 반복 복습을 지원한다.

기대효과: 오류 상황 판단 역량 강화, 안전한 사용법 이해, 실무 적응 준비, 자기주도 학습 지원. 실제 안전사고 감소 또는 교육 효과는 입증되지 않았다. [사전·사후 평가 설계 및 개인 기여 확인표](docs/EVALUATION.md)를 참고한다.

## 8. 실행 및 검증
- 환경: Visual Studio 2022, .NET 9 / MAUI Android workload, Android SDK, C# / XAML, Firebase REST / JSON, Git.
- `Cortis.sln`을 열고 Android 에뮬레이터 또는 기기를 선택한다. Firebase 구성은 [설정 가이드](docs/SETUP.md)를 따른다.

```powershell
dotnet build .\Cortis\Cortis.csproj -f net9.0-android -c Debug -p:TargetFrameworks=net9.0-android
python -m unittest discover -s tests -v
```

자동 테스트는 문항 데이터 계약을 검사하며 Android UI 테스트나 임상 검증과 다르다. [테스트 결과 및 수동 테스트표](docs/TEST_REPORT.md)와 [GitHub Actions](https://github.com/KYU-SW/4-/actions)를 참조한다. APK는 [Releases](https://github.com/KYU-SW/4-/releases)에 등록 후 해당 커밋과 설치 확인 결과를 기록한다. 현재 패키지 자체에는 APK가 포함되지 않는다.

## 9. 프로젝트 구성
```text
Cortis.sln
Cortis/
  App.xaml(.cs), AppShell.xaml(.cs)   # 앱 시작 및 화면 이동
  LoginPage.xaml(.cs)               # 인증 UI
  HomePage.xaml(.cs)                # 일일 학습 현황
  PracticePage.xaml(.cs)            # 랜덤 실습 및 해설
  GuidePage.xaml(.cs)               # 기기별 오류 가이드
  MyPage.xaml(.cs)                  # 최근 7일 기록 및 로그아웃
  AuthService.cs                    # 인증 REST API
  FirebaseService.cs                # 원격 문항 조회
  FirebaseModels.cs                 # 문항 모델
  StudyService.cs                   # 개인별 학습 기록 REST API 및 모델
  Resources/, Platforms/            # 이미지, 스타일, 플랫폼 설정
 data/medicalDevices.json            # 20문항 샘플 데이터
 docs/                              # 기술·근거·검증·평가 자료
 tests/                             # 자동 데이터 검사
 .github/workflows/                 # 자동 검사 및 Android 빌드
```

## 10. 평가 대응 자료
- [평가 항목별 근거 위치](docs/RUBRIC_MAP.md)
- [파일럿 사전·사후 평가 문항](docs/PILOT_QUIZ.md)

## 11. 한계 및 향후 개선
제조사·모델별 알람 확장, 전문 검수, 교육 효과 실험, 오프라인 처리, 토큰 자동 갱신, 완전한 중복 저장 방지, 자동 UI 테스트가 남아 있다. .NET 9 프로젝트를 기준으로 하며 장기 유지보수 시 지원 중인 MAUI 버전으로 이전을 검토한다. 개발 이력은 [커밋](https://github.com/KYU-SW/4-/commits/main/)에서 확인할 수 있다.

> 교육용 모의 실습 프로젝트. 실제 환자에게는 의료진의 판단 및 해당 제조사 공식 사용설명서·의료기관 절차를 우선한다. 실제 환자정보는 입력하지 않는다.

# 설치, Firebase 구성, APK 배포

## Android 빌드
Visual Studio에서 .NET MAUI 개발 워크로드 및 Android SDK를 설치한다. 프로젝트는 net9.0-android이며 .NET 9 SDK가 필요하다. 저장소 루트에서 `dotnet --info`, `dotnet workload list`로 환경을 확인한다.

```powershell
dotnet build .\Cortis\Cortis.csproj -f net9.0-android -c Debug -p:TargetFrameworks=net9.0-android
```

F5 실행 후 테스트 계정으로 확인한다. 실제 Firebase 계정 비밀번호, ID/refresh 토큰, 관리자 키는 저장소나 캡처에 포함하지 않는다.

## Firebase 구성
- Firebase Authentication의 Email/Password 활성화. 새 프로젝트를 쓸 경우 `AuthService.cs`의 Web API Key와 `FirebaseService.cs`, `StudyService.cs`의 DB URL을 동일 프로젝트의 값으로 수정.
- `data/medicalDevices.json`은 **medicalDevices 노드의 값**이다. 빈 테스트 DB에서 `medicalDevices` 노드를 만들어 그 경로에만 등록한다. 기존 DB 최상위에 가져오면 사용자 학습 기록이 덮어써질 수 있으므로 주의한다. 운영 DB의 사용자 데이터는 절대로 내보내 공개 저장소에 넣지 않는다.
- 규칙 예시(운영 규칙은 별도 확인, 필요 시 테스트 프로젝트에서 검증):

```json
{
  "rules": {
    ".read": false,
    ".write": false,
    "medicalDevices": { ".read": true, ".write": false },
    "users": {
      "$uid": {
        ".read": "auth != null && auth.uid === $uid",
        ".write": "auth != null && auth.uid === $uid"
      }
    }
  }
}
```

사용자 자신의 기록 변조까지 막는 서버 검증은 구현하지 않았다. Firebase Web API Key는 클라이언트 식별에 사용되는 값이며 관리자 비밀 키와 다르지만 적절한 API 제한과 DB 규칙이 필요하다.

## APK 제출
Debug 빌드 기반의 평가용 APK를 생성한다. Windows PowerShell, 저장소 루트:

```powershell
dotnet build .\Cortis\Cortis.csproj -f net9.0-android -c Debug -p:TargetFrameworks=net9.0-android -p:AndroidPackageFormats=apk
Get-ChildItem .\Cortis\bin\Debug\net9.0-android -Recurse -Filter '*-Signed.apk'
```

생성된 signed APK를 에뮬레이터/테스트 기기에 설치하고 동작을 확인한다. 기존 앱과 서명이 다를 수 있으므로 학습 기록 보존 여부를 확인한 후 설치한다. Android SDK의 adb가 설정되어 있으면 `adb install -r <signed-apk-path>`로 설치 가능하다. 저장소 Releases에서 태그 `v1.0.0`(이미 존재하면 새 버전)을 생성하고 실제 APK를 첨부한다. 버전·커밋 SHA·SHA256 해시(`Get-FileHash <apk-path>`) 및 설치 환경을 릴리스 설명에 기록한다. 서명 비밀번호 및 keystore는 공개하지 않는다.

참고: [Microsoft .NET MAUI Android publish](https://learn.microsoft.com/en-us/dotnet/maui/android/deployment/publish-cli?view=net-maui-9.0), [Firebase REST](https://firebase.google.com/docs/database/rest/start), [Firebase Database Security Rules](https://firebase.google.com/docs/database/security).

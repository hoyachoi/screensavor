# Windows 11 플립 시계 화면 보호기

WPF 및 .NET으로 빌드된 간단하고 시각적으로 매력적인 Windows 11용 플립 시계 화면 보호기입니다.

## 사전 요구 사항
- Windows 11
- .NET Desktop Runtime (컴파일된 애플리케이션을 사용하는 경우)

## 빌드 방법

직접 애플리케이션을 빌드하려면 .NET SDK가 설치되어 있어야 합니다.

1. 터미널/명령 프롬프트를 엽니다.
2. `FlipClockScreensaver` 디렉토리로 이동합니다.
3. 다음 명령을 실행하여 프로젝트를 빌드합니다:

```bash
dotnet build -c Release
```

4. `bin/Release/net10.0-windows/` 폴더 내에서 실행 파일을 찾을 수 있습니다. 대상 프레임워크에 따라 `net10.0-windows` 대신 `.NET 6/7/8`이 될 수도 있습니다.

## 설치 방법

Windows는 화면 보호기 파일이 `.scr` 확장자를 가질 것으로 예상합니다.

1. 출력 폴더에서 빌드된 실행 파일(`FlipClockScreensaver.exe`)을 찾습니다.
2. 파일 이름을 `FlipClockScreensaver.scr`로 변경합니다.
3. `.scr` 파일을 마우스 오른쪽 버튼으로 클릭하고 **설치(Install)**를 선택합니다. 그러면 자동으로 Windows System 폴더에 복사되고 화면 보호기 설정 대화 상자가 열립니다.
4. 또는 `.scr` 파일을 `C:\Windows\System32\`로 이동한 다음 Windows 시작 메뉴에서 "화면 보호기 설정"을 열어 선택하고 구성할 수 있습니다.

## 기능
- 완전한 검은색 배경
- 시간, 분, 초를 위한 간단한 플립 시계 텍스트 표시
- 마우스 이동, 마우스 클릭 또는 키 누름 시 올바르게 종료
- 표준 `/s`, `/c`, `/p` 창 화면 보호기 인수 구문 분석
# 작업 진행 상황

## 구현 및 검증 상태

- `main` 브랜치에 `GPAManagement.sln`과 .NET Framework 4.8 Windows Forms 프로젝트를 추가했다.
- 학년·학기별 과목 추가·수정·삭제, 학기별·전체 학점 가중 평균, UTF-8 텍스트 저장·불러오기를 구현했다. 주요 컨트롤은 `MainForm.Designer.cs`에 배치했다.
- Linux의 MSBuild에서 .NET Framework 4.8 참조 어셈블리를 사용해 Debug와 Release를 빌드했다. 경고와 오류 없이 Windows GUI 실행 파일을 생성했다.
- 실제 Windows에서 Visual Studio 2022 빌드, 디자이너 열기, 화면 표시 및 파일 대화상자 동작을 검증해야 한다.
- 원격 저장소는 [Fl4v0r/gpa-management](https://github.com/Fl4v0r/gpa-management)이며, 두 기기에서 `main`으로 작업을 이어간다.

## Windows에서 확인할 항목

1. `GPAManagement.sln`을 열고 `MainForm.cs`의 디자이너에서 입력란, 목록, 버튼을 선택할 수 있는지 확인한다. 솔루션을 빌드하고 F5로 실행한다.
2. 1학년 1학기에 A+ 3학점과 F 1학점, 1학년 2학기에 B0 2학점을 추가한다. 1학기 평균 3.38, 2학기 평균 3.00, 전체 평균 3.25가 표시되는지 확인한다.
3. 과목을 선택해 수정·삭제하고 목록과 두 평균이 갱신되는지 확인한다.
4. 한글 과목명을 포함한 데이터를 저장하고 프로그램을 다시 열어 불러온다. 각 학기의 목록과 평균이 복원되는지 확인한다. 잘못된 형식의 파일을 열어 오류가 표시되고 현재 목록이 보존되는지도 확인한다.

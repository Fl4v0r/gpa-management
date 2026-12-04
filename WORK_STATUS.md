# 작업 진행 상황

## 구현 및 검증 상태

- `main` 브랜치에 `GPAManagement.sln`과 .NET Framework 4.8 Windows Forms 프로젝트를 추가했다.
- 학년·학기별 과목 추가·수정·삭제, 학기별·전체 학점 가중 평균, UTF-8 텍스트 저장·불러오기를 구현했다. 주요 컨트롤은 `Form1.Designer.cs`에 배치했다.
- Linux의 MSBuild에서 .NET Framework 4.8 참조 어셈블리를 사용해 Debug와 Release를 빌드했다. 경고와 오류 없이 Windows GUI 실행 파일을 생성했다.
- 실제 Windows에서 Visual Studio 2022 빌드, 디자이너 열기, 화면 표시 및 파일 대화상자 동작을 검증해야 한다.
- 원격 저장소는 [Fl4v0r/gpa-management](https://github.com/Fl4v0r/gpa-management)이며, 두 기기에서 `main`으로 작업을 이어간다.

## 강의 예제 기반 리팩터링

- 3주차 PDF 24~26쪽의 `btn_draw`와 `btn_draw_Click`, 5주차 11~16쪽의 `Form1_Load`, 9주차 2~4쪽의 `num_1`과 버튼 이벤트, 11주차 15~18쪽의 `tb_name`과 `btn_` 이벤트를 폼 구조와 명명에 적용했다.
- 2주차 44~54쪽의 인덱스 기반 문자열 서식과 4주차 3~6쪽의 배열·반복문 예제를 참고했다. 과목 목록은 현재의 추가·삭제 동작을 간결하게 유지하도록 `List<Course>`를 사용한다.
- 7주차 14쪽의 `File.ReadAllLines`를 유지하고 22~24쪽의 `StreamWriter.WriteLine`으로 저장한다. 62~63쪽의 예외 처리 흐름과 기존 UTF-8 탭 구분 파일 형식을 유지한다.
- Linux에서 .NET Framework 4.8 참조 어셈블리로 Debug·Release를 다시 빌드했다. 화면 배치 속성, 이벤트 9개, 프로젝트 참조를 정적으로 검사했다. 임시 검사에서 기존 형식 읽기, 저장 바이트 일치, 잘못된 행 거부, 평점 표시를 확인했다.
- Windows에서의 Visual Studio 빌드, 디자이너와 실제 실행은 아래 절차로 확인한다.

## 디자이너 이벤트 연결

- `Form1.Designer.cs`의 컨트롤 선언과 초기화, 이벤트 등록 9개를 기존 .NET Framework WinForms 디자이너의 코드 생성 형식에 맞췄다. 이벤트별 연결은 한 개이며 기존 UI 속성과 핸들러를 유지했다.
- Linux에서 .NET Framework 4.8 참조 어셈블리로 Debug와 Release를 경고 없이 다시 빌드했다. Windows에서 디자이너의 이벤트 목록 표시와 편집은 아래 절차로 확인한다.

## Visual Studio 프로젝트 이식

- 첨부 솔루션, 프로젝트 설정, 진입점, Properties, components와 Dispose를 보존하고, 누락된 Form1.resx를 폼 리소스로 등록했다.
- 기존 폼 로직, 파일 형식과 디자이너 이벤트 9개를 대조했다. Linux에서 .NET Framework 4.8 참조 어셈블리로 Debug·Release 프로젝트 빌드를 통과했다.
- 이식본은 로컬 visual-studio-template 브랜치에 보관한다. 기존 main과 원본 ZIP을 보존했다.

## 강의 수준에 맞춘 코드 단순화

- 과목은 일반 Course 클래스와 Course 배열로 표현한다. 4주차 PDF 2~6쪽의 Array.Resize와 반복문을 적용했다. 추가는 배열 끝에 넣고, 삭제는 뒷항목을 한 칸씩 이동한다. 수정은 선택한 과목의 정보를 직접 갱신한다.
- 7주차 PDF 7~11쪽과 22~24쪽의 StreamReader와 StreamWriter 방식으로 한 줄씩 읽고 쓴다. 불러올 때는 임시 배열로 전체 파일을 검사한 후 기존 목록을 교체한다. 저장 형식과 파일 예외 처리는 유지했다.
- Array.Resize의 ref는 길이가 바뀐 새 배열을 원래 변수에 다시 대입하기 위해 필요하다. 불러오는 동안에는 배열이 가득 찰 때만 두 배로 늘리고, 마지막에 읽은 과목 수로 줄인다.
- DataGridViewRow.Tag는 필터링된 화면의 각 행과 원래 과목 객체를 연결한다. int.TryParse는 실패 여부를 반환하고, CultureInfo.InvariantCulture는 기기별 지역 설정과 관계없이 같은 파일 숫자 형식을 적용한다. using은 오류가 발생해도 스트림을 닫고, UTF8Encoding 옵션은 기존 파일의 BOM과 잘못된 UTF-8 검사 방식을 유지한다.
- Linux에서 .NET Framework 4.8 기준 Debug·Release 빌드를 통과했다. 임시 검사에서 기존 형식 읽기, 저장 바이트 일치, 19개 항목의 배열 확장, 빈 목록, 잘못된 행 거부, 평점 표시를 확인했다. 디자이너와 폼 리소스 파일은 변경되지 않았다.
- 브랜치는 visual-studio-template이다. Windows에서 실제 폼 실행과 편집·파일 대화상자는 아래 순서로 확인한다.

## Subject 명명과 double 평점

- 과목 모델과 관련 변수·메서드·컨트롤을 Subject 기준으로 정리했다. 컨트롤 이름을 제외한 디자이너 코드와 이벤트 연결 9개를 대조했다.
- 평점 계산을 double로 통일했다. Math.Round에서 중간값을 0에서 멀어지는 방향으로 반올림해 기존 .NET Framework의 소수점 둘째 자리 표시를 유지한다.
- 과목명과 선택 항목 검사는 Trim과 반복문을 사용한다. 숫자는 int.Parse로 읽고 형식 오류와 범위 초과를 해당 줄의 오류로 표시한다. NumberStyles.None과 CultureInfo.InvariantCulture는 기존 파일 숫자 규칙을, UTF8Encoding은 BOM과 잘못된 UTF-8 검사를 유지한다. Array.Resize와 DataGridViewRow.Tag는 배열의 크기 조정과 화면 행에 연결된 과목을 찾는 데 사용한다.
- Linux에서 .NET Framework 4.8 대상 Debug·Release 빌드, 기존 저장 파일 왕복, 잘못된 숫자와 범위 초과 거부, 평점 중간값 반올림을 확인했다. Windows 실행과 Visual Studio 디자인 탭은 아래 절차로 확인한다.

## 한정자와 주석 정리

- 평점 배열을 인스턴스 필드로 두고 보조 메서드 7개의 주석을 함수의 역할 중심으로 정리했다.
- Linux에서 .NET Framework 4.8 대상 Debug·Release 빌드를 확인했다. Windows 실행과 디자인 탭 확인은 아래 절차를 따른다.

## 파일 예외 처리 단순화

- 저장과 불러오기는 각각 catch (Exception e)에서 e.Message를 표시한다. 불러오기 중 형식 오류가 나면 기존 과목 배열을 유지한다.
- Linux에서 .NET Framework 4.8 대상 Debug·Release 빌드와 파일 처리 회귀 검사를 통과했다. Windows에서 잘못된 파일을 열어 오류 창이 표시되고 목록이 유지되는지 확인한다.

## 기본 파일 입출력과 평점 계산

- 기본 StreamReader와 StreamWriter로 한글을 읽고 쓰며, 헤더와 탭 구분 필드는 유지한다. 새 UTF-8 파일에는 BOM이 붙지 않고 이전 BOM 포함 파일도 읽을 수 있다. 기본 읽기에서 잘못된 UTF-8 바이트는 대체 문자로 읽힐 수 있다.
- int.Parse는 지역 설정을 따르며 숫자 앞뒤 공백과 부호를 허용한다. 과목 값의 범위와 행 구조는 검사하며, 전체 파일이 유효할 때만 기존 배열을 교체한다. 파일 읽기 중 배열은 과목마다 한 칸 늘린다.
- int 학점 합계와 단순 나눗셈으로 평균을 계산하며, 소수점 둘째 자리는 ToString("0.00")이 결정한다. Linux의 임시 실행 검사에서는 2.675와 3.375가 각각 2.68과 3.38로 표시됐다.
- Linux에서 .NET Framework 4.8 대상 Debug·Release 빌드와 이전 한글 파일 읽기, 새 한글 파일 왕복, 빈 파일 목록, 19개 과목, 잘못된 입력 거부를 확인했다. Windows에서 실제 폼, 파일 대화상자와 평점 경계값을 확인한다.

## Windows에서 확인할 항목

1. 루트의 .slnx를 열고 `Form1.cs`의 디자이너에서 입력란, 목록, 버튼을 선택하고 속성을 편집할 수 있는지 확인한다. 저장 버튼을 선택하고 F4로 속성 창을 열어 번개 아이콘의 `Click` 항목에 `btn_save_Click`이 표시되는지 확인한다. 해당 항목의 메서드 목록을 열거나 값 영역을 더블 클릭해 `btn_save_Click`으로 이동하는지 확인한다. 솔루션을 빌드하고 F5로 실행한다.
2. 1학년 1학기에 A+ 3학점과 F 1학점, 1학년 2학기에 B0 2학점을 추가한다. 1학기 평균 3.38, 2학기 평균 3.00, 전체 평균 3.25가 표시되는지 확인한다.
3. 과목을 선택해 수정·삭제하고 목록과 두 평균이 갱신되는지 확인한다.
4. 한글 과목명을 포함한 데이터를 저장하고 프로그램을 다시 열어 불러온다. 각 학기의 목록과 평균이 복원되는지 확인한다. 잘못된 형식의 파일을 열어 오류가 표시되고 현재 목록이 보존되는지도 확인한다.

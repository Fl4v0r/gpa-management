# 대학생 학점 관리 프로그램

대학생이 학기별 수강 과목과 성적을 관리하고 평균 평점과 취득 학점을 확인하는 기말 프로젝트다. 학생이 강의에서 배운 C#과 Windows Forms를 활용해 직접 구현한다.

## 개발 환경

| 항목 | 환경 |
| --- | --- |
| 언어 | C# |
| 프레임워크 | .NET Framework 4.8 |
| GUI | Windows Forms |
| IDE | Visual Studio 2022 |
| 버전 관리 | Git, GitHub |
| 개발 기기 | MacBook Air M4(macOS), Windows 데스크톱 |

실제 빌드와 실행은 Windows에서 검증한다. Visual Studio 2022에서 **.NET 데스크톱 개발** 워크로드와 **.NET Framework 4.8 대상 지정 팩**을 확인한다.

## 구현할 기본 기능

- 학년과 학기 선택
- 과목명, 이수 구분, 학점, 성적 입력
- 과목 등록, 수정, 삭제
- 학기별 평균 평점과 전체 평균 평점 계산
- 전공 및 교양 취득 학점 계산
- 데이터 저장 및 불러오기

Windows Forms 기본 컨트롤을 활용하고, 기능의 정상 동작과 코드 이해를 우선한다. 데이터베이스 연동은 선택 사항이며 추가 기능은 기본 기능을 완성한 뒤 결정한다.

기기 간 작업 규칙은 [AGENTS.md](AGENTS.md), 현재 진행 상황은 [WORK_STATUS.md](WORK_STATUS.md)에서 확인한다.

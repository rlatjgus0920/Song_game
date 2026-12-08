# Song_game 진행 기록

마지막 정리: 2026-12-08, 한국 시간.

## 출처
- 2026-12-08 사용자 요청으로 Steam2D 환경을 복사해 만든 새 프로젝트. 복사한 것: AGENTS.md 공통 규칙, Claude 프로젝트 스킬 4개(game-developer, ponytail, project-memory, smart-coding), Unity 고정 설정(Packages, ProjectSettings, Assets/Settings), 환경 검증용 이동·벽 충돌 장면과 검사 코드(Assets/SongGame), Tools, .vscode, .gitignore 등.
- 제외한 것: Steam2D의 탄막(서바이벌 슈팅) 게임 기획과 인계 기록. Steam2D 저장소는 그대로 유지.
- 이름 변경: 코드 네임스페이스·폴더는 `SongGame`, 문서는 `Song_game`. productGUID는 새로 생성.

## 환경 (Steam2D와 동일, 재설치하지 않음)
- Unity 6000.3.30f1 LTS, URP 17.3.0, Input System 1.20.1. Windows x64 / Mono.
- 에디터 경로 등 세부 사항은 Steam2D의 Docs/PROJECT_STATUS.md 참고.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools\Invoke-Unity.ps1 -Task Editor
powershell -NoProfile -ExecutionPolicy Bypass -File Tools\Invoke-Unity.ps1 -Task Verify
powershell -NoProfile -ExecutionPolicy Bypass -File Tools\Invoke-Unity.ps1 -Task BuildWindows
```

## 검증
- 2026-12-08 데스크톱에서 `Invoke-Unity.ps1 -Task Verify` 통과: SONGGAME_VERIFY_OK assertions=8 (이동 계산, URP, Rigidbody2D 벽 충돌·후퇴). 첫 실행으로 Library 생성.
- Windows 빌드, 사용자 직접 키보드 조작은 아직 확인 안 함.

## GitHub
- 비공개 저장소: https://github.com/rlatjgus0920/Song_game, main. 첫 커밋(README, .gitignore)을 2026-12-08 사용자 승인으로 푸시. 환경 복사분(c2f8240)도 같은 날 사용자 승인으로 푸시.

## 다음 작업
1. 사용자와 Song_game 게임 콘셉트를 정해 Docs/GAME_DESIGN.md에 기록.
2. Claude CLI(`C:\Users\Seohyun\.local\bin\claude.exe`)가 PATH에 없어 PowerShell에서 `claude`가 바로 실행되지 않음. 전체 경로로 실행하거나 사용자 PATH에 추가.

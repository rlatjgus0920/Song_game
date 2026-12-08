# Song_game

Windows / Steam용 2D Unity 프로젝트입니다. Steam2D의 개발 환경과 규칙을 그대로 가져왔고, 게임 기획은 새로 정합니다.

- Unity **6000.3.30f1 LTS** / Universal 2D / URP **17.3.0**
- Codex·Claude 공통 규칙: `AGENTS.md`
- 진행 상황과 다음 작업: `Docs/PROJECT_STATUS.md`
- 게임 기획: `Docs/GAME_DESIGN.md`

Unity에서 `Assets/SongGame/Scenes/Playground.unity`를 열고 Play를 누르면 환경 확인용 장면(WASD 이동, 벽 충돌)이 실행됩니다.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools\Invoke-Unity.ps1 -Task Editor
powershell -NoProfile -ExecutionPolicy Bypass -File Tools\Invoke-Unity.ps1 -Task Verify
powershell -NoProfile -ExecutionPolicy Bypass -File Tools\Invoke-Unity.ps1 -Task BuildWindows
```

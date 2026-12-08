# 게임 내 확인표 (RimWorld 1.7)

준비: 원본 Adaptive Storage Framework를 끄고 이 포크를 켠다. 이 프레임워크를 쓰는 저장 모드를 하나 이상 함께 켠다(예: Adaptive Simple Storage, Neat Storage). 로그 파일은 `LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`.

결과 칸에 O / X / 메모를 적는다. X가 나오면 그 순간의 로그를 함께 남긴다.

| # | 확인 항목 | 실패하면 의심할 곳 | 결과 |
|---|---|---|---|
| 1 | 오류 없이 메인 메뉴까지 로드된다 | 로그의 "Exception applying patches for type" (Harmony 3.0 거부, 트랜스파일러 실패) | |
| 2 | 새 게임을 시작해 저장 건물을 지을 수 있다 | | |
| 3 | 선반에 물건을 넣으면 내용물에 따라 그래픽이 바뀐다 | `Graphics.DrawMesh` 대체, `List` 내부 필드 접근 | |
| 4 | 선반에 든 물건이 바닥 물건처럼 따로 겹쳐 그려지지 않는다 | `HideStoredThingsFromSectionLayerAndOverlayDrawer` (인자 이름 `t`) | |
| 5 | 저장 건물을 클릭하면 내용물 탭이 열리고 목록이 맞다 | `AutomaticallyOpenTab`, `ContentsITab` | |
| 6 | 저장 그룹으로 묶은 건물에서 그룹 탭이 보인다 | | |
| 7 | 선반 안 물건을 선택했을 때 선택 테두리가 물건 위치에 맞는다 | `AdjustSelectionBracketPosition` (제네릭 패치) | |
| 8 | 화면을 확대/축소해도 선반과 내용물 텍스처가 사라지지 않는다 | 원본 이슈 #39, 렌더링 | |
| 9 | 정착민이 선반에 물건을 나르고, 용량이 차면 더 넣지 않는다 | `StoreUtilityPatches`, `StorageLimit` 트랜스파일러 | |
| 10 | 기존 방식(프레임워크를 쓰지 않는) 저장 건물의 정보 문자열이 정상이다 | `ReplaceLegacyStorageInspectString` (`out __result`) | |
| 11 | 저장 건물을 분해해 옮긴 뒤 다시 설치해도 내용물이 유지된다 | `EnablePackingOnMinify` 트랜스파일러 | |
| 12 | 저장 후 불러오기가 된다 | | |
| 13 | 1.6에서 만든 세이브를 불러올 수 있다 | `SaveGameCompatibility` | |
| 14 | 로드 중 XML 패치 오류가 없다 | 소스 없이 복사한 DLL (`CopyOperation`, `PatchOperationSet`, `PatchOperationTryAdd`, `PostInheritanceOperation`, `DefNameLink`, `SaveGameCompatibility`) | |
| 15 | 물건이 많은 정착지에서 대량 운반을 포함해 2시간 이상 플레이해도 튕김이나 저장 내용물 이상이 없다 | 참조 배열 복사(수정 기록 9번), `List` 내부 필드 접근 | |
| 16 | 30분 이상 플레이한 뒤 `Player.log`에 `AdaptiveStorage` 또는 `adaptive.storage.framework`가 들어간 오류가 없다 | | |

모든 항목이 O이면 README의 "게임 내 확인 상태"를 확인한 날짜와 게임 버전으로 바꾼다.

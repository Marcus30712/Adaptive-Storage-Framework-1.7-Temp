# Harmony 3.0 패치 대조표 (RimWorld 1.7.5028 참조 기준)

Harmony 3.0은 `__instance`·`__result`의 타입이 대상 메서드와 맞지 않으면 패치를 거부한다.
아래 "자동"은 CI의 컴파일 타임 테스트(`HarmonyPatches/Net10SignatureChecks.cs`, 기록 `build-logs/signature-check.txt`)로 확인했다는 뜻이다.
이 테스트는 일부러 틀린 기대값 1건을 넣어 실패하는 것을 먼저 확인한 뒤(`CS0029`, `Exact<float>` → `Exact<int>`) 바로잡았다.
`__instance`는 모든 패치에서 `[HarmonyPatch(typeof(X), nameof(X.M))]`의 `X`와 같은 타입으로 선언돼 있고, `nameof`가 1.7 참조로 컴파일되므로 대상 멤버의 존재도 함께 확인된다.

## 접두/접미 패치 (18)

| 패치 | 대상 | 주입 인자 | 확인 | 판정 |
|---|---|---|---|---|
| AddITabToStockpileZones | `Zone_Stockpile.GetInspectTabs` | `__result: IEnumerable<InspectTabBase>`, `__instance` | 자동 | 일치 |
| AddITabToLegacyStorages | `Thing.GetInspectTabs` | `__result: IEnumerable<InspectTabBase>`, `__instance` | 자동 | 일치 |
| ImprovedConfigErrors | `ThingDef.ConfigErrors` | `ref __result: IEnumerable<string>`, `__instance` | 자동 | 일치 |
| SaveGameCompatibility | `BackCompatibility.GetBackCompatibleType` | `baseType`, `providedClassName`, `node`, `ref __result: Type` | 자동(반환 타입, 인자 이름) | 일치 |
| ReplaceLegacyStorageInspectString | `Building_Storage.GetInspectString` | `__instance`, `out __result: string` | 자동(타입) | 일치. `out` 주입 허용 여부는 판단 불가 ① |
| HideStorageGizmos | `Building_Storage.GetGizmos` | `__result: IEnumerable<Gizmo>`, `__instance` | 자동 | 일치 |
| PreventSelectionUnderMouse | `Selector.SelectableObjectsUnderMouse` | `__result: IEnumerable<object>` | 자동 | 일치 |
| PreventSelectionInRect | `ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct` | `ref __result: IEnumerable<Thing>` | 자동 | 일치 |
| ThingDefStatDrawEntries | `ThingDef.SpecialDisplayStats` | `__result: IEnumerable<StatDrawEntry>`, `__instance`, `req` | 자동 | 일치 |
| AdjustThingTemperature | `Thing.AmbientTemperature` (getter) | `__instance`, `ref __result: float` | 자동 | 일치 |
| AutomaticallyOpenTab | `SelectionDrawer.Notify_Selected` | `t: object` | 자동(인자 이름) | 일치 |
| NotifyItemStackChanged | `ListerMergeables.Notify_ThingStackChanged` | `__instance`, `t: Thing` | 자동(인자 이름) | 일치 |
| FixVanillaVegetarianFilter | `SpecialThingFilterWorker_Vegetarian.Matches` | `t: Thing` | 자동(인자 이름) | 일치 |
| HideStoredThingLabels | `ThingWithComps.DrawGUIOverlay` | `__instance` | `nameof` 컴파일 | 일치 |
| RemoveInvalidDefsOnStorageSettingsLoading | `ThingFilter.ExposeData` | `__instance` | `nameof` 컴파일 | 일치 |
| UpdateInvalidHaulablesAndMergeables | `FilthMonitor.FilthMonitorTick` | 없음 | `nameof` 컴파일 | 일치 |
| HideStoredThingsFromSectionLayerAndOverlayDrawer | `SectionLayer_ThingsGeneral.TakePrintFrom`, `OverlayDrawer.RenderForbiddenOverlay` | `t: Thing` | `nameof` 컴파일. 인자 이름은 미확인 | 판단 불가 ② |
| StoreUtilityPatches.PreventStorageLookupFaster | `StoreUtility.TryFindBestBetterStoreCellForWorker` (문자열 지정) | `t: Thing`, `slotGroup: ISlotGroup` | 없음 | 판단 불가 ② |
| AdjustSelectionBracketPosition | `SelectionDrawerUtility.CalculateSelectionBracketPositionsWorld<object>` | `obj: object`, `ref worldPos: Vector3` | `nameof` 컴파일 | 판단 불가 ③ |
| InitializeGraphicsDefs (수동 `Harmony.Patch`) | `PlayDataLoader.ResetStaticDataPost` | 없음 | 대리자 변환 컴파일 | 일치 |

## 트랜스파일러 (7)

`StoreUtilityPatches`(`NoStorageBlockersIn`), `EnablePackingOnMinify`, `CacheZoomAndMousePosition`, `StorageLimit`, `RegisteredAtThingGridEvent`, `DeregisteredAtThingGridEvent`, `ModCompatibility/SaveOurShip2`.

트랜스파일러는 게임 메서드의 IL을 찾아 바꾸므로 주입 인자 타입 검사와 무관하다. 1.7 게임 코드의 IL이 1.6과 같은 모양인지는 빌드로 알 수 없다. 판단 불가 ④.

## 그 밖의 파일 (6)

`Fishery/FishTranspiler.cs`, `Fishery/Reflection.cs`, `Fishery/FunctionPointers/*`, `OnStartup.cs`, `AdaptiveStorageFrameworkMod.cs`, `ModCompatibility/*`는 패치를 선언하지 않거나 위 표에 포함됐다. `OnStartup`은 타입별 `CreateClassProcessor(type).Patch()`를 쓰며 인자 없는 `PatchAll()`은 없다.

## 수정한 패치

없음. 대조에서 불일치가 나오지 않았다.

## 판단 불가 목록 (게임에서 확인)

1. `out string __result` 접두 패치를 Harmony 3.0이 받아들이는지. 증상: 기존 방식 저장 건물의 정보 문자열이 원래대로 나옴, 로그에 `ReplaceLegacyStorageInspectString` 패치 오류.
2. 이름으로 주입하는 인자(`t`, `slotGroup`)가 1.7에서도 같은 이름인지. 증상: 로그에 해당 패치 오류, 선반에 든 물건이 바닥 물건처럼 따로 그려짐.
3. 제네릭 메서드의 `object` 인스턴스 패치가 .NET 10 런타임에서 모든 참조 타입 호출에 적용되는지. 증상: 선반 안 물건의 선택 테두리 위치가 어긋남.
4. 트랜스파일러 7개가 1.7 게임 코드에서 대상 IL을 찾는지. 증상: 로그에 "Exception applying patches for type" 오류.

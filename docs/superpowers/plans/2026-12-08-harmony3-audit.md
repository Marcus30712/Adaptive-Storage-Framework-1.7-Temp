# Harmony 3.0 패치 대조표 (RimWorld 1.7.5028 참조 기준)

Harmony 3.0은 `__instance`·`__result`의 타입이 대상 메서드와 맞지 않으면 패치를 거부한다.
**"컴파일 호환"의 뜻:** 1.7 참조로 컴파일했을 때 대상 멤버가 있고, 반환 타입이 패치의 `__result`와 정확히 같고, 기대한 이름의 인자가 패치의 인자 타입을 받는다는 것까지다. 대상이 그 타입에 직접 선언돼 있는지(상속만 받는지), 인자 타입이 정확히 같은지, 오버로드가 늘었는지는 확인하지 않았다. 즉 "Harmony 3.0이 받아들인다"는 보증이 아니다.

아래 "자동"은 CI의 컴파일 타임 테스트(`HarmonyPatches/Net10SignatureChecks.cs`, 기록 `build-logs/signature-check.txt`)로 확인했다는 뜻이다.
이 테스트는 일부러 틀린 기대값 1건을 넣어 실패하는 것을 먼저 확인한 뒤(`CS0029`, `Exact<float>` → `Exact<int>`) 바로잡았다.
`__instance`는 모든 패치에서 `[HarmonyPatch(typeof(X), nameof(X.M))]`의 `X`와 같은 타입으로 선언돼 있고, `nameof`가 1.7 참조로 컴파일되므로 대상 멤버의 존재도 함께 확인된다.

## 접두/접미 패치 (20)

| 패치 | 대상 | 주입 인자 | 확인 | 판정 |
|---|---|---|---|---|
| AddITabToStockpileZones | `Zone_Stockpile.GetInspectTabs` | `__result: IEnumerable<InspectTabBase>`, `__instance` | 자동 | 컴파일 호환 |
| AddITabToLegacyStorages | `Thing.GetInspectTabs` | `__result: IEnumerable<InspectTabBase>`, `__instance` | 자동 | 컴파일 호환 |
| ImprovedConfigErrors | `ThingDef.ConfigErrors` | `ref __result: IEnumerable<string>`, `__instance` | 자동 | 컴파일 호환 |
| SaveGameCompatibility | `BackCompatibility.GetBackCompatibleType` | `baseType`, `providedClassName`, `node`, `ref __result: Type` | 자동(반환 타입, 인자 이름) | 컴파일 호환 |
| ReplaceLegacyStorageInspectString | `Building_Storage.GetInspectString` | `__instance`, `out __result: string` | 자동(타입) | 컴파일 호환. `out` 주입 허용 여부는 판단 불가 ① |
| HideStorageGizmos | `Building_Storage.GetGizmos` | `__result: IEnumerable<Gizmo>`, `__instance` | 자동 | 컴파일 호환 |
| PreventSelectionUnderMouse | `Selector.SelectableObjectsUnderMouse` | `__result: IEnumerable<object>` | 자동 | 컴파일 호환 |
| PreventSelectionInRect | `ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct` | `ref __result: IEnumerable<Thing>` | 자동 | 컴파일 호환 |
| ThingDefStatDrawEntries | `ThingDef.SpecialDisplayStats` | `__result: IEnumerable<StatDrawEntry>`, `__instance`, `req` | 자동 | 컴파일 호환 |
| AdjustThingTemperature | `Thing.AmbientTemperature` (getter) | `__instance`, `ref __result: float` | 자동 | 컴파일 호환 |
| AutomaticallyOpenTab | `SelectionDrawer.Notify_Selected` | `t: object` | 자동(인자 이름) | 컴파일 호환 |
| NotifyItemStackChanged | `ListerMergeables.Notify_ThingStackChanged` | `__instance`, `t: Thing` | 자동(인자 이름) | 컴파일 호환 |
| FixVanillaVegetarianFilter | `SpecialThingFilterWorker_Vegetarian.Matches` | `t: Thing` | 자동(인자 이름) | 컴파일 호환 |
| HideStoredThingLabels | `ThingWithComps.DrawGUIOverlay` | `__instance` | `nameof` 컴파일 | 컴파일 호환 |
| RemoveInvalidDefsOnStorageSettingsLoading | `ThingFilter.ExposeData` | `__instance` | `nameof` 컴파일 | 컴파일 호환 |
| UpdateInvalidHaulablesAndMergeables | `FilthMonitor.FilthMonitorTick` | 없음 | `nameof` 컴파일 | 컴파일 호환 |
| HideStoredThingsFromSectionLayerAndOverlayDrawer | `SectionLayer_ThingsGeneral.TakePrintFrom`, `OverlayDrawer.RenderForbiddenOverlay` | `t: Thing` | 자동(인자 이름) | 컴파일 호환 |
| StoreUtilityPatches.PreventStorageLookupFaster | `StoreUtility.TryFindBestBetterStoreCellForWorker` (문자열 지정) | `t: Thing`, `slotGroup: ISlotGroup` | 없음 | 판단 불가 ② |
| AdjustSelectionBracketPosition | `SelectionDrawerUtility.CalculateSelectionBracketPositionsWorld<object>` | `obj: object`, `ref worldPos: Vector3` | `nameof` 컴파일 | 판단 불가 ③ |
| InitializeGraphicsDefs (수동 `Harmony.Patch`) | `PlayDataLoader.ResetStaticDataPost` | 없음 | 대리자 변환 컴파일 | 컴파일 호환 |

## 트랜스파일러 (7)

`StoreUtilityPatches`(`NoStorageBlockersIn`), `EnablePackingOnMinify`, `CacheZoomAndMousePosition`, `StorageLimit`, `RegisteredAtThingGridEvent`, `DeregisteredAtThingGridEvent`, `ModCompatibility/SaveOurShip2`.

트랜스파일러는 게임 메서드의 IL을 찾아 바꾸므로 주입 인자 타입 검사와 무관하다. 1.7 게임 코드의 IL이 1.6과 같은 모양인지는 빌드로 알 수 없다. 판단 불가 ④.

## 그 밖의 파일 (6)

`Fishery/FishTranspiler.cs`, `Fishery/Reflection.cs`, `Fishery/FunctionPointers/*`, `OnStartup.cs`, `AdaptiveStorageFrameworkMod.cs`, `ModCompatibility/*`는 패치를 선언하지 않거나 위 표에 포함됐다. `OnStartup`은 타입별 `CreateClassProcessor(type).Patch()`를 쓰며, `Source/` 안에는 인자 없는 `PatchAll()`이 없다.

## 소스 없이 복사한 DLL (대조 대상 밖)

`1.7/Assemblies`의 `DefNameLink.dll`, `PostInheritanceOperation.dll`, `SaveGameCompatibility.dll`은 1.6 폴더에서 그대로 가져온 .NET Framework 4.8 빌드이며 Harmony 2.x 기준으로 만들어진 패치를 담고 있다(검토자 보고: `PatchAll` 호출과 `LoadedModManager`, `DirectXmlCrossRefLoader`, `BackCompatibility`, `ThingFilter` 대상 패치). 소스가 이 저장소에 없어 대조하지 못했다. 나머지 복사 DLL(`CopyOperation`, `GeneratorOperation`, `GeneratorOperationV2`, `PatchOperationSet`, `PatchOperationTryAdd`)은 이 모드의 `Patches/*.xml`이 쓰는 XML 패치 연산이다. 전부 판단 불가 ⑤.

## 수정한 패치

없음. 대조에서 불일치가 나오지 않았다.

## 판단 불가 목록 (게임에서 확인)

1. `out string __result` 접두 패치를 Harmony 3.0이 받아들이는지. 증상: 기존 방식 저장 건물의 정보 문자열이 원래대로 나옴, 로그에 `ReplaceLegacyStorageInspectString` 패치 오류.
2. `StoreUtility.TryFindBestBetterStoreCellForWorker`의 인자 이름(`t`, `slotGroup`)이 1.7에서도 같은지. 증상: 로그에 `PreventStorageLookupFaster` 패치 오류, 용량이 찬 선반에 물건을 계속 넣으려 함.
3. 제네릭 메서드의 `object` 인스턴스 패치가 .NET 10 런타임에서 모든 참조 타입 호출에 적용되는지. 증상: 선반 안 물건의 선택 테두리 위치가 어긋남.
4. 트랜스파일러 7개가 1.7 게임 코드에서 대상 IL을 찾는지. 증상: 로그에 "Exception applying patches for type" 오류.
5. 소스 없이 복사한 DLL 8종이 1.7에서 로드되고 그 안의 Harmony 2.x 패치가 받아들여지는지. 증상: 로드 중 XML 패치 오류, 로그에 `DefNameLink`·`PostInheritanceOperation`·`SaveGameCompatibility`·`CopyOperation`·`PatchOperationSet`·`PatchOperationTryAdd` 이름이 들어간 오류.

## Harmony 3.0 문서 확인 결과

2026-12-08에 Harmony 3.0의 주입 규칙 문서를 검색했으나 3.0 기준의 공식 설명을 찾지 못했다. 찾은 것은 HarmonyX 위키의 일반 규칙(`__instance`는 대상 메서드를 선언한 타입 또는 `object`)뿐이며, 이는 3.0의 규칙을 보증하지 않는다. 따라서 ①과 ③은 판단 불가로 남긴다.

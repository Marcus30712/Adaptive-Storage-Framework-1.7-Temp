// RimWorld 1.7 temporary fork: compile-time test, never part of the shipped DLL.
// Harmony 3.0 rejects patches whose __instance/__result types do not match the
// patched method. Each line below only compiles if the 1.7 game method still has
// exactly the return type the patch next to it expects, and a parameter of the
// expected name that accepts the patch's argument type. It does not prove that
// Harmony accepts the patch: declaring type, exact parameter types and overloads
// are not checked.
// Built by CI with ASF_SIGNATURE_CHECKS defined; see .github/workflows/build-1.7.yml.

#if V1_7 && ASF_SIGNATURE_CHECKS
using System.Xml;
using RimWorld;
using UnityEngine;

namespace AdaptiveStorage.HarmonyPatches;

file sealed class Exact<T>;

file static class Net10SignatureChecks
{
	private static Exact<T> Of<T>(T value) => null!;

	private static void ReturnTypes(Zone_Stockpile zone, ThingDef def, Building_Storage storage, Thing thing,
		Selector selector, StatRequest req)
	{
		// AddITabToStockpileZones, AddITabToLegacyStorages
		Exact<IEnumerable<InspectTabBase>> zoneTabs = Of(zone.GetInspectTabs());
		Exact<IEnumerable<InspectTabBase>> thingTabs = Of(thing.GetInspectTabs());
		// ImprovedConfigErrors
		Exact<IEnumerable<string>> configErrors = Of(def.ConfigErrors());
		// SaveGameCompatibility
		Exact<Type> backCompatibleType = Of(Verse.BackCompatibility.GetBackCompatibleType(baseType: typeof(Thing),
			providedClassName: "", node: (XmlNode)null!));
		// ReplaceLegacyStorageInspectString, HideStorageGizmos
		Exact<string> inspectString = Of(storage.GetInspectString());
		Exact<IEnumerable<Gizmo>> gizmos = Of(storage.GetGizmos());
		// PreventSelectionUnderMouse, PreventSelectionInRect
		Exact<IEnumerable<object>> underMouse = Of(selector.SelectableObjectsUnderMouse());
		Exact<IEnumerable<Thing>> inRect
			= Of(ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct(default(Rect)));
		// ThingDefStatDrawEntries
		Exact<IEnumerable<StatDrawEntry>> stats = Of(def.SpecialDisplayStats(req: req));
		// AdjustThingTemperature
		Exact<float> temperature = Of(thing.AmbientTemperature);
	}

	private static void ParameterNames(ListerMergeables mergeables, SpecialThingFilterWorker_Vegetarian vegetarian,
		SectionLayer_ThingsGeneral sectionLayer, OverlayDrawer overlayDrawer, Thing thing)
	{
		// HideStoredThingsFromSectionLayerAndOverlayDrawer
		sectionLayer.TakePrintFrom(t: thing);
		overlayDrawer.RenderForbiddenOverlay(t: thing);
		// AutomaticallyOpenTab, NotifyItemStackChanged, FixVanillaVegetarianFilter
		SelectionDrawer.Notify_Selected(t: (object)thing);
		mergeables.Notify_ThingStackChanged(t: thing);
		_ = vegetarian.Matches(t: thing);
	}
}
#endif

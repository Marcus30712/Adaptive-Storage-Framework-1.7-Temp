#!/usr/bin/env bash
# Checks that the RimWorld 1.7 layout of this temporary fork is complete
# and that the 1.4-1.6 folders are untouched. Run from the repository root.
set -u
BASE_COMMIT=31ee88b
fail=0
report() { echo "FAIL: $1"; fail=1; }

for dll in 0MultiplayerAPI 1ITransformable AdaptiveStorageFramework CopyOperation \
	DefNameLink GeneratorOperation GeneratorOperationV2 PatchOperationSet \
	PatchOperationTryAdd PostInheritanceOperation SaveGameCompatibility; do
	[ -f "1.7/Assemblies/$dll.dll" ] || report "1.7/Assemblies/$dll.dll is missing"
done

versions=$(tr -d '\r\n\t ' < About/About.xml | sed -n 's:.*<supportedVersions>\(.*\)</supportedVersions>.*:\1:p')
for v in 1.4 1.5 1.6 1.7; do
	case "$versions" in
		*"<li>$v</li>"*) ;;
		*) report "About.xml supportedVersions lacks $v" ;;
	esac
done

grep -q '<packageId>adaptive.storage.framework</packageId>' About/About.xml \
	|| report "About.xml packageId is not adaptive.storage.framework"

if git cat-file -e "$BASE_COMMIT^{commit}" 2>/dev/null; then
	git diff --quiet "$BASE_COMMIT" -- 1.4 1.5 1.6 \
		|| report "1.4/1.5/1.6 differ from upstream commit $BASE_COMMIT"
else
	echo "SKIP: base commit not fetched"
fi

[ "$fail" -eq 0 ] && echo "OK"
exit "$fail"

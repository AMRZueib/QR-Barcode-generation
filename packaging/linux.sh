#!/usr/bin/env bash
set -euo pipefail
version=${1:?version}
binary=${2:?path to published QrTool.Avalonia}
dest=${3:?output directory}
[[ "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]
[[ $(uname -m) == x86_64 ]]
mkdir -p "$dest"
dest=$(realpath "$dest")
work=$(mktemp -d)
trap 'rm -rf -- "$work"' EXIT
root="$work/root"
here=$(cd "$(dirname "$0")" && pwd)
install -Dm755 "$binary" "$root/usr/bin/qrtool"
install -Dm644 "$here/qrtool.desktop" "$root/usr/share/applications/qrtool.desktop"
desktop-file-validate "$root/usr/share/applications/qrtool.desktop"
install -Dm644 "$here/../LICENSE" "$root/usr/share/doc/qrtool/copyright"
# Extract the existing PNG entry from the application icon without resampling.
python3 - "$here/../src/QrTool.Avalonia/Assets/QRlogo.ico" "$root" <<'PY'
from pathlib import Path
import struct, sys
ico = Path(sys.argv[1]).read_bytes()
size, offset = struct.unpack_from('<II', ico, 14)
png = ico[offset:offset+size]
assert png.startswith(b'\x89PNG\r\n\x1a\n') and struct.unpack_from('>II', png, 16) == (512, 512)
icon = Path(sys.argv[2]) / 'usr/share/icons/hicolor/512x512/apps/qrtool.png'
icon.parent.mkdir(parents=True)
icon.write_bytes(png)
PY

mkdir "$root/DEBIAN"
cat > "$root/DEBIAN/control" <<EOF
Package: qrtool
Version: $version
Section: utils
Priority: optional
Architecture: amd64
Maintainer: AMRZueib <123776613+AMRZueib@users.noreply.github.com>
Homepage: https://github.com/AMRZueib/QR-Barcode-generation
Installed-Size: $(du -sk "$root/usr" | cut -f1)
Depends: libc6 (>= 2.31), libstdc++6, zlib1g, libfontconfig1, libfreetype6, libx11-6, libxext6, libxrandr2, libxi6, libxcursor1, libice6, libsm6, libicu78 | libicu76 | libicu74 | libicu72 | libicu70 | libicu-dev, libssl3t64 | libssl3
Description: Offline QR code generator and reader
 Create QR codes and decode images in English or Arabic.
 Includes the .NET runtime.
EOF
deb="$dest/qrtool_${version}_amd64.deb"
dpkg-deb --root-owner-group -Zgzip -z6 --build "$root" "$deb"
rpmbuild -bb --quiet --define "_topdir $work/rpm" --define "_sourcedir $root" \
  --define "app_version $version" "$here/qrtool.spec"
rpmfile="qrtool-$version-1.x86_64.rpm"
cp "$work/rpm/RPMS/x86_64/$rpmfile" "$dest/"

dpkg-deb -x "$deb" "$work/deb"
mkdir "$work/unrpm"
(cd "$work/unrpm" && rpm2cpio "$dest/$rpmfile" | cpio -idm --quiet)
for pkg in deb unrpm; do
  cmp "$binary" "$work/$pkg/usr/bin/qrtool"
  "$work/$pkg/usr/bin/qrtool" --smoke "$work/$pkg/check"
  cat "$work/$pkg/check/spike-ok.txt"
done

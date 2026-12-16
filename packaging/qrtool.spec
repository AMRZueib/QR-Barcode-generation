# Stripping a .NET single-file host destroys its embedded application.
%global __os_install_post %{nil}
%global debug_package %{nil}
%global _build_id_links none
Name: qrtool
Version: %{app_version}
Release: 1
Summary: Offline QR code generator and reader
License: MIT
URL: https://github.com/AMRZueib/QR-Barcode-generation
ExclusiveArch: x86_64
Requires: fontconfig, freetype, libX11, libXext, libXrandr, libXi, libXcursor, libICE, libSM, libicu, openssl-libs, zlib, libstdc++

%description
Desktop QR generator and image reader with Arabic and English interfaces.
Includes the .NET runtime.

%install
mkdir -p "%{buildroot}"
cp -a "%{_sourcedir}/usr" "%{buildroot}/"

%files
/usr/bin/qrtool
/usr/share/applications/qrtool.desktop
/usr/share/icons/hicolor/512x512/apps/qrtool.png
%license /usr/share/doc/qrtool/copyright

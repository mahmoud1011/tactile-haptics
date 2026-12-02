#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/../.."
sdk="$(xcrun --sdk iphoneos --show-sdk-path)"
# Compile an arm64 object. This is not Unity/Xcode linkage or device validation.
mkdir -p artifacts
xcrun --sdk iphoneos clang++ -isysroot "$sdk" -target arm64-apple-ios13.0 \
  -fobjc-arc -fmodules -Wall -Wextra -Werror -c \
  Packages/com.tactilefoundry.haptics/Runtime/Plugins/iOS/TactileHaptics.mm -o artifacts/TactileHaptics.o
echo "iOS UIKit bridge compiled; Unity linkage and device behavior remain unverified."

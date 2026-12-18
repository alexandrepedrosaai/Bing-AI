#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
if [ "$(uname -m)" != 'aarch64' ]; then echo 'Requires native AArch64 WSL/Linux or qemu-user configured for execution' >&2; exit 2; fi
cc -Wall -Wextra -Werror native/aarch64/accumulate.S native/aarch64/test.c -o /tmp/zenith-arm64-test
/tmp/zenith-arm64-test
(cd go && GOARCH=arm64 go test ./...)

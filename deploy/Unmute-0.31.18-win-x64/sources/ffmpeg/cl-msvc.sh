#!/usr/bin/env bash
# SPDX-License-Identifier: LGPL-2.1-or-later
# MSVC installations without English resources ignore VSLANG=1033. FFmpeg's
# compiler detection requires an English Microsoft banner. Only version/banner
# probes are normalized; every compilation/preprocessing argument is forwarded.
if [[ $# -eq 0 || ( $# -eq 1 && "$1" == '-nologo-' ) ]]; then
    version="$(cl.exe 2>&1 | grep -Eo '[0-9]+\.[0-9]+\.[0-9]+' | head -n 1)"
    [[ -n "$version" ]] || exit 1
    printf 'Microsoft (R) C/C++ Optimizing Compiler Version %s for x64\n' "$version"
    exit 0
fi
exec cl.exe "$@"

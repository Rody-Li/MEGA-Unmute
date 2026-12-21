#!/usr/bin/env bash
# SPDX-License-Identifier: LGPL-2.1-or-later
set -euo pipefail
export PATH="$(dirname "$(command -v cl.exe)"):/c/UnmuteBuild/ffmpeg-tools-030014/usr/bin:/usr/bin:$PATH"
export SOURCE_DATE_EPOCH=1789698612
mkdir -p '/c/UnmuteBuild/ffmpeg-9.0.2-030014/source' '/c/UnmuteBuild/ffmpeg-9.0.2-030014/work'
chmod +x '/c/UnmuteBuild/ffmpeg-9.0.2-030014/cl-msvc.sh'
cd '/c/UnmuteBuild/ffmpeg-9.0.2-030014/work'
printf 'Compiler: '; cl.exe 2>&1 | head -n 1 || true
printf 'Make: '; make --version | head -n 1
if [[ "${MEETING_AUDIO_FINALIZE_ONLY:-no}" != yes ]]; then
    tar -xJf '/c/UnmuteBuild/ffmpeg-9.0.2-030014/downloads/ffmpeg-9.0.2.tar.xz' -C '/c/UnmuteBuild/ffmpeg-9.0.2-030014/source'
    '/c/UnmuteBuild/ffmpeg-9.0.2-030014/source/ffmpeg-9.0.2/configure' '--toolchain=msvc' '--cc=/c/UnmuteBuild/ffmpeg-9.0.2-030014/cl-msvc.sh' '--cxx=/c/UnmuteBuild/ffmpeg-9.0.2-030014/cl-msvc.sh' '--arch=x86_64' '--target-os=win64' '--disable-autodetect' '--disable-gpl' '--disable-version3' '--disable-nonfree' '--enable-small' '--disable-debug' '--disable-x86asm' '--disable-doc' '--disable-ffplay' '--disable-ffprobe' '--disable-shared' '--enable-static' '--disable-avdevice' '--disable-swscale' '--disable-network' '--disable-hwaccels' '--disable-devices' '--disable-encoders' '--enable-encoder=pcm_s16le' '--disable-muxers' '--enable-muxer=wav' '--disable-protocols' '--enable-protocol=file' '--disable-filters' '--enable-filter=aresample,aformat,anull' '--disable-bzlib' '--disable-iconv' '--disable-lzma' '--disable-schannel' '--disable-sdl2' '--disable-zlib' '--disable-amf' '--disable-cuda-llvm' '--disable-cuvid' '--disable-d3d11va' '--disable-d3d12va' '--disable-dxva2' '--disable-ffnvcodec' '--disable-nvdec' '--disable-nvenc' '--disable-mediafoundation' '--disable-vaapi' '--disable-vdpau' '--disable-vulkan' '--extra-cflags=-MT -Brepro' '--extra-ldflags=-Brepro'
    make -r -j6 ffmpeg.exe
fi
dumpbin.exe -dependents ffmpeg.exe > '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/imports.txt'
cp ffmpeg.exe '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/ffmpeg.exe'
'/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/ffmpeg.exe' -version > '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/version.txt'
'/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/ffmpeg.exe' -L > '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/license.txt' 2>&1
'/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/ffmpeg.exe' -decoders > '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/decoders.txt' 2>&1
'/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/ffmpeg.exe' -encoders > '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/encoders.txt' 2>&1
'/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/ffmpeg.exe' -protocols > '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/protocols.txt' 2>&1
'/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/ffmpeg.exe' -demuxers > '/c/UnmuteBuild/ffmpeg-9.0.2-030014/output/demuxers.txt' 2>&1

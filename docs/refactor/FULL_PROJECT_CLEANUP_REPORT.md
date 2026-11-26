# FULL PROJECT CLEANUP REPORT — 14/11/2026

## A. Tổng quan và trạng thái an toàn

Đợt này audit toàn dự án, chưa xóa file. Đã tạo nhánh `codex/full-project-cleanup-audit` từ `af13fbf` và giữ nguyên working tree. Có sửa Scene GamePlay/TMP, di chuyển sprite, xóa 10 bản trùng ở nhiệm vụ trước và thư mục SkyIsland chưa commit. HEAD chưa chứa đầy đủ trạng thái hiện tại để rollback. Theo BƯỚC 2 của task, dừng mọi thao tác xóa mới; không tự commit/stash/reset/clean.

Unity đang Play khi bắt đầu; không điều khiển hoặc dừng phiên của người dùng. Lần đọc cuối Editor ở MainMenu/Edit Mode, do trạng thái Editor thay đổi ngoài audit. Không lưu Scene.

Snapshot toàn workspace: **99493 file, 5315 thư mục, 15895.78 MiB** (có tính .git/cache/build). Số liệu được quét trong khi Unity mở nên cache/log có thể biến động. Sau đợt này xóa 0 file/0 byte; chỉ thêm báo cáo, không tuyên bố dung lượng vật lý giảm. Không tính các lần xóa trước là thành quả của đợt này.

| Thư mục | File | Thư mục con | Dung lượng | Nhận định |
|---|---:|---:|---:|---|
| `Library` | 94044 | 4649 | 13810.40 MiB | Cache tái tạo, chỉ xem xét khi Editor đóng; reimport/rebuild tốn thời gian |
| `Builds` | 1210 | 55 | 1239.45 MiB | Bản build/debug, cần xác nhận bản còn dùng và symbol phát hành |
| `.git` | 2259 | 280 | 512.20 MiB | Giữ; lịch sử phục hồi |
| `Captures` | 177 | 29 | 173.20 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `Assets` | 1477 | 121 | 139.83 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `.utmp` | 99 | 47 | 7.77 MiB | Cache tái tạo, chỉ xem xét khi Editor đóng; reimport/rebuild tốn thời gian |
| `(root)` | 19 | 20 | 3.82 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `docs` | 15 | 1 | 3.03 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `Temp` | 45 | 95 | 1.34 MiB | Cache tái tạo, chỉ xem xét khi Editor đóng; reimport/rebuild tốn thời gian |
| `.vs` | 13 | 5 | 1.29 MiB | Cache tái tạo, chỉ xem xét khi Editor đóng; reimport/rebuild tốn thời gian |
| `Logs` | 11 | 0 | 1.12 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `ShapeLibraryBackup_20261104` | 49 | 1 | 0.82 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `EditModeSyncBackup_20261108` | 3 | 0 | 0.36 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `MainMenuBackup_20261108` | 13 | 1 | 0.35 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `GameplayReferenceBackup_20261108` | 4 | 0 | 0.31 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `GameplayRedesignBackup_20261108` | 1 | 0 | 0.28 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `UserSettings` | 13 | 7 | 0.12 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `ProjectSettings` | 28 | 2 | 0.06 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `Packages` | 2 | 0 | 0.02 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `RecoveryBackup_20261101` | 8 | 2 | 0.01 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |
| `.vscode` | 3 | 0 | 0.00 MiB | Giữ nguồn/cấu hình hoặc dữ liệu phát triển; không suy đoán dư thừa |

### File lớn ≥10 MiB

- `Library/Bee/artifacts/Android/d8kzr/libil2cpp.so`: 598.85 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/build/arm64-v8a/libil2cpp.dbg.so`: 598.85 MiB
- `Library/Bee/artifacts/objcopy_5lmi/libil2cpp.dbg.so`: 598.85 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/build/armeabi-v7a/libil2cpp.dbg.so`: 477.34 MiB
- `Library/Bee/artifacts/Android/iz17e/libil2cpp.so`: 477.34 MiB
- `Library/Bee/artifacts/objcopy_b9ry/libil2cpp.dbg.so`: 477.34 MiB
- `Library/ArtifactDB`: 256.00 MiB
- `Library/Search/98957a664bd18c47a3e41b2a0189ef53.SearchIndexArtifactImporter.196609.b.index`: 212.52 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/libburst-llvm-21.dylib`: 137.67 MiB
- `Builds/AdMobTest/SkyBlockPuzzle-AdMobTest.apk`: 110.09 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/outputs/apk/debug/launcher-debug.apk`: 110.09 MiB
- `Library/PackageCache/com.unity.ai.assistant@8d1e3e89e3a7/RelayApp~/relay_win.exe`: 96.07 MiB
- `Library/PackageCache/com.unity.ai.assistant@8d1e3e89e3a7/RelayApp~/relay_linux`: 92.47 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostmac/dsymutil`: 81.84 MiB
- `Builds/GameOverReview/UnityPlayer.dll`: 80.48 MiB
- `Builds/UIReview/UnityPlayer.dll`: 80.48 MiB
- `Library/PackageCache/com.unity.ai.assistant@8d1e3e89e3a7/RelayApp~/gateway/codex-acp-darwin-x64`: 72.30 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/libburst-llvm-21.so`: 71.90 MiB
- `Library/PackageCache/com.unity.ai.assistant@8d1e3e89e3a7/RelayApp~/gateway/codex-acp.exe`: 71.83 MiB
- `Library/PackageCache/com.unity.ai.assistant@8d1e3e89e3a7/RelayApp~/gateway/codex-acp-darwin-arm64`: 68.36 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/arm64-v8a/libil2cpp.so`: 65.24 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/stripped_native_libs/debug/stripDebugDebugSymbols/out/lib/arm64-v8a/libil2cpp.so`: 65.24 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/library_jni/debug/copyDebugJniLibsProjectOnly/jni/arm64-v8a/libil2cpp.so`: 65.24 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_jni_libs/debug/mergeDebugJniLibFolders/out/arm64-v8a/libil2cpp.so`: 65.24 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/arm64-v8a/libil2cpp.so`: 65.24 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/src/main/jniLibs/arm64-v8a/libil2cpp.so`: 65.24 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/build/arm64-v8a/libil2cpp.so`: 65.24 MiB
- `Library/Bee/artifacts/objcopy_5lmi/libil2cpp.so`: 65.24 MiB
- `Library/Bee/artifacts/objcopy_5lmi/stripped/libil2cpp.so`: 65.24 MiB
- `.git/objects/1b/978d242f4ec40baaee220aceb994523e6d8329`: 63.62 MiB
- `.git/objects/8a/084cfb61052178420ab32f5eb73d1c1e75be60`: 61.09 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/burst-llvm-21.dll`: 60.56 MiB
- `.git/objects/61/7b559128c80c20993d45268ce89eb6386a6e47`: 59.28 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/burst-llvm-21-arm64.dll`: 57.05 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/symbols/arm64-v8a/libil2cpp.so`: 55.49 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/build/arm64-v8a/libil2cpp.sym.so`: 55.49 MiB
- `Library/Bee/artifacts/objcopy_5lmi/libil2cpp.sym.so`: 55.49 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/armeabi-v7a/libil2cpp.so`: 52.60 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/stripped_native_libs/debug/stripDebugDebugSymbols/out/lib/armeabi-v7a/libil2cpp.so`: 52.60 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/library_jni/debug/copyDebugJniLibsProjectOnly/jni/armeabi-v7a/libil2cpp.so`: 52.60 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_jni_libs/debug/mergeDebugJniLibFolders/out/armeabi-v7a/libil2cpp.so`: 52.60 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/armeabi-v7a/libil2cpp.so`: 52.60 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/src/main/jniLibs/armeabi-v7a/libil2cpp.so`: 52.60 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/build/armeabi-v7a/libil2cpp.so`: 52.60 MiB
- `Library/Bee/artifacts/objcopy_b9ry/libil2cpp.so`: 52.60 MiB
- `Library/Bee/artifacts/objcopy_b9ry/stripped/libil2cpp.so`: 52.60 MiB
- `Library/Bee/artifacts/Android/d8kzr/wtl4x6mwwlkt.o`: 51.81 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/symbols/armeabi-v7a/libil2cpp.so`: 49.33 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/build/armeabi-v7a/libil2cpp.sym.so`: 49.33 MiB
- `Library/Bee/artifacts/objcopy_b9ry/libil2cpp.sym.so`: 49.33 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostlin/dsymutil`: 43.71 MiB
- `Library/Bee/1300b0aE.dag`: 41.28 MiB
- `Library/Bee/1900b0aE.dag`: 41.25 MiB
- `Library/Bee/artifacts/Android/87lik/il2cpp.a`: 39.46 MiB
- `Library/Bee/artifacts/Android/iz17e/wtl4x6mwwlkt.o`: 38.70 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/burst-llvm-B4B9E3881B00232E_21.dll`: 38.50 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/burst-llvm-B4B9E3881B00232E_20.dll`: 38.18 MiB
- `Library/Bee/artifacts/Android/libunity/arm64-v8a/unstripped/libunity.so`: 37.12 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/burst-llvm-B4B9E3881B00232E_19.dll`: 36.42 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/arm64-v8a/libunity.so`: 36.19 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/stripped_native_libs/debug/stripDebugDebugSymbols/out/lib/arm64-v8a/libunity.so`: 36.19 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/library_jni/debug/copyDebugJniLibsProjectOnly/jni/arm64-v8a/libunity.so`: 36.19 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_jni_libs/debug/mergeDebugJniLibFolders/out/arm64-v8a/libunity.so`: 36.19 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/arm64-v8a/libunity.so`: 36.19 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/src/main/jniLibs/arm64-v8a/libunity.so`: 36.19 MiB
- `Library/Bee/artifacts/Android/libunity/arm64-v8a/stripped/libunity.so`: 36.19 MiB
- `Library/PlayerDataCache/Android/Data/sharedassets1.assets`: 34.87 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/burst-llvm-43FFF67504C1B77C_18.dll`: 32.19 MiB
- `Library/SourceAssetDB`: 32.00 MiB
- `Library/Bee/1900b0aE.dag.json`: 31.43 MiB
- `Library/Bee/1300b0aE.dag.json`: 31.40 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostwin/dsymutil.exe`: 31.24 MiB
- `Library/Bee/artifacts/Android/libunity/armeabi-v7a/unstripped/libunity.so`: 30.62 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostwin-arm64/dsymutil.exe`: 30.42 MiB
- `Library/Bee/artifacts/Android/x6ly2/il2cpp.a`: 30.01 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/armeabi-v7a/libunity.so`: 29.76 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/stripped_native_libs/debug/stripDebugDebugSymbols/out/lib/armeabi-v7a/libunity.so`: 29.76 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/library_jni/debug/copyDebugJniLibsProjectOnly/jni/armeabi-v7a/libunity.so`: 29.76 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_jni_libs/debug/mergeDebugJniLibFolders/out/armeabi-v7a/libunity.so`: 29.76 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/merged_native_libs/debug/mergeDebugNativeLibs/out/lib/armeabi-v7a/libunity.so`: 29.76 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/src/main/jniLibs/armeabi-v7a/libunity.so`: 29.76 MiB
- `Library/Bee/artifacts/Android/libunity/armeabi-v7a/stripped/libunity.so`: 29.76 MiB
- `Builds/AdMobTest/SkyBlockPuzzle-AdMobTest_BackUpThisFolder_ButDontShipItWithYourGame/il2cppOutput/Il2CppGenericMethodPointerTable.c`: 26.95 MiB
- `Library/Bee/Android/Prj/IL2CPP/Il2CppBackup/il2cppOutput/Il2CppGenericMethodPointerTable.c`: 26.95 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/cpp/Il2CppGenericMethodPointerTable.c`: 26.95 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostmac/llvm-lipo`: 26.58 MiB
- `Library/PackageCache/com.unity.ai.assistant@8d1e3e89e3a7/RelayApp~/relay_mac_x64`: 25.98 MiB
- `Library/PackageCache/com.unity.ai.assistant@8d1e3e89e3a7/RelayApp~/relay_mac_arm64`: 23.54 MiB
- `Library/PackageCache/com.unity.dt.app-ui@8ac7e730dd5d/Runtime/Core/Platform/Windows/Plugins/arm64/AppUINativePlugin.pdb`: 22.96 MiB
- `Builds/AdMobTest/SkyBlockPuzzle-AdMobTest_BackUpThisFolder_ButDontShipItWithYourGame/il2cppOutput/Il2CppInvokerTable.cpp`: 21.36 MiB
- `Library/Bee/Android/Prj/IL2CPP/Il2CppBackup/il2cppOutput/Il2CppInvokerTable.cpp`: 21.36 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/cpp/Il2CppInvokerTable.cpp`: 21.36 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/launcher/build/intermediates/assets/debug/mergeDebugAssets/bin/Data/a612f75a6b65ab441a0d8045fbfe42f1`: 19.60 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/build/intermediates/assets/debug/mergeDebugAssets/bin/Data/a612f75a6b65ab441a0d8045fbfe42f1`: 19.60 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/src/main/assets/bin/Data/a612f75a6b65ab441a0d8045fbfe42f1`: 19.60 MiB
- `Library/PlayerDataCache/Android/Data/a612f75a6b65ab441a0d8045fbfe42f1`: 19.60 MiB
- `Library/PackageCache/com.unity.dt.app-ui@8ac7e730dd5d/Runtime/Core/Platform/Windows/Plugins/x64/AppUINativePlugin.pdb`: 18.75 MiB
- `Library/Bee/artifacts/Android/d8kzr/smtyywmjzd55.o`: 18.00 MiB
- `Library/Bee/artifacts/Android/d8kzr/bjopg7ovglu3.o`: 17.41 MiB
- `.git/objects/dd/ffde34e8f6b698e03cdef13cc0daf49ecb532f`: 16.83 MiB
- `Library/Artifacts/bf/bfeb54f12318f7c2cf4eac0fba562559`: 16.05 MiB
- `Builds/GameOverReview/BlockBlast_Data/sharedassets0.assets.resS`: 14.67 MiB
- `Builds/UIReview/BlockBlast_Data/sharedassets0.assets.resS`: 14.67 MiB
- `Library/PlayerDataCache/Win642/Data/sharedassets0.assets.resS`: 14.67 MiB
- `Library/Bee/buildreport.json`: 14.65 MiB
- `Library/Bee/artifacts/Android/iz17e/bjopg7ovglu3.o`: 14.21 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostlin/llvm-lipo`: 14.00 MiB
- `Library/PackageCache/com.unity.shadergraph@30c2e3926b79/Samples~/Terrain/Textures/ground_rockgrass_fellsdirty/ground_rockgrass_fellsdirty_CS.png`: 13.63 MiB
- `Builds/GameOverReview/DirectML.dll`: 13.37 MiB
- `Builds/UIReview/DirectML.dll`: 13.37 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostwin/llvm-lipo.exe`: 12.92 MiB
- `Library/Bee/artifacts/Android/d8kzr/0v9y6lfpocdo.o`: 12.70 MiB
- `Library/PackageCache/com.unity.burst@2f3d916873ea/.Runtime/hostwin-arm64/llvm-lipo.exe`: 12.66 MiB
- `Builds/AdMobTest/SkyBlockPuzzle-AdMobTest_BackUpThisFolder_ButDontShipItWithYourGame/il2cppOutput/Il2CppTypeDefinitions.c`: 12.64 MiB
- `Library/Bee/Android/Prj/IL2CPP/Il2CppBackup/il2cppOutput/Il2CppTypeDefinitions.c`: 12.64 MiB
- `Library/Bee/artifacts/Android/il2cppOutput/cpp/Il2CppTypeDefinitions.c`: 12.64 MiB
- `Library/Bee/1300b0aE.dag.payloads`: 12.50 MiB
- `Library/Bee/1900b0aE.dag.payloads`: 12.44 MiB
- `Library/BurstCache/JIT/Hashes/1352b19bc91ac7d0697183b5fea907c0.bhc`: 12.16 MiB
- `Library/PackageCache/com.unity.shadergraph@30c2e3926b79/Samples~/Terrain/Textures/dry_soil/dry_soil_NOH.png`: 12.03 MiB
- `Library/Bee/artifacts/Android/d8kzr/zvbktza6223s.o`: 11.90 MiB
- `Library/Bee/artifacts/Android/iz17e/smtyywmjzd55.o`: 11.85 MiB
- `Library/Artifacts/4a/4a358dcf90dbba4dfa48194dac9ff2cd`: 11.84 MiB
- `Library/Bee/artifacts/Android/libunity/arm64-v8a/libunity.dbg.so`: 11.28 MiB
- `Library/Bee/artifacts/Android/libunity/armeabi-v7a/libunity.dbg.so`: 11.03 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/symbols/armeabi-v7a/libunity.so`: 11.02 MiB
- `Library/Bee/artifacts/Android/libunity/armeabi-v7a/libunity.sym.so`: 11.02 MiB
- `Library/Bee/Android/Prj/IL2CPP/Gradle/unityLibrary/symbols/arm64-v8a/libunity.so`: 10.97 MiB
- `Library/Bee/artifacts/Android/libunity/arm64-v8a/libunity.sym.so`: 10.97 MiB
- `Library/PackageCache/com.unity.shadergraph@30c2e3926b79/Samples~/Common/Textures/MipChecker.dds`: 10.67 MiB
- `Library/PackageCache/com.unity.shadergraph@30c2e3926b79/Samples~/Common/Textures/cobblestones_n.png`: 10.37 MiB
- `Library/Bee/buildreport.json_2.traceevents`: 10.31 MiB
- `Library/Bee/1900b0aPDevDbg.dag`: 10.26 MiB
- `Library/Bee/1300b0aPDevDbg.dag`: 10.18 MiB

### Loại file (ngoài .git)

(none): 28203, .meta: 21566, .bin: 11177, .cs: 10913, .png: 5096, .dll: 1973, .md: 1577, .o: 1410, .pdb: 1393, .cpp: 1318, .gbc: 1165, .rsp: 998, .obj: 990, .mvfrm: 947, .txt: 783, .bc: 658, .json: 464, .bhc: 454, .uxml: 441, .uss: 438, .hlsl: 422, .rsp2: 340, .shadergraph: 334, .shadersubgraph: 306, .asset: 274, .mat: 267, .asmdef: 241, .prefab: 241, .c: 239, .jar: 229, .info: 223, .shader: 220, .xml: 181, .flat: 114, .so: 105, .unity: 104, .fbx: 94, .compute: 87, .device: 82, .template: 57, .api: 42, .svg: 38, .modulecompilationtrigger: 36, .exr: 36, .psd: 36, .cache: 25, .config: 22, .wav: 22, .gradle: 21, .lighting: 21, .h: 20, .ttf: 19, .properties: 18, .exe: 18, .tss: 18, .anim: 17, .mp3: 17, .controller: 15, .traceevents: 15, .gif: 15, .log: 13, .yml: 13, .terrainlayer: 13, .tt: 13, .cmake: 12, .cginc: 12, .assets: 12, .split0: 12, .split1: 12, .split2: 12, .split3: 12, .split4: 12, .inputactions: 11, .dex: 11, .dat: 10, .class: 10, .ress: 9, .dag: 9, .outputdata: 9, .payloads: 9, .dag_derived: 9, .dag_fsmtime: 9, .a: 9, .editorconfig: 9, .urtshader: 9, .tga: 9, .apiupaterconfigs: 8, .split5: 8, .jpg: 8, .afphoto: 8, .map: 7, .targets: 7, .bytes: 7, .onnx: 7, .ai: 7, .csproj: 6, .aspx: 6, .browser: 6, .bat: 6, .java: 6, .dylib: 6, .props: 6, .vsidx: 5, .webm: 5, .pref: 5, .ninja: 4, .db: 4, .lock: 4, .split10: 4, .split11: 4, .split12: 4, .split13: 4, .split14: 4, .split15: 4, .split16: 4, .split17: 4, .split18: 4, .split19: 4, .split20: 4, .split21: 4, .split22: 4, .split23: 4, .split24: 4, .split25: 4, .split26: 4, .split27: 4, .split28: 4, .split29: 4, .split30: 4, .split31: 4, .split32: 4, .split33: 4, .split34: 4, .split6: 4, .split7: 4, .split8: 4, .split9: 4, .docx: 4, .defines: 4, .plist: 3, .cm: 3, .lib: 3, .asmref: 3, .sdxml: 3, .scenetemplate: 3, .playable: 3, .index: 3, .check_cache: 2, .v2: 2, .aar: 2, .xib: 2, .apk: 2, .ini: 2, .pid: 2, .build_fingerprint: 2, .hash: 2, .mm: 2, .rendertexture: 2, .code-workspace: 2, .mp4: 2, .unitypackage: 2, .yaml: 2, .index-lock: 2, .st: 2, .dwlt: 2, .slnx: 1, .wlt: 1, .spriteatlas: 1, .jpeg: 1, .diff: 1, .prefs: 1, .buildreport: 1, .catalog: 1, .graph: 1, .digestcache: 1, .scancache: 1, .state: 1, .probe: 1, .html: 1, .ap_: 1, .globals: 1, .overlay: 1, .proto3: 1, .fbs: 1, .sln: 1, .sentis: 1, .doc: 1, .shadervariants: 1, .tlh: 1, .dict: 1, .questionnaire: 1, .recommendations: 1, .otf: 1, .sgsubgraphdb: 1, .dds: 1, .po: 1, .signal: 1, .release: 1, .g: 1, .md5: 1, .jsonl: 1, .patch: 1, .backup: 1, .settings: 1

## B. File đã xóa

**Không có.** 0 byte ổ đĩa được giải phóng trong task này. 10 ảnh *_Normal và 6 file di chuyển là thay đổi đã có trước, không xóa lại. Không xóa cache/log khi chưa có checkpoint an toàn theo yêu cầu task.

## C. Tài nguyên cần giữ

- Toàn bộ 5 thư mục SkyIslandSetting/MainMenu/Loading/Gameplay/Gameover và SkyIsland; không thay đổi nội dung/meta/importer.
- Scene build MainMenu/GamePlay, prefab runtime, ShapeData, UITheme, Board/Tray, AudioManager, AdsManager, Save/PlayerPrefs và tài nguyên dependency.
- Assets/_Project/Tests/Editor: BlockBlastRegressionTests (placement/preview/clear/score), BubblePopTests (sprite/pool/snapshot), GameOverTests, GameplayUITests; .asmdef NUnit và các Editor harness được gọi bằng reflection. Không coi ít reference tĩnh là không dùng.
- OfflineAdsChecks, LineClearChecks, DifficultyPlayChecks, AudioIntegrationChecks và các menu test phục vụ regression; giữ để kiểm tra sau mỗi thay đổi.
- Packages/manifest.json, packages-lock.json, ProjectSettings, EDM4U, GoogleMobileAds, Android libraries, signing information. Không đọc/in log nội dung khóa ký.

## D. Thành phần test/demo/backup và ứng viên cần xác minh

Tên file chỉ dùng để chọn audit, không phải căn cứ xóa. Reference bên dưới là GetDependencies hiện tại; thiếu inbound vẫn cần kiểm tra menu/reflection/loader/build và nhu cầu phát triển.

- `Assets/Settings/SampleSceneProfile.asset` (UnityEngine.Rendering.VolumeProfile): inbound Assets/Settings/PC_RPAsset.asset; Assets/Settings/Mobile_RPAsset.asset; Assets/_Project/Environment/Backups/GamePlay_BeforeTask01.unity; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Tests/Editor/GameplayUITests.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/DifficultyChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Editor/DifficultyPlayChecks.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/RewardedReplayChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/AdMobChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Editor/OfflineAdsChecks.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/GameOverChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Tests/Editor/GameOverTests.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/Scenes/TestQC.unity` (UnityEditor.SceneAsset): inbound chưa thấy; code/token Assets/_Project/Scripts/AdManager/AdsManager.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/DifficultyPlayChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/ScoringChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Editor/BlockBlastRegressionChecks.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/BubblePopRegressionChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Tests/Editor/BubblePopTests.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Tests/Editor/GameOverTests.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/AudioIntegrationChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Tests/Editor/BlockBlast.Editor.Tests.asmdef` (UnityEditorInternal.AssemblyDefinitionAsset): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/SettingsNavigationChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/BlockBlastRegressionChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Editor/DifficultyChecks.cs; Assets/_Project/Tests/Editor/BlockBlastRegressionTests.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/UIRegressionChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Tests/Editor/GameplayUITests.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/DragonMascotChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/IslandEnvironmentChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/ComboEnvironmentChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/ShapeLibraryPlayChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayEditModeChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/_Assets/SkyIslandGameplay/Editor/GameplayReferenceChecks.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/AdMobLifecycleChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/LineClearChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Tests/Editor/BlockBlastRegressionTests.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/_Assets/SkyIslandGameplay/Editor/TrayFeedbackChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/BlockInteractionChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Environment/Backups/GamePlay_BeforeTask01.unity` (UnityEditor.SceneAsset): inbound chưa thấy; code/token Assets/_Project/Editor/DifficultyInstaller.cs; Assets/_Project/Editor/ShapeLibraryRebuild.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Editor/OfflineAdsChecks.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token Assets/_Project/Editor/RewardedReplayChecks.cs; Assets/_Project/Editor/SettingsNavigationChecks.cs. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Environment/Backups/MainMenu_BeforeTask01.unity` (UnityEditor.SceneAsset): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.
- `Assets/_Project/Tests/Editor/BubblePopTests.cs` (UnityEditor.MonoScript): inbound chưa thấy; code/token chưa thấy. **Giữ phát triển/chờ xác minh**, không xóa theo tên.

### Asset non-image chưa có inbound trực tiếp

- `Assets/_Project/Prefabs/Flower/DaisyBorder.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AppOpen/1024x768.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/LEADERBOARD.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/FULL_BANNER.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AdInspector/768x1024.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/Readme.asset`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/Ump/ConsentForm.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Animations/waterfall_sheet_transparent_0.controller`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/ADAPTIVE.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/BANNER.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Prefabs/Shapes/Block_1x1.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Interstitials/1024x768.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Environment/Prefabs/ComboEnvironment.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/Scenes/TestQC.unity`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/SMART_BANNER.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/CENTER.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Animations/waterfall_sheet_transparent_1.controller`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/LARGE_BANNER.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Animations/waterfall_sheet_transparent_1 1.controller`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Animations/WarterFall.anim`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Drop Shadow.mat`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Prefabs/Blocks/UI_game_nen_trong_suot_28.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Materials/BrickBlock1.mat`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Animations/Warter_1.anim`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset`: đường dẫn/token code: Assets/GoogleMobileAds/Editor/GoogleMobileAdsSettings.cs; Resources — giữ, có thể load động.
- `Assets/_Project/Prefabs/Blocks/UI_game_nen_trong_suot_32.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/Scenes/GamePlay.unity`: đường dẫn/token code: Assets/_Project/Editor/AdMobLifecycleChecks.cs; Assets/_Project/Editor/AudioIntegrationChecks.cs; Assets/_Project/Editor/AudioIntegrationInstaller.cs; Assets/_Project/Editor/BlockInteractionChecks.cs; Assets/_Project/Editor/ComboEnvironmentChecks.cs; Assets/_Project/Editor/DifficultyInstaller.cs; Assets/_Project/Editor/DifficultyPlayChecks.cs; Assets/_Project/Editor/DragonMascotChecks.cs; Assets/_Project/Editor/IslandEnvironmentChecks.cs; Assets/_Project/Editor/IslandEnvironmentInstaller.cs; Assets/_Project/Editor/LineClearChecks.cs; Assets/_Project/Editor/OfflineAdsChecks.cs; Assets/_Project/Editor/ShapeLibraryPlayChecks.cs; Assets/_Project/Editor/ShapeLibraryRebuild.cs; Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuChecks.cs; Assets/_Project/Scripts/UI/PlaySceneLoader.cs; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Prefabs/Blocks/UI_game_nen_trong_suot_30.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Prefabs/Blocks/UI_game_nen_trong_suot_29.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Prefabs/Flower/ButtercupPatch.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/Scenes/MainMenu.unity`: đường dẫn/token code: Assets/_Project/Editor/AdMobLifecycleChecks.cs; Assets/_Project/Editor/AudioIntegrationChecks.cs; Assets/_Project/Editor/AudioIntegrationInstaller.cs; Assets/_Project/Editor/BlockInteractionChecks.cs; Assets/_Project/Editor/ComboEnvironmentChecks.cs; Assets/_Project/Editor/DifficultyPlayChecks.cs; Assets/_Project/Editor/DragonMascotChecks.cs; Assets/_Project/Editor/IslandEnvironmentChecks.cs; Assets/_Project/Editor/IslandEnvironmentInstaller.cs; Assets/_Project/Editor/LineClearChecks.cs; Assets/_Project/Editor/OfflineAdsChecks.cs; Assets/_Project/Editor/ShapeLibraryPlayChecks.cs; Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuChecks.cs; Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuInstaller.cs; Assets/_Project/Scripts/AdManager/AdsConfiguration.cs; Assets/_Project/Scripts/UI/SettingsPanel.cs; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Banners/MEDIUM_RECTANGLE.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Prefabs/Blocks/UI_game_nen_trong_suot_31.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/Settings/PC_RPAsset.asset`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Animations/waterfall_spritesheet_0.controller`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Materials/Mat_Fill.mat`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Prefabs/Blocks/UI_game_nen_trong_suot_27.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Prefabs/Shapes/Square.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Rewarded/1024x768.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Prefabs/UI/GameplayScreen.prefab`: đường dẫn/token code: Assets/_Project/Editor/AudioIntegrationInstaller.cs; Assets/_Project/Editor/DifficultyInstaller.cs; Assets/_Project/Editor/GameOverInstaller.cs; Assets/_Project/Editor/ReferenceGameplayInstaller.cs; Assets/_Project/Editor/ShapeLibraryRebuild.cs; Assets/_Project/_Assets/SkyIslandMainMenu/Editor/MenuInstaller.cs; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/AppOpen/768x1024.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Rewarded/768x1024.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/Settings/Mobile_RPAsset.asset`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/GoogleMobileAds/Editor/Resources/PlaceholderAds/Interstitials/768x1024.prefab`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Environment/Backups/GamePlay_BeforeTask01.unity`: đường dẫn/token code: Assets/_Project/Editor/DifficultyInstaller.cs; Assets/_Project/Editor/ShapeLibraryRebuild.cs; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/TextMesh Pro/Resources/TMP Settings.asset`: chưa thấy code literal; Resources — giữ, có thể load động.
- `Assets/_Project/Environment/Backups/MainMenu_BeforeTask01.unity`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Materials/Mat_Glow.mat`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Prefabs/Shapes/BlockCell2D.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.
- `Assets/_Project/Prefabs/Flower/PinkPurpleFlowers.prefab`: chưa thấy code literal; giữ chờ xác minh runtime/editor/art nguồn.

### Cache/log/build và rollback

- Library/Bee: object/IL2CPP/Gradle build cache, có nhiều libil2cpp.dbg.so 477–599 MiB. Chỉ dọn sau đóng Editor/build và duyệt checkpoint; tái tạo sẽ rebuild lâu. Không làm giảm APK tự động.
- Library/ArtifactDB, Search, PackageCache: cache import/index và package; không xóa mặc định, có thể cần tải lại dependency. Không gỡ plugin bằng cách xóa PackageCache.
- Temp/.utmp/.vs: có thể chứa hoạt động hiện tại hoặc data cần recovery; đóng Editor/IDE rồi xác minh từng nhóm.
- Logs/*-prev.log và Packages-Update.log: ứng viên rủi ro thấp khi đã lưu bằng chứng cần debug; giữ đợt này vì chưa checkpoint. Logs/relay.txt/traces.jsonl đang hoạt động, không đụng tới.
- Builds/AdMobTest và GameOverReview: bản test có thể tái build, nhưng phải xác nhận không cần QA và giữ symbol/keystore phát hành. Không xóa nguyên Builds.
- Captures/HintRemoval và các thư mục *Backup_*: chứa phục hồi/bằng chứng, một số liên quan các thay đổi chưa commit. Không coi là rác tạm.

### Package/plugin

Không tự gỡ package. Bảng liệt kê manifest và package phụ thuộc trực tiếp từ packages-lock; dependency transitive được giữ theo lock.

| Package | Version | Package khác phụ thuộc | Đánh giá |
|---|---|---|---|
| `com.coplaydev.unity-mcp` | https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main | không thấy parent trong lock | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.ai.assistant` | 2.19.0-pre.2 | không thấy parent trong lock | Cần xác minh workflow/scene và dependency; chưa chứng minh có thể gỡ |
| `com.unity.ai.inference` | 2.6.1 | không thấy parent trong lock | Cần xác minh workflow/scene và dependency; chưa chứng minh có thể gỡ |
| `com.unity.ai.navigation` | 2.0.14 | không thấy parent trong lock | Cần xác minh workflow/scene và dependency; chưa chứng minh có thể gỡ |
| `com.unity.collab-proxy` | 2.13.6 | không thấy parent trong lock | Cần xác minh workflow/scene và dependency; chưa chứng minh có thể gỡ |
| `com.unity.device-simulator.devices` | 1.0.1 | không thấy parent trong lock | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.ide.rider` | 3.0.40 | không thấy parent trong lock | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.ide.visualstudio` | 2.0.26 | không thấy parent trong lock | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.inputsystem` | 1.20.0 | không thấy parent trong lock | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.multiplayer.center` | 1.0.1 | không thấy parent trong lock | Cần xác minh workflow/scene và dependency; chưa chứng minh có thể gỡ |
| `com.unity.render-pipelines.universal` | 17.3.0 | không thấy parent trong lock | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.test-framework` | 1.6.0 | com.coplaydev.unity-mcp, com.unity.collections, com.unity.ide.visualstudio, com.unity.test-framework.performance | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.timeline` | 1.8.13 | không thấy parent trong lock | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.ugui` | 2.0.0 | com.unity.render-pipelines.core, com.unity.visualscripting | Giữ: UI/Input/render/test/MCP hoặc công cụ phát triển; xác minh trước khi gỡ |
| `com.unity.visualscripting` | 1.9.12 | không thấy parent trong lock | Cần xác minh workflow/scene và dependency; chưa chứng minh có thể gỡ |
| `com.unity.modules.accessibility` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.adaptiveperformance` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.ai` | 1.0.0 | com.unity.ai.navigation | Giữ: nền tảng engine/build |
| `com.unity.modules.androidjni` | 1.0.0 | com.unity.dt.app-ui | Giữ: nền tảng engine/build |
| `com.unity.modules.animation` | 1.0.0 | com.coplaydev.unity-mcp, com.unity.timeline, com.unity.modules.director | Giữ: nền tảng engine/build |
| `com.unity.modules.assetbundle` | 1.0.0 | com.unity.modules.unitywebrequestassetbundle, com.unity.modules.unitywebrequestwww | Giữ: nền tảng engine/build |
| `com.unity.modules.audio` | 1.0.0 | com.unity.timeline, com.unity.modules.director, com.unity.modules.unitywebrequestaudio, com.unity.modules.unitywebrequestwww, com.unity.modules.video | Giữ: nền tảng engine/build |
| `com.unity.modules.cloth` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.director` | 1.0.0 | com.unity.timeline | Giữ: nền tảng engine/build |
| `com.unity.modules.imageconversion` | 1.0.0 | com.coplaydev.unity-mcp, com.unity.ai.inference, com.unity.modules.screencapture, com.unity.modules.unitywebrequesttexture, com.unity.modules.unitywebrequestwww, com.unity.modules.vectorgraphics | Giữ: nền tảng engine/build |
| `com.unity.modules.imgui` | 1.0.0 | com.unity.test-framework, com.unity.ugui, com.unity.modules.uielements, com.unity.modules.vectorgraphics | Giữ: nền tảng engine/build |
| `com.unity.modules.jsonserialize` | 1.0.0 | com.unity.burst, com.unity.render-pipelines.core, com.unity.test-framework, com.unity.test-framework.performance, com.unity.visualscripting, com.unity.modules.subsystems, com.unity.modules.uielements, com.unity.modules.unityanalytics, com.unity.modules.vr, com.unity.modules.xr | Giữ: nền tảng engine/build |
| `com.unity.modules.particlesystem` | 1.0.0 | com.unity.timeline | Giữ: nền tảng engine/build |
| `com.unity.modules.physics` | 1.0.0 | com.coplaydev.unity-mcp, com.unity.dt.app-ui, com.unity.render-pipelines.core, com.unity.modules.cloth, com.unity.modules.terrainphysics, com.unity.modules.uielements, com.unity.modules.vehicles, com.unity.modules.vr, com.unity.modules.xr | Giữ: nền tảng engine/build |
| `com.unity.modules.physics2d` | 1.0.0 | com.coplaydev.unity-mcp, com.unity.modules.tilemap | Giữ: nền tảng engine/build |
| `com.unity.modules.screencapture` | 1.0.0 | com.coplaydev.unity-mcp, com.unity.dt.app-ui | Giữ: nền tảng engine/build |
| `com.unity.modules.terrain` | 1.0.0 | com.unity.render-pipelines.core, com.unity.modules.terrainphysics | Giữ: nền tảng engine/build |
| `com.unity.modules.terrainphysics` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.tilemap` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.ui` | 1.0.0 | com.unity.ugui, com.unity.modules.uielements, com.unity.modules.video | Giữ: nền tảng engine/build |
| `com.unity.modules.uielements` | 1.0.0 | com.coplaydev.unity-mcp, com.unity.ai.assistant, com.unity.dt.app-ui, com.unity.inputsystem, com.unity.multiplayer.center, com.unity.modules.vectorgraphics | Giữ: nền tảng engine/build |
| `com.unity.modules.umbra` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.unityanalytics` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.unitywebrequest` | 1.0.0 | com.coplaydev.unity-mcp, com.unity.ai.assistant, com.unity.modules.unityanalytics, com.unity.modules.unitywebrequestassetbundle, com.unity.modules.unitywebrequestaudio, com.unity.modules.unitywebrequesttexture, com.unity.modules.unitywebrequestwww, com.unity.modules.video | Giữ: nền tảng engine/build |
| `com.unity.modules.unitywebrequestassetbundle` | 1.0.0 | com.unity.modules.unitywebrequestwww | Giữ: nền tảng engine/build |
| `com.unity.modules.unitywebrequestaudio` | 1.0.0 | com.unity.modules.unitywebrequestwww | Giữ: nền tảng engine/build |
| `com.unity.modules.unitywebrequesttexture` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.unitywebrequestwww` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.vectorgraphics` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.vehicles` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.video` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.vr` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.wind` | 1.0.0 | không thấy parent trong lock | Giữ: nền tảng engine/build |
| `com.unity.modules.xr` | 1.0.0 | com.unity.modules.vr | Giữ: nền tảng engine/build |

GoogleMobileAds/UMP được AdsManager gọi trực tiếp bằng GoogleMobileAds.Api và GoogleMobileAds.Ump.Api. EDM resolver cấu hình Android dependency cần giữ. Không thấy lý do xóa SDK kiếm tiền. Không kết luận package không dùng chỉ vì namespace không xuất hiện trong game script.

## E. Tối ưu thực tế và đề xuất

- Ổ đĩa giải phóng task này: **0 byte**.
- APK/AAB: chưa build trước/sau, **không có số liệu giảm**.
- RAM: chưa profiler trước/sau, **không có số liệu giảm**.
- Đề xuất ưu tiên: checkpoint có kiểm soát → log cũ từng file → build QA hết nhu cầu → cache build khi đóng Editor → asset đã xác minh. Cache là phần lớn ổ đĩa nhưng không đồng nghĩa runtime RAM cao.
- Không xóa Library toàn bộ. Không xóa Scene backup/test khi chưa xác nhận quy trình phát triển không cần nữa.

## F. Kiểm tra thực tế và giới hạn

- Đã đọc Git, báo cáo audit/cleanup cũ; kiểm kê filesystem và GetDependencies + main asset types qua Unity MCP, dựng reverse references.
- Editor cuối: MainMenu/Edit Mode, isCompiling=false; không có Missing Script trong hierarchy scene đang mở; không tìm thấy GameObject tên test/debug/demo/sample/prototype/temporary trong lần đọc này. Không tự xóa component.
- Console có lỗi Unity AI NoSubscription và cảnh báo Animator.GotoState đã ghi nhận từ trước; không gán lỗi đó cho cleanup mới.
- Không chạy lại EditMode/PlayMode suite và Android build trong task này do chưa thay đổi source và đang chặn xóa tại safety gate. Kết quả test các đợt trước chỉ là lịch sử, không tính là test task này.
- Chưa quét missing object reference mọi prefab/scene qua SerializedObject; graph dependency không đủ chứng minh không có missing reference. Không kết luận toàn bộ game hoàn toàn ổn định.
- Không có lỗi do xóa để rollback vì chưa xóa file nào.

## Điều kiện tiếp tục xóa

Người dùng cần review các thay đổi hiện có và chốt commit checkpoint chứa đúng phiên bản muốn giữ, đặc biệt Scene/TMP và SkyIsland mới. Sau checkpoint, kiểm tra working tree/Editor rồi thực hiện từng nhóm có manifest đường dẫn, hash và cách khôi phục. Không tự commit thay người dùng trong nhiệm vụ này. Các file chưa rõ luôn giữ nguyên.

### Bảo toàn thư mục

PASS: 308 file/meta thuộc 5 thư mục bảo vệ và SkyIsland có SHA-256 không đổi.

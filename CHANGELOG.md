# Changelog

Format mengikuti [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) dan penomoran versi mengikuti [Semantic Versioning 2.0.0](https://semver.org/).

## Aturan Penomoran Versi (`MAJOR.MINOR.PATCH[-prerelease]`)

- **`0.x.y-alpha.N`** *(Alpha)* — Fokus fondasi mekanik, level greybox/blockout, dan fitur baru; aset visual/audio masih placeholder dan struktur save bisa berubah.
- **`0.x.y-beta.N`** *(Beta / Content Complete)* — Cerita, level final, model 3D, animasi, dan audio asli sudah terpasang (feature-complete); fokus balancing, optimasi, dan bug fixing.
- **`0.9.x-rc.N`** *(Release Candidate)* — Siap rilis, hanya perbaikan bug kritis/blocker dan sertifikasi build (Windows/Steam/itch.io).
- **`1.0.0`** *(Gold / Full Release)* — Rilis publik penuh pertama.
- **`MAJOR` (`2.0.0`)** — Perubahan besar/breaking atau sekuel/ekspansi besar.
- **`MINOR` (`1.1.0`)** — Tambahan fitur/konten baru (chapter baru, mode baru, musuh baru) tanpa merusak save lama.
- **`PATCH` (`1.0.1`)** — Perbaikan bug, tuning balancing, dan optimasi performa.

---

## [1.0.1] - 2026-12-23 (Hotfix & Pre-Built Unity 6 Scenes)

### Fixed & Added
- **Fix Kompilasi Unity 6 (`CS0103`):** Menambahkan `using HorrorFramework.Core;` di `HorrorAtmosphereController.cs` (terverifikasi 0 error & 0 warning pada `Assembly-CSharp.dll` dan `Assembly-CSharp-Editor.dll` di Unity `6000.0.23f1`).
- **Pre-Built Trilogy Scenes & Baked Assets:** Menyertakan seluruh 5 scene terbangun (`TrilogyMainMenu`, `Jilid1_BengkelPorselen`, `Jilid2_ParaPenghuniBawahLantai`, `Jilid3_RumahTanpaDinding`, `HorrorPrototype`), data **Static Occlusion Culling** (`OcclusionCullingData.asset`), `HorrorAudioMixer.mixer`, `Jilid1/2/3VolumeProfile.asset`, `EditorBuildSettings.asset`, serta seluruh file `.meta` resmi Unity 6.

## [1.0.0] - 2026-12-23 (GOLD — Full Public Release)

### Released (Final Public Milestone)
- **Rilis Publik Penuh Trilogi *Rumah Tanpa Dinding* (`v1.0.0` Gold):**
  - Seluruh rangkaian **Jilid I: Bengkel Porselen**, **Jilid II: Para Penghuni Bawah Lantai**, **Jilid III: Rumah Tanpa Dinding (3 Ending + True Ending Kintsugi)**, **Trilogy Main Menu Hub**, dan **Sandbox Prototype** resmi dikunci ke versi produksi `1.0.0`.
- **Halaman Toko, Trailer Storyboard, & Media Promosi (`StorePage/`):**
  - `StorePage/STORE_PAGE_STEAM_ITCH.md`: salinan lengkap halaman toko dwibahasa (Indonesia & English), spesifikasi sistem 60+ FPS, tag genre, dan peringatan konten siap tempel untuk Steam & itch.io.
  - `StorePage/TRAILER_SCRIPT_90S.md`: naskah & storyboard *Official Launch Trailer* 90 detik lengkap dengan timecode, gerakan kamera, dan pemetaan audio `.wav` asli proyek.
  - `StorePage/index.html`: halaman toko & press kit HTML statis responsif siap hosting (GitHub Pages / itch.io).
  - `StorePage/Media/`: Key Art resmi (`KeyArt_RumahTanpaDinding.png`) dan 3 screenshot promo tiap jilid (`Shot01_Jilid1_BengkelPorselen.png`, `Shot02_Jilid2_KatedralPutih.png`, `Shot03_Jilid3_RetakanEmas.png`).
- **Pipeline Build Publik Final & Perekam Screenshot (`v1.0.0`):**
  - **`Tools > Horror Game > Build Final Public Release (.exe + .zip) — v1.0.0 Gold`:** Kompilasi Windows 64-bit `.exe` + pengemasan otomatis `.itch.toml`, `README_PLAYER.txt`, dan arsip ZIP siap unggah (`RumahTanpaDinding_v1.0.0_Windows64.zip`).
  - `ScreenshotCaptureHotkey.cs` (`[F12]` saat bermain) & `StoreMediaCaptureTool.cs` untuk menangkap screenshot gameplay resolusi penuh kapan saja.
  - Catatan rilis final lengkap di `Distribution/RELEASE_NOTES_v1.0.0.md` dan skrip packaging `Distribution/package_release_zip.ps1`.

## [0.9.0-rc.1] - 2026-12-23 (RELEASE CANDIDATE — Standalone .exe QA, Branding & Steam/itch.io)

### Added
- **Studio Splash Logo, Layar Warning Photosensitivity, & Auto-Scrolling Credits:**
  - Aset branding kustom bermotif cermin porselen & retakan emas Kintsugi: `Assets/HorrorFramework/Textures/Branding/T_StudioLogo_Splash.png` (`1024×512`) dan `T_AppIcon.png` (`512×512` untuk ikon `.exe`).
  - `TrilogyHubController.cs` & `TrilogyHubBuilder.cs`: urutan boot profesional (**Studio Splash Logo** fade-in/out & skippable sekali per launch → **Warning Photosensitivity & Konten Psikologis** lengkap dengan toggle cepat *"Kurangi Camera Shake & Headbob"* → **Main Hub** dengan tombol *Lanjutkan Checkpoint Terakhir*, status Platform & Trofi, serta **Auto-Scrolling Credits**).
- **Integrasi Platform Steam & itch.io (`PlatformServiceManager.cs`):**
  - Abstraksi lintas platform tanpa dependensi wajib: langsung aktifkan **Steamworks.NET** (`STEAMWORKS_NET` symbol) untuk Steam Achievements & Rich Presence, atau berjalan otomatis pada backend **itch.io / Standalone PC** (deteksi `ITCHIO_API_KEY`, penyimpanan trofi lokal JSON + `.bak`).
  - **10 Achievement Trilogi** terhubung langsung ke Jilid I (`ACH_MIRROR_CREATED`, `ACH_JILID1_COMPLETE`), Jilid II (`ACH_FIRST_STITCH`, `ACH_JILID2_COMPLETE`), Jilid III (`ACH_MEMORY_KEEPER`, `ACH_SECRET_BEHIND_THRONE`, `ACH_ENDING_WHITE`, `ACH_ENDING_BLACK`, `ACH_ENDING_KINTSUGI`), dan `ACH_SURVIVOR_NO_DEATH`.
  - Paket distribusi siap unggah di `Distribution/`: `.itch.toml`, `steam_appid.txt`, dan `BUILD_AND_RELEASE_GUIDE.md`.
- **Pipeline QA & Build Standalone Windows `.exe` (`ReleaseCandidateBuildTool.cs` & `CrashSafetyGuard.cs`):**
  - **`Tools > Horror Game > RC QA: Run Full 5-Scene Pre-Release Audit`:** Mengaudit otomatis seluruh 5 scene (zero missing scripts, NavMesh, Occlusion Culling, pintu/lemari, branding) dan mengekspor `RC_QA_REPORT.md`.
  - **`Tools > Horror Game > Build Standalone Windows (.exe) — Release Candidate`:** Menerapkan `PlayerSettings` + ikon `T_AppIcon.png`, membangun `Builds/Windows_v0.9.0-rc.1/RumahTanpaDinding.exe`, dan menyalin `.itch.toml` + `README_PLAYER.txt` otomatis.
  - `CrashSafetyGuard.cs`: jaring pengaman exception global yang menulis log otomatis ke `CrashLogs/` pada build `.exe` standalone.

## [0.8.0-beta.2] - 2026-12-23 (BETA.2 — Balancing, 60+ FPS Optimization, Playtesting & Save Hardening)

### Added
- **Hardening Save File Anti-Korup (`SaveSystem.cs` v2 & `GameManager.cs`):**
  - Penulisan **atomic write** (`.tmp` → verifikasi JSON → rotasi save valid ke `.bak` → promosi `.tmp` ke `.json`) sehingga crash/mati listrik tidak merusak file save utama.
  - **SHA-256 Integrity Checksum** + validasi nilai koordinat/vitals (`NaN`/`Infinity` guard) + migrasi skema otomatis `v1 → v2`.
  - **Auto-Recovery `.bak`:** Jika save utama korup, game otomatis memuat dari `.bak`, memperbaiki file utama, dan menampilkan notifikasi pemulihan ke pemain.
  - Menu QA 1-klik: **`Tools > Horror Game > QA: Run Save Corruption Recovery (.bak) Self-Test`**.
- **Optimasi Performa Target Stabil 60+ FPS (`SceneOptimizationTool.cs` & `PerformanceProfilerHUD.cs`):**
  - **Static Occlusion Culling Otomatis** (penandaan `OccluderStatic`/`OccludeeStatic`, `Camera.useOcclusionCulling = true`, dan baking otomatis `StaticOcclusionCulling.Compute()` saat build 1-klik).
  - **LOD Group 2-Tier Otomatis** untuk seluruh properti 3D `.obj` & decal jarak jauh + aktivasi **GPU Instancing** pada seluruh material scene.
  - **Budget Light & Shadow Caster URP** per preset kualitas (`SettingsManager` + `PerformanceProfilerHUD`) agar PC kelas menengah stabil di 60+ FPS.
  - **Profiler Real-Time 60+ FPS di `[F3]`:** Menampilkan FPS rata-rata, Frametime (ms), **1% Low FPS**, Memori Managed (MB), jumlah lampu/shadow caster aktif, dan status Occlusion Culling.
- **Sistem Blind Playtesting Eksternal (`PlaytestTelemetryLogger.cs` & `PLAYTESTING_GUIDE.md`):**
  - Pencatatan telemetri otomatis tanpa bantuan developer: durasi tiap objektif, **deteksi bingung/stuck otomatis** (>95 detik objektif sama / >65 detik berputar di area 6m), jumlah kejaran, hit, kematian, dan metrik FPS sesi.
  - Tombol penanda cepat penguji **`[F8]`** untuk menandai momen bingung/bug/lag secara instan, dengan ekspor otomatis laporan `.md` + `.json` ke `Application.persistentDataPath/PlaytestReports/`.

### Changed & Balanced
- **Tuning Kecepatan Kejaran, Stamina & Pacing `AIDirector`:**
  - `StalkerAI`: kecepatan kejar dituning ke `5.10 m/s` dengan **Chase Speed Ramp-Up** (`0.78x → 1.0x` dalam `1.6 dtk`), jeda *Attack Recovery* `2.75 dtk`, *vision suspicion* lebih adil (`1.35/s`), dan **Anti-Camping Locker Guard** (otomatis mundur jika berdiam dekat lemari terisi >11 dtk tanpa melihat pemain masuk agar tidak terjadi softlock).
  - `AIDirector`: *Initial Grace Period* `16 dtk` di awal babak/load checkpoint, jeda *Soft Nudge* `18 dtk` (cooldown `16 dtk`), serta **Hiding Relief** (bersembunyi tenang >8.5 dtk saat tidak terdeteksi memicu *ReliefCooldown*).
  - `PlayerVitals` & `OverseerMannequinAI`: stamina sprint lebih luwes (`21.5/s` drain, `19.5/s` regen, +38 adrenaline burst saat selamat dari serangan) dan kecepatan kejar Pengawas Jilid II (`4.65 m/s`) disesuaikan dengan bobot Anti-Upgrade Nara (`0.87x`).

## [0.8.0-beta.1] - 2026-12-23 (BETA — Feature & Content Complete)

### Added
- **Trilogy Main Menu Hub & Transisi Multi-Scene Asinkron:**
  - `TrilogyMainMenu.unity` via `TrilogyHubBuilder` (**`Tools > Horror Game > Build Full Trilogy + Main Hub (Beta 1-Click)`**) — lengkap dengan **Layar Peringatan Fotosensitif**, **Mulai Trilogi**, **Pilih Chapter** (Jilid I, II, III, Sandbox), **Pengaturan Lengkap**, **Kredit**, dan backdrop 3D cermin retak + partikel debu.
  - `SceneTransitionManager`: loading screen asinkron (`LoadSceneAsync`) dengan kutipan tiap jilid dan tombol **"Lanjut ke Jilid Berikutnya"** di layar selesai Jilid I & II.
  - `TutorialHintTrigger`: panduan kontekstual alami yang otomatis menyesuaikan tombol Keyboard/Gamepad (termasuk tombol hasil remapping!).
- **Variasi Puzzle (Keypad PIN 4-Digit):**
  - `KeypadLockInteractable` & `KeypadUI` (keypad interaktif `0–9` untuk Mouse & Gamepad) dipasang di Dapur Jilid I (PIN `1016`) dan Bangsal Perawat Jilid III (PIN `2010`).
- **Settings Grafis Lengkap & Kalibrasi Gamma (`SettingsManager` + `ExtendedSettingsUI`):**
  - Resolusi layar, Fullscreen/Windowed, V-Sync, Batas FPS (`Tanpa Batas / 60 / 120 / 144`), Kualitas Grafis, **FOV Slider (`60°–100°`)**, dan **Kalibrasi Gamma/Brightness (`-0.8..+1.4 EV`)** dengan panel uji kontras real-time terhubung ke URP `ColorAdjustments`.
- **Aksesibilitas & Interactive Key Remapping:**
  - **Remapping Tombol Interaktif** (Unity New Input System `PerformInteractiveRebinding` + `SaveBindingOverridesAsJson` untuk Interaksi, Senter, Jongkok, Lari, Tahan Napas, Penglihatan Air Mata + tombol Reset Default).
  - **Ukuran Subtitel (`Kecil / Sedang / Besar`)** dan toggle **Kurangi Camera Shake & Headbob (`ReduceMotion`)**.

## [0.7.0-alpha.7] - 2026-12-23

### Changed & Improved (Pro Seamless Audio Engine)
- **Zero-Seam 44.1 kHz Studio WAV Suite (57 file di `Assets/HorrorFramework/Audio/WAV/`):**
  - Upgrade seluruh audio ke **44.1 kHz 16-bit PCM** (Stereo untuk musik/ambience, Mono untuk 3D spatial SFX).
  - **Circular Wrap-Around Reverb + Integer-Cycle Phase Lock** untuk seluruh musik & loop (`MUS_AmbientDrone` 12 dtk, `MUS_PianoSoft` 16 dtk progresi 4 birama Am→Fmaj7→Dm9→Esus4, `MUS_MechanicalChoir` 12 dtk, `MUS_ChaseDrone` 8 dtk, `SFX_GeneratorLoop` 4 dtk, `SFX_TvStatic` 4 dtk) — terverifikasi secara matematis tanpa klik, tanpa jeda, dan tanpa potongan saat mengulang.
  - **3 Variasi Unik Anti-Repetisi per Permukaan Langkah** (`Concrete`, `Wood`, `Metal`, `Water`, `Mud`, `Marble` — 18 variasi langkah) + anti-repeat selector di `ProceduralAudioLibrary`.
  - Cosine fade-in/fade-out halus pada semua one-shot SFX agar tidak ada bunyi terpotong kasar.
- **Pooled Multi-Voice Engine (`HorrorAudioManager.cs`):**
  - **8 kanal 2D SFX Pool + 10 kanal 3D Spatial Pool** (menggantikan single source & `PlayClipAtPoint`) sehingga tidak pernah terjadi *voice stealing* atau perubahan pitch yang merusak klip lain yang sedang berbunyi.
  - **Smooth Unscaled-Time Crossfading** antar 4 deck musik kontinu + *Pause/Note Ducking* lembut (`0.52x`) + efek kesunyian *Prosedur Putih* di Jilid III.
  - Pengaturan `AudioImporter` otomatis di `HorrorPolishFactory` (`PCM DecompressOnLoad` untuk SFX cepat, `Vorbis CompressedInMemory` untuk musik panjang).
  - **Unity `AudioMixer` (`HorrorAudioMixer.mixer`) otomatis** (`Master` → `SFX`, `Music`, `Ambience`) terhubung ke `HorrorAudioManager` & `StalkerFootstepAudio` + konversi dB otomatis dari `SettingsManager`.
  - **Deteksi Permukaan Dinamis pada Langkah 3D Musuh** (`StalkerFootstepAudio`) + auto-tagging `SurfaceMaterialTag` pada seluruh lantai/kolam/lumpur/marmer di keempat scene builder.

## [0.6.0-alpha.6] - 2026-12-23

### Added
- **16 Model 3D Kustom (`.obj`, UV-mapped & smooth normals) di `Assets/HorrorFramework/Models/`:**
  - Karakter: `SM_Ampas_Body.obj`, `SM_Ampas_Arm.obj` (lengan terbuka 5 jari tanpa senjata), `SM_Aksa_Porcelain.obj`, `SM_Overseer_Mannequin.obj`, `SM_WetClothDoll.obj`, `SM_GumpalanLidah.obj`.
  - Alat FPS & Properti: `SM_SurgicalScissors.obj`, `SM_SewingNeedle.obj`, `SM_Flashlight.obj`, `SM_CRT_TV.obj`, `SM_OrnateMirror.obj`, `SM_MarblePillar.obj` (fluted cathedral column), `SM_HospitalBed.obj`, `SM_VintagePhone.obj`, `SM_Generator.obj`, `SM_MetalLocker.obj`.
- **13 Tekstur PBR `512×512` & Decal Transparan (`.png`) di `Assets/HorrorFramework/Textures/PBR/`:**
  - Pasangan Albedo + Tangent Normal Map untuk `MoldPlaster`, `OldWoodPlanks`, `WhiteMarble`, `WetMud`, dan `RustedMetal`.
  - Decal RGBA transparan `T_PorcelainCrack_Decal.png` & `T_BloodGrime_Decal.png`, serta `T_KintsugiGold_Albedo.png`.
- **39 File Audio `.wav` Asli di `Assets/HorrorFramework/Audio/WAV/`:**
  - Foley langkah kaki terpisah per permukaan (`Concrete`, `Sprint`, `Wood`, `Metal`, `Water`, `Mud`, `Marble`), piano porselen, paduan suara forman Katedral Putih, pecahan cermin berlapis, gunting bedah, engsel pintu/lemari, detak jantung, ECG rumah sakit, telepon kos, dan akor hangat Kintsugi — semuanya otomatis dimuat oleh `HorrorPolishFactory.AutoAssignWavAudioLibrary()`.
- **`ProceduralCharacterAnimator.cs`:** Animasi 3D langsung pada model `.obj` (jalan terpincang & lengan bergetar Ampas, kedutan patah-patah Para Pengawas, napas tenang Aksa, isakan Boneka Kain) sambil tetap kompatibel dengan `Animator` humanoid Mixamo.

## [0.5.0-alpha.5] - 2026-12-23

### Added
- **Imersi Audio 3D & Permukaan:**
  - `SurfaceMaterialTag` + deteksi permukaan di `FirstPersonController` & `ProceduralAudioLibrary`: suara langkah berbeda untuk `Concrete`, `Wood`, `Metal`, `Water`, `Mud`, dan `Marble` (+ array slot `AudioClip[]` siap diisi foley asli).
  - `StalkerFootstepAudio`: langkah 3D spasial untuk `StalkerEnemy`, `Ampas`, dan `Para Pengawas` mengikuti kecepatan `NavMeshAgent`.
  - `PlayerAudioFilterController`: `AudioLowPassFilter` otomatis meredam suara saat masuk lemari (`760 Hz`), menahan napas (`950 Hz`), atau HP kritis (`1450 Hz`).
  - `AudioReverbZone` otomatis di setiap scene (`Hallway`, `SewerPipe`, `Auditorium`, `Bathroom`).
- **FPS Viewmodel, Animator Bridge, PBR Prosedural, Partikel, & GI:**
  - `FPSViewmodelController`: tangan FPS memegang Senter, Gunting Bedah (Jilid I), dan Jarum Jahit Besar (Jilid II/III) dengan sway, bob, pemutihan porselen bertahap, getaran Tangan Gemetar, dan slot `customRigRoot` untuk tangan 3D rigged gratis.
  - `StalkerAnimatorBridge` + `StalkerAnimatorGenerator` (`Tools > Horror Game > Generate Default Stalker Animator Controller`): langsung menghubungkan AI dengan model 3D rigged gratis (Mixamo/Sketchfab).
  - `HorrorPolishFactory`: menghasilkan tekstur **PBR Prosedural (Albedo + Normal Map `.png`)**, partikel debu melayang & percikan listrik/cahaya, *Reflection Probes*, serta flag `ContributeGI` siap untuk Baked Lighting.
  - `FREE_ASSETS_GUIDE.md`: panduan kurasi model 3D rigged, environment, tekstur PBR, dan audio foley 100% gratis (Mixamo, Poly Haven, Quaternius, AmbientCG, Sonniss GDC) serta cara pasang 3 langkah.

## [0.4.0-alpha.4] - 2026-12-23

### Added
- **Jilid III: Rumah Tanpa Dinding (Trilogy Finale — Horror of Nothingness & Kintsugi):**
  - `Jilid3StateManager`: orkestrator penutup trilogi dengan sistem **Meta-UI White Erasure (`Prosedur Putih`)** yang secara bertahap memudarkan warna menjadi putih polos, meredam suara, serta menghapus elemen HUD (crosshair, petunjuk kontrol, dan teks objektif menjadi blok putih kosong).
  - `DormPhoneInteractable`: Prolog Kamar Kos Nara usia 20 — panggilan telepon dari Ibu meledak jadi cahaya putih dan membuka pintu langsung ke lorong kampus yang tumpang tindih tanpa layar loading.
  - `MemoryAnchorInteractable` & `WhiteWaveHazard`: **Gelombang Putih** berkala di *Lorong Kampus Tanpa Wajah* dan 3 **Jangkar Ingatan** (*Suara Ibu*, *Buku Sketsa Masa Kecil*, *Hangat Kopi Pagi*) untuk diselamatkan.
  - `HospitalMudCalmInteractable`: **Bangsal Sunyi** dengan metronom **ECG monitor** dan **Pasang Lumpur Hitam** dari Ampas yang panik — pemain menerjang lumpur lambat (`0.46x`) untuk **memeluk & menenangkan Ampas** alih-alih membakarnya.
  - `ThroneSecretDoorInteractable`: **Twist Utama Trilogi** di *Ruang di Balik Takhta* — membuka pintu berkarat meluruhkan marmer putih dan menampakkan kamar anak 10 tahun beserta **Inti Aksa** yang meringkuk ketakutan di lemari.
  - `FinalAksaBossTarget`, `FinalMirrorBossTarget`, & `FinalEndingChoiceUI`: Pertarungan **Cermin Terakhir** (menyerang Aksa justru memperkuat cangkangnya & menghapus HUD; pemain harus menghancurkan Cermin Raksasa lalu memilih 1 dari **3 Ending**: **Putih**, **Hitam**, atau **True Ending: Retakan Emas / Kintsugi** yang meluruhkan seluruh dinding & atap menjadi langit terbuka *Rumah Tanpa Dinding* lalu berpindah ke epilog bangsal pagi hari bersama Ibu!).
  - Audio prosedural baru (`EcgBeep`, `MirrorShatter`, `KintsugiWarmChord`, `PhoneRing`) & layar kemenangan dinamis sesuai Ending di `MenuManager`.
  - `Jilid3HouseWithoutWallsBuilder`: menu Editor 1-klik **`Tools > Horror Game > Build Jilid III: Rumah Tanpa Dinding Scene`**.

## [0.3.0-alpha.3] - 2026-12-23

### Added
- **Jilid II: Para Penghuni Bawah Lantai (Survival-Empathy Integration):**
  - `Jilid2StateManager`: sistem **Anti-Upgrade** (membalik Jilid I) — menjahit kembali cacat diri membuat gerak lebih berat/bergetar & pandangan mengabur air mata, namun memulihkan saturasi warna hangat serta membuka akses ke kebenaran.
  - **Kontrol Baru (`PlayerInputHandler` & `InputDevicePrompt`):** **Hold Breath (`Space / LT`)** untuk menekan gejala emosi dari *Para Pengawas* dan **Penglihatan Air Mata (`V / R3`)** untuk menyingkap Ilusi Optik Aksa.
  - `StitchPartInteractable`, `FalseWallResonance`, & `OpticalIllusionObject`: jahit **Tangan Gemetar** untuk mendeteksi resonansi **Dinding Palsu**, serta jahit **Mata yang Menangis** (reuni Boneka Kain Basah) untuk melihat **Pintu Ilusi Optik** & **Jebakan Cahaya**.
  - `AmpasCompanionAI`, `LivingGlassShard`, & `AmpasSacrificeGate`: pembalikan peran **Ampas** sebagai pelindung yang menahan serangan *Pecahan Kaca Hidup* dan berkorban menahan tuas hidrolik cahaya putih menuju **Katedral Putih**.
  - `OverseerMannequinAI`: **Para Pengawas** (manekin tanpa wajah bergerak patah-patah) di Katedral Putih yang mendeteksi **Emotion Signature** Nara.
  - `AksaCathedralClimax`: adegan **Jendela Mata**, pemotongan **Tali Merah Kasih Sayang**, **Foreshadowing Rahasia Jilid III** (bila Penglihatan Air Mata aktif saat Aksa menarik tuas, tangan Aksa terlihat gemetar & terdengar tangisan anak kecil di balik pintu takhta!), **Prosedur Pembakaran (Api Putih)**, perisai Ampas, dan potong tajam ke **Epilog Ruang Kelas Dunia Nyata** yang dindingnya retak!
  - Audio prosedural baru (`MechanicalChoir`, `GlassShardChime`, `WhiteFireRoar`, `StitchThread`, `ResonanceHum`, `OverseerAlarm`) + HUD Napas & Air Mata otomatis.
  - `Jilid2UnderfloorBuilder`: menu Editor 1-klik **`Tools > Horror Game > Build Jilid II: Para Penghuni Bawah Lantai Scene`**.

## [0.2.0-alpha.2] - 2026-12-23

### Added
- **Jilid I: Bengkel Porselen (Reverse-Horror Story Integration):**
  - `PorcelainStateManager`: mengatur progresi 6 babak (*Prolog Kamar Mandi → Babak 1 Ruang Tamu → Babak 2 Ruang Makan → Babak 3 Lorong Kamar Tidur → Babak 4 Bengkel Porselen → Epilog Dasar Lubang*) beserta **Twist Mekanik ("Ilusi Upgrade")** — kecepatan gerak naik +11% & ruangan memutih steril dengan alunan piano lembut setiap membuang rasa malu, sementara saturasi warna memudar jadi monokrom dan detak jantung Nara melemah.
  - `PrologueMirrorInteractable` & `MirrorChoiceUI`: mekanik interaktif 3 langkah *"Susun Wajah Baru"* di Cermin Retak yang membuat pantulan Aksa bergerak tidak sinkron sebelum menarik Nara ke Rumah Pikiran.
  - `ShameManifestation` + `IHoldInteractable` + `SubtitleUI`:
    - **Babak 1 (Gumpalan Lidah):** merayap & menghindar di antara TV tabung statis bising (`TvStaticStutter`).
    - **Babak 2 (Boneka Kain Basah):** membutuhkan **Hold-to-Cut 3,5 detik** sambil mendengar isakan yang makin mirip suara Nara.
    - **Babak 3 (Bayangan Anak Kecil):** peka terhadap `NoiseSystem` — kabur bila pemain berjalan keras sehingga wajib **Jongkok (Crouch Stealth)**, berlanjut ke adegan **Pelukan yang Salah** & **Lampu Sorot Aksa**.
  - `DisposalChuteInteractable`: Lubang Pembuangan Ruang Bawah Tanah yang mematikan TV & memutihkan dinding di Babak 1, lalu meledak memunculkan lengan jahitan **Ampas** di Babak 2.
  - `AksaBetrayalInteractable`: penyerahan Gunting Bedah di Lantai 3 → musik piano mati mendadak → senyum Aksa melebar simetris → gerak Nara membeku kaku seperti porselen (`0.34x`) → tuas trapdoor menjatuhkan Nara ke **Dasar Lubang** dengan 24 pasang mata basah di kegelapan.
  - **Twist Antagonis Audio & Visual Ampas:** raungan Ampas di `HorrorAudioManager` kini melapisi suara tangisan anak yang diperlambat (`pitch 0.54f`), dan model Ampas dirancang tanpa senjata dengan tangan terbuka ingin merengkuh.
  - `Jilid1PorcelainBuilder`: menu Editor 1-klik baru **`Tools > Horror Game > Build Jilid I: Bengkel Porselen Scene`** yang membangun seluruh Rumah Pikiran 3 lantai + Kamar Mandi Prolog + Dasar Lubang Epilog + UI lengkap.

## [0.1.0-alpha.1] - 2026-12-23

### Added
- **Core & Versioning:** `GameVersion` (SemVer + `SaveSchemaVersion`), sinkronisasi otomatis `PlayerSettings.bundleVersion`, `GameManager`, `SettingsManager`, `SaveSystem` (JSON checkpoint), `CheckpointTrigger`, `NoiseSystem`, dan `InputDevicePrompt`.
- **Player & Controls:** `PlayerInputHandler` (Unity New Input System: Keyboard+Mouse + Gamepad penuh), `FirstPersonController` (Walk/Sprint/Crouch + headbob + suara langkah + limp kritis + knockback + jumpscare look-snap), `PlayerVitals` (Stamina + 3-Hit Health), `FlashlightController` (baterai + kedip rendah + penalti stealth), `PlayerHidingController`, dan `PlayerInteractor`.
- **Inventory & Objectives:** `InventorySystem` 6-slot, `ItemData` & `NoteData` ScriptableObjects, `WorldPickup`, `ReadableNote`, `InteractableDoor`, `HidingSpot` (5 lemari besi), `FuseBoxObjective` (3 sekring + generator berisik), dan `ExitDoor`.
- **AI:** `StalkerAI` (NavMesh patrol, kerucut pandang + raycast + sensitivitas senter, pendengaran 3D + redaman dinding, buka pintu otomatis, tarik pemain dari lemari jika terlihat masuk) dan `AIDirector` (3 fase ketegangan ala *Alien: Isolation*).
- **Audio, Atmosfer, & UI:** `ProceduralAudioLibrary`, `HorrorAudioManager` (detak jantung dinamis + chase drone), `HorrorAtmosphereController` (URP Vignette, Film Grain, Chromatic Aberration, Camera Shake), `HUDController` (+ debug `[F3]`), `NoteReaderUI`, `MenuManager` (Main Menu, Pause, Settings, Game Over, Victory + watermark versi).
- **Editor Tooling:** `HorrorPrototypeBuilder` 1-klik (`Tools > Horror Game > Build Playable Prototype Scene`) untuk membangun level greybox multi-ruangan, baking NavMesh, URP Pipeline/Volume, dan seluruh scene siap main.

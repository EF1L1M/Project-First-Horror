# Release Roadmap — Menuju Game Proper (`v0.1.0-alpha.1` → `v1.0.0`)

Dokumen ini memetakan apa saja yang perlu ditambahkan pada setiap fase versi berdasarkan standar industri pengembangan game (**SemVer 2.0.0** + **Game Dev Milestones**).

---

## `v0.1.0-alpha.1` — Mechanics Vertical Slice *(Status: Selesai)*
- Seluruh core loop playable (eksplorasi, stealth, sembunyi, senter, inventory 6-slot, 3 sekring + generator, kabur).
- Stalker AI (Sight & Sound) + AI Director + Audio Prosedural + URP Post-Processing + Menu/Settings/Save JSON.
- Level greybox 1-klik siap uji coba.

---

## `v0.2.0-alpha.2` — Narasi Jilid I: Bengkel Porselen & Mekanik Reverse-Horror *(Status: Selesai — Implementasi Core)*
*Target: Fondasi cerita Jilid I dan mekanik reverse-horror sudah playable penuh.*
- [x] **Skenario & Lore Jilid I:** Prolog Cermin Retak, 3 Manifestasi Rasa Malu, Pengkhianatan Aksa di Lantai 3, Epilog Dasar Lubang, dan catatan `NoteData` berbahasa Indonesia.
- [x] **Twist Mekanik ("Ilusi Upgrade") & Twist Antagonis:** `PorcelainStateManager`, kecepatan naik + ruangan memutih + piano lembut, saturasi memudar + detak jantung melemah, serta suara tangisan melambat & tangan terbuka pada Ampas.
- [x] **Sistem Subtitel, Hold-to-Cut (`3.5s`), Pilihan Cermin, & Zona Pemicu:** `SubtitleUI`, `MirrorChoiceUI`, `IHoldInteractable`, `StoryZoneTrigger`, serta 1-klik `Jilid1PorcelainBuilder`.
- [ ] **Opsional lanjutan `0.2.x`:** Tab Journal Catatan di menu Pause & transisi multi-scene asinkron untuk Jilid II dan III.

---

## `v0.3.0-alpha.3` — Asset Art 3D, Animasi, & Pencahayaan *(Status: Selesai — Custom 3D `.obj`, 512 PBR, Decal, Partikel, & GI Ready)*
- [x] **Model 3D Kustom & Environment:** 16 model `.obj` (Ampas, Aksa, Pengawas, Boneka Kain, Gumpalan Lidah, Gunting, Jarum, Senter, CRT TV, Lemari, Ranjang RS, Cermin, Pilar Marmer, Telepon, Generator) + 13 tekstur PBR `512×512` (Albedo + Normal Map) + Decal retakan/noda.
- [x] **Animasi Karakter & Viewmodel FPS:** `ProceduralCharacterAnimator` + `StalkerAnimatorBridge` + `StalkerAnimator.controller` + `FPSViewmodelController` (Senter, Gunting Bedah, Jarum Jahit, retak porselen, Tangan Gemetar).
- [x] **Partikel & Persiapan Baked Lighting:** Partikel debu melayang, percikan listrik/cahaya, *Reflection Probes*, & flag `ContributeGI`.

---

## `v0.4.0-alpha.4` → `v0.7.0-alpha.7` — Audio Desain Lengkap & Seamless *(Status: Selesai 100%)*
- [x] **57 File Audio `.wav` `44.1 kHz` Asli** (stereo seamless music dengan *circular reverb wrap* + foley one-shot).
- [x] **Suara Langkah per Permukaan (3 Variasi Anti-Repetisi):** `Concrete`, `Wood`, `Metal`, `Water`, `Mud`, dan `Marble` dengan penandaan otomatis `SurfaceMaterialTag`.
- [x] **`AudioMixer` + Reverb Zones + Low-Pass Lemari:** Auto-generator `HorrorAudioMixer.mixer` (`Master`, `SFX`, `Music`, `Ambience`), `AudioReverbZone` per ruangan/katedral, dan `PlayerAudioFilterController` (`AudioLowPassFilter` teredam di dalam lemari / tahan napas / 1 HP).
- [x] **Langkah 3D Musuh Dinamis:** `StalkerFootstepAudio` spasial 3D yang mendeteksi permukaan lantai di bawah kaki Ampas & Para Pengawas secara real-time dan di-route ke grup `SFX` di `AudioMixer`.

---

## `v0.8.0-beta.1` — Feature & Content Complete (Beta Pertama) *(Status: Selesai 100%)*
*Target: Semua chapter, ending, variasi puzzle, dan fitur aksesibilitas sudah lengkap.*
- [x] **Seluruh Chapter / Level Lengkap** dari tutorial alami (`TutorialHintTrigger`) hingga 3 ending + **Trilogy Main Menu Hub** (`TrilogyMainMenu.unity`) + loading screen asinkron (`SceneTransitionManager`).
- [x] **Variasi Objektif & Interaksi:** Puzzle **Keypad PIN 4-Digit** (`KeypadLockInteractable` + `KeypadUI`), kunci khusus, Fuse Box, Hold-to-Cut, Hold-to-Stitch, Resonansi Dinding Palsu, dan Ilusi Optik.
- [x] **Pengaturan Grafis Lengkap:** Resolusi layar, Fullscreen/Windowed, V-Sync, FPS Cap, Quality Preset, FOV Slider (`60°–100°`), dan **Kalibrasi Gamma/Brightness** live dengan panel uji kontras.
- [x] **Aksesibilitas & Remapping Kontrol:** Interactive Key Rebinding (`SaveBindingOverridesAsJson`), ukuran subtitel (`Kecil / Sedang / Besar`), dan toggle **Kurangi Camera Shake & Headbob**.

---

## `v0.8.0-beta.2` — Playtesting, Balancing, & Optimasi Performa *(Status: Selesai — Siap Sesi Blind Playtesting Eksternal)*
*Target: Menghilangkan rasa frustrasi, bug softlock, dan stutter FPS.*
- [x] **Infrastruktur Blind Playtesting Eksternal:** `PlaytestTelemetryLogger` otomatis (deteksi stuck/bingung, tombol penanda `[F8]`, ekspor laporan `.md` + `.json` ke `PlaytestReports/`) serta protokol uji 5–15 orang tanpa dibantu di `PLAYTESTING_GUIDE.md`.
- [x] **AI & Pacing Tuning:** Penyetelan kecepatan lari pemain vs `StalkerAI` (`5.10 m/s` + *chase ramp-up* `1.6s` + *anti-locker-camping guard*), `OverseerMannequinAI` (`4.65 m/s`), `PlayerVitals` (stamina & adrenaline burst), dan `AIDirector` (*16s grace period*, *18s nudge*, *hiding relief*).
- [x] **Optimasi URP Target Stabil 60+ FPS:** `SceneOptimizationTool` otomatis di semua builder (Static Occlusion Culling + bake, 2-tier `LODGroup` model 3D, GPU Instancing, budget light/shadow caster URP) dan `PerformanceProfilerHUD` real-time (FPS, Frametime, 1% Low FPS di `[F3]`).
- [x] **Save System Hardening:** Atomic write (`.tmp` → rotasi `.bak`), validasi SHA-256 checksum & koordinat, migrasi skema `v1 → v2`, auto-recovery `.bak`, dan self-test QA 1-klik (`QA: Run Save Corruption Recovery (.bak) Self-Test`).

---

## `v0.9.0-rc.1` — Release Candidate (Pra-Rilis) *(Status: Selesai — Siap Build `.exe` & Distribusi Steam/itch.io)*
*Target: Build final siap uji distribusi tanpa fitur baru.*
- [x] **Zero Blocker / Zero Softlock QA Pass & Build `.exe` 1-Klik:** `ReleaseCandidateBuildTool` (`RC QA: Run Full 5-Scene Pre-Release Audit` → `RC_QA_REPORT.md` + `Build Standalone Windows (.exe) — Release Candidate`) dan `CrashSafetyGuard` global untuk log crash standalone.
- [x] **Credits, Splash Screen, & Warning Screen:** `T_StudioLogo_Splash.png` (`1024×512`) + `T_AppIcon.png` (`512×512`), urutan boot Splash Logo fade → Peringatan Fotosensitif (dengan toggle cepat *Kurangi Camera Shake*) → Main Hub → Auto-Scrolling Credits.
- [x] **Integrasi Platform (Steam & itch.io):** `PlatformServiceManager` (10 Achievement Trilogi + Steam Rich Presence siap pakai via `STEAMWORKS_NET` + backend lokal itch.io/Standalone) beserta `Distribution/.itch.toml`, `steam_appid.txt`, dan `BUILD_AND_RELEASE_GUIDE.md`.

---

## `v1.0.0` — Gold / Full Public Release *(Status: RILIS PENUH — Arsip Tag `v1.0.0`)*
*Target: Rilis resmi ke pemain.*
- [x] **Build Publik Final (`.exe` + `.zip`):** Menu 1-klik `Build Final Public Release (.exe + .zip) — v1.0.0 Gold` di `ReleaseCandidateBuildTool.cs` + `Distribution/package_release_zip.ps1`.
- [x] **Halaman Toko, Trailer & Media Promosi (`StorePage/`):** `STORE_PAGE_STEAM_ITCH.md`, `TRAILER_SCRIPT_90S.md`, `index.html` (Press Kit), Key Art + 3 Promo Screenshots di `StorePage/Media/`, serta perekam screenshot `[F12]`.
- [x] **Catatan Rilis Final & Arsip Tag `v1.0.0`:** `Distribution/RELEASE_NOTES_v1.0.0.md`, pembaruan penuh `CHANGELOG.md`/`README.md`/`GameVersion.cs`, dan arsip tag Git `v1.0.0` di GitHub.
- [ ] **Pasca-rilis (Opsional):** `v1.0.1` untuk hotfix cepat dari masukan pemain publik, `v1.1.0` untuk konten tambahan (Mode Nightmare / Speedrun Timer / Chapter DLC).

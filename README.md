# HorrorGameUnity — 3D First-Person Stealth Horror Framework (Unity 6 URP)

**Versi Saat Ini:** `v0.9.0-rc.1` *(RELEASE CANDIDATE — Standalone `.exe` Build & QA Audit, Splash/Warning/Credits, & Steam/itch.io Integration)*  
Lihat riwayat perubahan di [CHANGELOG.md](CHANGELOG.md), rencana rilis di [ROADMAP.md](ROADMAP.md), panduan build `.exe` & rilis Steam/itch.io di [Distribution/BUILD_AND_RELEASE_GUIDE.md](Distribution/BUILD_AND_RELEASE_GUIDE.md), protokol uji orang luar di [PLAYTESTING_GUIDE.md](PLAYTESTING_GUIDE.md), dan opsi tambah aset eksternal gratis di [FREE_ASSETS_GUIDE.md](FREE_ASSETS_GUIDE.md).

Proyek game horror **3D First-Person** untuk **Unity 6 (`6000.x`) + URP** yang mencakup **seluruh trilogi cerita & mekanik yang saling membalik**:
1. **Jilid I: Bengkel Porselen** (*Reverse-Horror* — ilusi upgrade & mutilasi diri)
2. **Jilid II: Para Penghuni Bawah Lantai** (*Survival-Empathy* — Anti-Upgrade, Ampas Pelindung, Para Pengawas)
3. **Jilid III: Rumah Tanpa Dinding** (*Horror of Nothingness* — Meta-UI White Erasure, Twist Inti Aksa, & 3 Ending termasuk True Ending *Retakan Emas / Kintsugi*)

---

## Cara Membuka & Memainkan (3 Langkah)

1. Buka **Unity Hub** → klik **Add > Add project from disk** → pilih folder:
   `d:\New Idea 2\HorrorGameUnity`
2. Buka dengan **Unity 6 (`6000.x`)** dan tunggu Unity menyelesaikan import paket (`URP`, `Input System`, `AI Navigation`).
   - *Catatan:* Jika muncul dialog untuk mengaktifkan **New Input System**, pilih **Yes**.
3. Di menu atas Unity Editor, klik **1 tombol utama**:
   - **`Tools > Horror Game > Build Full Trilogy + Main Hub (Beta 1-Click)`** *(otomatis membangun seluruh 5 scene & menyusun urutan Build Settings: `TrilogyMainMenu` → `Jilid I` → `Jilid II` → `Jilid III` → `Sandbox`!)*
4. Tekan **Play** dari `TrilogyMainMenu`!

---

## Kontrol (Keyboard+Mouse & Gamepad)

| Aksi | Keyboard + Mouse | Gamepad (Xbox / PS) |
|---|---|---|
| Gerak | `W A S D` / Panah | `Left Stick` |
| Lihat / Mengintip | `Mouse` | `Right Stick` |
| Lari (Sprint) | Tahan `Left Shift` | Tekan `L3` (toggle) |
| Jongkok (Stealth) | `Left Ctrl` atau `C` | `B` / `Circle` |
| Interaksi / Sembunyi / Keluar | `E` | `X` / `Square` |
| Senter (ON / OFF) | `F` | `Y` / `Triangle` |
| Pilih Slot Inventory (1–6) | `1`–`6` atau `Scroll` | `D-Pad Left/Right` atau `LB` |
| Pakai Item Terpilih (Baterai/Medkit) | `Klik Kanan` atau `Q` | `RB` |
| Pause / Tutup Catatan | `Esc` | `Start` |
| Debug Telemetry AI & 60+ FPS Profiler | `F3` | — |
| Penanda Laporan Blind Playtest | `F8` | — |

---

## Sistem yang Sudah Rampung

- **First-Person Controller & Stealth (`FirstPersonController`, `NoiseSystem`):** Walk, Sprint (Stamina + suara keras), Crouch (hitbox rendah + cek langit-langit + langkah senyap), Headbob, limp saat HP kritis, dan knockback saat terkena serangan.
- **3-Hit Health + Stamina (`PlayerVitals`):** Bertahan hingga 3 serangan (regenerasi pelan di luar bahaya + Medkit), layar merah + camera shake + jeda recovery musuh agar tetap ada kesempatan kabur dramatis, serta jumpscare kamera saat 0 HP.
- **Senter dengan Baterai (`FlashlightController`):** Toggle ON/OFF, baterai berkurang, efek berkedip saat < 20%, isi ulang via Baterai; menyalakan senter memperluas jarak & kecepatan deteksi Stalker AI.
- **Tempat Sembunyi (`HidingSpot`, `PlayerHidingController`):** 5 lemari besi dengan animasi pintu & kamera mengintip terbatas. Jika Stalker melihat Anda masuk lemari, ia akan datang menarik Anda keluar!
- **Sight & Sound Stalker AI + AI Director (`StalkerAI`, `AIDirector`):**
  - Patroli NavMesh, kerucut pandang + raycast dinding + deteksi senter, pendengaran 3D dengan redaman dinding, buka pintu otomatis, dan pencarian area saat kehilangan jejak.
  - **AI Director** (ala *Alien: Isolation*) dengan 3 fase (`BuildTension` → `PeakPressure` → `ReliefCooldown`) untuk menjaga ketegangan tetap hidup tapi adil.
- **Inventory 6-Slot & Catatan Cerita (`InventorySystem`, `ItemData`, `NoteData`):** Berbasis `ScriptableObject` agar cerita & item baru bisa langsung ditambah lewat Inspector.
- **Objektif Kabur Generator (`FuseBoxObjective`, `ExitDoor`):** Cari 3 Sekring (Fuse) → pasang ke Fuse Box di Ruang Generator → aktifkan generator (menimbulkan suara keras yang langsung memancing Stalker!) → lampu darurat hidup & Pintu Keluar Selatan terbuka.
- **Save/Checkpoint Otomatis (`SaveSystem`, `CheckpointTrigger`):** Menyimpan progres ke JSON (`Application.persistentDataPath/horror_checkpoint_save.json`).
- **Audio Prosedural + Atmosfer URP (`ProceduralAudioLibrary`, `HorrorAudioManager`, `HorrorAtmosphereController`):** Sintesis audio built-in (detak jantung dinamis dekat musuh, drone kejaran, langkah, klik senter, engsel pintu/lemari, generator, growl, hurt, jumpscare) + URP Vignette/Film Grain/Chromatic Aberration.

---

## Cara Menambahkan Cerita & Aset Nanti

1. **Menulis Cerita & Catatan:** Klik aset `Note_01_Arrival`, `Note_02_Generator`, `Note_03_Warning` di `Assets/HorrorFramework/Data/` atau buat baru via klik kanan `Create > Horror Game > Note Data`.
2. **Menambah Item Baru:** Klik kanan `Create > Horror Game > Item Data`, lalu daftarkan ke `Item Registry` di komponen `InventorySystem` pada objek `Player`.
3. **Mengganti Audio Prosedural dengan Rekaman Asli:** Pilih `GameSystems` → komponen `HorrorAudioManager` → isi slot `AudioClip` pada `Library`. Slot yang diisi otomatis menggantikan audio prosedural.
4. **Mengganti Visual Greybox:** Ganti mesh anak pada `StalkerEnemy`, `LevelGeometry`, `Locker_*`, dan `Pickup_*` dengan model 3D pilihan Anda tanpa perlu mengubah script gameplay.

# Rumah Tanpa Dinding — Trilogi Horor Psikologis (`v1.0.0` Gold)

![Rumah Tanpa Dinding — Official Key Art](StorePage/Media/KeyArt_RumahTanpaDinding.png)

**Versi Saat Ini:** `v1.0.0` *(GOLD — Full Public Release)*  
**Engine:** Unity 6 (`6000.x`) + Universal Render Pipeline (URP) + New Input System + AI Navigation  
**Platform:** PC Windows 64-bit (Standalone `.exe`, itch.io, & Steam Ready)

> **Tautan Penting:**  
> [Catatan Rilis Final `v1.0.0`](Distribution/RELEASE_NOTES_v1.0.0.md) · [Halaman Toko Steam & itch.io](StorePage/STORE_PAGE_STEAM_ITCH.md) · [Naskah Trailer 90s](StorePage/TRAILER_SCRIPT_90S.md) · [Press Kit HTML](StorePage/index.html) · [Panduan Build `.exe` & Distribusi](Distribution/BUILD_AND_RELEASE_GUIDE.md) · [Panduan Blind Playtesting](PLAYTESTING_GUIDE.md) · [Changelog](CHANGELOG.md) · [Roadmap](ROADMAP.md)

---

## Galeri Trilogi (3 Jilid — 3 Mekanik yang Saling Membalik)

| Jilid I: Bengkel Porselen (*Reverse-Horror*) | Jilid II: Para Penghuni Bawah Lantai (*Survival-Empathy*) | Jilid III: Rumah Tanpa Dinding (*Kintsugi & 3 Ending*) |
|---|---|---|
| ![Jilid I](StorePage/Media/Shot01_Jilid1_BengkelPorselen.png) | ![Jilid II](StorePage/Media/Shot02_Jilid2_KatedralPutih.png) | ![Jilid III](StorePage/Media/Shot03_Jilid3_RetakanEmas.png) |
| Memotong rasa malu dengan Gunting Bedah untuk "upgrade" palsu yang memutihkan ruangan sambil menggerogoti kemanusiaan Nara. | Menjahit kembali cacat (*Anti-Upgrade*: tangan gemetar & mata berair) untuk mendeteksi dinding palsu dan bertahan dari Para Pengawas. | Bertahan dari *Prosedur Putih* yang menghapus warna, suara, dan UI permainan—menuju 3 akhir cerita (*Putih*, *Hitam*, atau *Retakan Emas*). |

---

## Cara Membuka, Memainkan, & Build `.exe` Publik Final (Unity 6)

1. Clone repositori ini (`git clone https://github.com/EF1L1M/Project-First-Horror.git`) dan buka foldernya lewat **Unity Hub** dengan **Unity 6 (`6000.x`)**.
   - Jika diminta mengaktifkan **New Input System**, pilih **Yes**.
2. Di menu atas Unity Editor, jalankan secara berurutan:
   - **`Tools > Horror Game > Build Full Trilogy + Main Hub (Beta 1-Click)`** *(membangun seluruh 5 scene, navmesh, AudioMixer, Occlusion Culling, LOD Group, & Build Settings otomatis)*
   - **`Tools > Horror Game > RC QA: Run Full 5-Scene Pre-Release Audit`** *(memastikan zero blocker / zero missing script)*
   - **`Tools > Horror Game > Build Final Public Release (.exe + .zip) — v1.0.0 Gold`** *(menghasilkan `RumahTanpaDinding.exe` + `RumahTanpaDinding_v1.0.0_Windows64.zip` siap unggah ke GitHub Releases / itch.io / Steam!)*

---

## Kontrol (Keyboard+Mouse & Gamepad — Dapat Di-Remap Penuh)

| Aksi | Keyboard + Mouse | Gamepad (Xbox / PS) |
|---|---|---|
| Gerak | `W A S D` / Panah | `Left Stick` |
| Lihat / Mengintip | `Mouse` | `Right Stick` |
| Lari (Sprint) | Tahan `Left Shift` | Tekan `L3` (toggle) |
| Jongkok (Stealth) | `Left Ctrl` atau `C` | `B` / `Circle` |
| Interaksi / Sembunyi / Hold Potong & Jahit | `E` | `X` / `Square` |
| Senter (ON / OFF) | `F` | `Y` / `Triangle` |
| Tahan Napas (Jilid II) | `Space` | `LT` / `L2` |
| Penglihatan Air Mata (Jilid II & III) | `V` | `R3` |
| Pilih Slot Inventory (1–6) | `1`–`6` atau `Scroll` | `D-Pad` atau `LB` |
| Pakai Item Terpilih (Baterai/Medkit) | `Klik Kanan` atau `Q` | `RB` |
| Pause / Pengaturan | `Esc` | `Start` |
| Profiler AI & 60+ FPS | `F3` | — |
| Penanda Laporan Blind Playtest | `F8` | — |
| Tangkap Screenshot Resolusi Penuh | `F12` | — |

---

## Ringkasan Arsitektur Produksi (`v1.0.0` Gold)

- **86 Skrip C# Modular** (`Assets/HorrorFramework/Scripts/`): Core, Input, Player, Inventory, Interaction (termasuk Keypad PIN 4-Digit), AI (`StalkerAI` + `AIDirector` + `OverseerMannequinAI`), Audio, Atmosphere URP, Story Jilid I–III, UI, Platform (Steamworks/itch.io), dan Editor Builders.
- **16 Model 3D `.obj` + 15 Tekstur PBR & Branding `.png`:** Model karakter, properti, alat FPS, normal map `512×512`, decal transparan, logo splash studio, dan ikon aplikasi.
- **57 File Audio `.wav` `44.1 kHz` Seamless:** Musik dengan *circular reverb wrap* tanpa jeda, 3 variasi langkah anti-repetisi × 6 permukaan, `AudioMixer`, `AudioReverbZone`, `AudioLowPassFilter` lemari, dan langkah 3D dinamis musuh.
- **Performa 60+ FPS & Save `.bak` Anti-Korup:** Static Occlusion Culling, LOD Group 2-tier, GPU Instancing, budget bayangan URP, atomic save `.tmp → .bak → .json` + SHA-256, `CrashSafetyGuard`, dan 10 Achievement Trilogi.

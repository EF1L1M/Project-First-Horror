# Panduan Build Standalone `.exe`, QA Pra-Rilis, & Distribusi Steam / itch.io (`v0.9.0-rc.1`)

Dokumen ini memandu proses build final `.exe` standalone Windows 64-bit, verifikasi QA bebas *softlock*/*crash*, serta publikasi ke **itch.io** maupun **Steam**.

---

## 1. Membangun & Mengaudit Release Candidate (`.exe`) di Unity 6
1. Buka proyek `d:\New Idea 2\HorrorGameUnity` di **Unity 6 (`6000.x`)**.
2. Pastikan seluruh 5 scene terbaru sudah dibangun:
   - **`Tools > Horror Game > Build Full Trilogy + Main Hub (Beta 1-Click)`**
3. Jalankan audit QA otomatis lintas 5 scene:
   - **`Tools > Horror Game > RC QA: Run Full 5-Scene Pre-Release Audit`**
   - Menghasilkan laporan lengkap `RC_QA_REPORT.md` (cek zero missing scripts, NavMesh, Occlusion Culling, pintu/lemari, branding, dan save `.bak`).
4. Bangun file `.exe` standalone 64-bit:
   - **`Tools > Horror Game > Build Standalone Windows (.exe) — Release Candidate`**
   - Hasil build otomatis muncul di: `Builds/Windows_v0.9.0-rc.1/RumahTanpaDinding.exe` (lengkap dengan ikon `T_AppIcon.png`, `.itch.toml`, dan `README_PLAYER.txt`).

---

## 2. Checklist QA Full Playthrough di Build `.exe` Standalone
Jalankan `RumahTanpaDinding.exe` langsung dari Windows Explorer (di luar Unity Editor) dan uji:
- [ ] **Boot Sequence:** Studio Splash Logo fade mulus (bisa di-skip) → Layar Peringatan Fotosensitif (toggle cepat *Kurangi Camera Shake* berfungsi) → Main Hub (`Platform: Standalone PC | Trofi: 0/10`).
- [ ] **Jilid I → Jilid II → Jilid III:** Main penuh dari Prolog Cermin Retak sampai Credits tanpa *softlock* dan tanpa crash (cek folder `%USERPROFILE%\AppData\LocalLow\Porselen Studio\Rumah Tanpa Dinding\CrashLogs\` harus kosong!).
- [ ] **Save & Recovery `.bak`:** Keluar di tengah chapter → buka ulang `.exe` → tombol **Lanjutkan Checkpoint Terakhir** di Main Hub langsung memuat scene dan posisi terakhir.
- [ ] **Settings & Aksesibilitas:** Uji ubah Resolusi, Fullscreen/Windowed, V-Sync, FOV, Gamma Calibration, Ukuran Subtitel, dan Remap Tombol lalu restart `.exe` (pengaturan harus tetap tersimpan).
- [ ] **Credits & Trofi:** Buka layar **Kredit** (auto-scroll lancar) dan pastikan Trofi bertambah saat menamatkan jilid/ending.

---

## 3. Publikasi ke itch.io (Via ZIP atau Butler CLI)
Folder `Builds/Windows_v0.9.0-rc.1/` sudah menyertakan `.itch.toml` otomatis!
- **Cara Manual:** Zip seluruh isi folder `Builds/Windows_v0.9.0-rc.1/` lalu unggah di dashboard proyek itch.io dan centang platform **Windows**.
- **Cara Cepat via Butler CLI:**
  ```bash
  butler push "Builds/Windows_v0.9.0-rc.1" <username-itch>/rumah-tanpa-dinding:windows --userversion 0.9.0-rc.1
  ```

---

## 4. Integrasi Steamworks (Steam PC)
`PlatformServiceManager.cs` sudah siap dengan **10 Steam Achievements** (`ACH_MIRROR_CREATED` hingga `ACH_SURVIVOR_NO_DEATH`) dan **Steam Rich Presence** otomatis per chapter:
1. Unduh **Steamworks.NET** (`com.rlabrecque.steamworks.net`) via Unity Package Manager (`Add package from git URL`: `https://github.com/rlabrecque/Steamworks.NET.git?path=/com.rlabrecque.steamworks.net`).
2. Ganti angka `480` di `Distribution/steam_appid.txt` dengan **AppID Steamworks** resmi Anda.
3. Di Unity `Project Settings > Player > Other Settings > Scripting Define Symbols`, tambahkan:
   ```
   STEAMWORKS_NET
   ```
4. Daftarkan 10 API Name achievement berikut di dashboard Steamworks Partner → *Stats & Achievements*:
   - `ACH_MIRROR_CREATED`, `ACH_JILID1_COMPLETE`, `ACH_FIRST_STITCH`, `ACH_SECRET_BEHIND_THRONE`, `ACH_JILID2_COMPLETE`, `ACH_MEMORY_KEEPER`, `ACH_ENDING_WHITE`, `ACH_ENDING_BLACK`, `ACH_ENDING_KINTSUGI`, `ACH_SURVIVOR_NO_DEATH`.
5. Build ulang via **`Tools > Horror Game > Build Standalone Windows (.exe) — Release Candidate`** lalu unggah depot menggunakan **SteamPipe (`steamcmd`)**.

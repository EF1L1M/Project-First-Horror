# Rumah Tanpa Dinding — Catatan Rilis Final `v1.0.0` (Gold Public Release)

**Tanggal Rilis:** 23 Desember 2026  
**Pengembang:** Porselen Studio  
**Engine:** Unity 6 (`6000.x`) + Universal Render Pipeline (URP) + New Input System + AI Navigation  
**Platform:** PC Windows 64-bit (Standalone / itch.io / Steam Ready)

---

## Selamat Datang di Rilis Penuh `v1.0.0`!

**Rumah Tanpa Dinding** resmi dirilis sebagai **trilogi horor psikologis orang pertama lengkap**—memuat seluruh perjalanan Nara dari usia 10 hingga 20 tahun melintasi tiga jilid dengan mekanik gameplay yang saling membalik, audio 3D seamless, optimasi stabil 60+ FPS, sistem save anti-korup, dan 3 akhir cerita.

---

## Ringkasan Konten & Fitur Utama `v1.0.0`

### 1. Trilogi Penuh dalam Satu Aplikasi (4 Chapter + Main Hub)
- **`TrilogyMainMenu`:** Studio Splash Logo (fade-in/out & skippable), Layar Peringatan Fotosensitif dengan toggle cepat *Kurangi Camera Shake*, Lanjutkan Checkpoint Terakhir, Pilih Chapter, Pengaturan Lengkap, Status Platform & Trofi (`X/10`), dan Auto-Scrolling Credits.
- **Jilid I: Bengkel Porselen (*Reverse-Horror*):** Prolog Cermin Retak (*Susun Wajah Baru*), Gunting Bedah, 3 Manifestasi Rasa Malu (*Gumpalan Lidah*, *Boneka Kain Basah* Hold-to-Cut `3.5s`, *Bayangan Anak Kecil* crouch stealth), Keypad PIN Dapur (`1016`), Ilusi Upgrade (*bleaching* + piano + saturasi memudar), adegan kunci *Pelukan yang Salah* + Lampu Sorot Aksa, Pengkhianatan Porselen Lantai 3, dan Epilog Dasar Lubang.
- **Jilid II: Para Penghuni Bawah Lantai (*Survival-Empathy*):** Jarum Jahit Besar, mekanik *Anti-Upgrade* (*Tangan Gemetar* pendeteksi Dinding Palsu & *Mata yang Menangis* pembuka *Tear Vision* `[V/R3]` untuk Ilusi Optik Aksa), Ampas sebagai pelindung & pengorbanan gerbang cahaya, Katedral Putih dengan **Para Pengawas** pendeteksi emosi (Tahan Napas `[Space/LT]`), Jendela Mata, *foreshadowing* rahasia Jilid III, Api Putih, dan Epilog Retakan Realitas Ruang Kelas.
- **Jilid III: Rumah Tanpa Dinding (*Horror of Nothingness*):** Kamar Kos + Telepon, **Meta-UI White Erasure (*Prosedur Putih*)**, Lorong Kampus Tanpa Wajah & 3 Jangkar Ingatan, Bangsal Rumah Sakit + ECG + Lumpur Hitam & momen menenangkan Ampas, Keypad PIN Perawat (`2010`), Twist Ruang di Balik Takhta (Aksa 10 tahun), Pertarungan Cermin Terakhir, serta **3 Ending**: *Putih*, *Hitam*, dan True Ending ***Retakan Emas (Kintsugi)*** di mana dinding & atap meluruh menjadi langit pagi terbuka.

### 2. Visual 3D PBR, Audio 3D Seamless & Performa 60+ FPS
- **Visual:** 16 model 3D kustom (`.obj`), 13 tekstur PBR `512×512` (Albedo + Normal Map + Decal retakan/noda/Kintsugi), `ProceduralCharacterAnimator` + `StalkerAnimatorBridge`, FPS Viewmodel (Senter, Gunting, Jarum), partikel debu/percikan, Reflection Probes, dan flag `ContributeGI`.
- **Audio Seamless 44.1 kHz:** 57 klip `.wav` asli dengan *circular reverb wrap* tanpa klik/jeda, 3 variasi anti-repetisi per permukaan langkah (`Concrete`, `Wood`, `Metal`, `Water`, `Mud`, `Marble`), `HorrorAudioMixer` (`Master/SFX/Music/Ambience`), `AudioReverbZone`, `AudioLowPassFilter` di dalam lemari, dan langkah 3D dinamis musuh.
- **Optimasi 60+ FPS:** Static Occlusion Culling otomatis, 2-tier `LODGroup`, GPU Instancing, budget bayangan URP per preset Quality, dan profiler real-time (`[F3]`) yang menampilkan FPS rata-rata & 1% Low FPS.

### 3. Pengaturan Lengkap, Aksesibilitas, Save `.bak`, & Platform
- **Grafis & Aksesibilitas:** Resolusi, Fullscreen/Windowed, V-Sync, Batas FPS, Quality Preset, FOV (`60°–100°`), Kalibrasi Gamma live (`-0.8..+1.4 EV`), remapping tombol interaktif (Keyboard+Mouse & Gamepad), ukuran subtitel (`Kecil/Sedang/Besar`), dan mode **Kurangi Camera Shake & Headbob**.
- **Save Anti-Korup (`v2`):** Atomic write (`.tmp` → `.bak` → `.json`), checksum SHA-256, validasi koordinat/vitals, dan pemulihan otomatis dari `.bak`.
- **Integrasi Steam / itch.io & QA:** 10 Achievement Trilogi + Steam Rich Presence (`PlatformServiceManager`), `CrashSafetyGuard`, `PlaytestTelemetryLogger` (`[F8]`), penangkap screenshot `[F12]`, serta 1-Klik **Build Final Public Release (`.exe` + `.zip`)**.

---

## Cara Mengunduh & Memainkan
- **Pemain (Build `.exe`):** Unduh `RumahTanpaDinding_v1.0.0_Windows64.zip` dari halaman Release / itch.io, ekstrak, lalu jalankan `RumahTanpaDinding.exe` (disarankan memakai headphone).
- **Developer (Unity 6):** Clone repo ini (`git checkout v1.0.0`) → buka di **Unity 6 (`6000.x`)** → jalankan **`Tools > Horror Game > Build Full Trilogy + Main Hub (Beta 1-Click)`** → **`Tools > Horror Game > Build Final Public Release (.exe + .zip) — v1.0.0 Gold`**.

# Naskah & Storyboard Official Launch Trailer (90 Detik) — *Rumah Tanpa Dinding* (`v1.0.0`)

Panduan produksi trailer resmi 90 detik (`1920×1080`, `60 FPS`) yang langsung memanfaatkan scene Unity 6 dan file audio asli di `Assets/HorrorFramework/Audio/WAV/`.

---

## Aset Audio Trailer (Sudah Tersedia di Proyek)
- `0:00 – 0:24` → `MUS_PianoSoft.wav` (lembut, melankolis, menipu)
- `0:24` → `SFX_ScissorSnip.wav` + `SFX_DistantBang.wav` (pemutus irama mendadak!)
- `0:25 – 0:48` → `MUS_ChaseDrone.wav` + `SFX_Heartbeat.wav` + `SFX_LockerCreak.wav`
- `0:49 – 1:08` → `MUS_MechanicalChoir.wav` + `SFX_OverseerAlarm.wav` + `SFX_WhiteFire.wav`
- `1:09 – 1:14` → `SFX_MirrorShatter.wav` (keheningan total 1 detik sesudahnya)
- `1:15 – 1:30` → `MUS_KintsugiWarm.wav` (hangat, katarsis, penutup judul)

---

## Shot-by-Shot Storyboard

| Timecode | Scene Unity | Visual & Gerakan Kamera | Teks Layar / VO Subtitel | Audio Cue |
|---|---|---|---|---|
| **0:00–0:08** | `TrilogyMainMenu` | Logo *Porselen Studio* fade-in → kamera perlahan mendekati Cermin Retak di kegelapan dengan partikel debu melayang. | *"Semua orang ingin menjadi sempurna."* | `MUS_PianoSoft.wav` (fade-in) |
| **0:08–0:16** | `Jilid1_BengkelPorselen` (Prolog & Lantai 1) | POV Nara di depan Cermin Kamar Mandi; pilihan wajah muncul; potongan cepat ke TV tabung berkedip di Ruang Tamu. | **JILID I: BENGKEL PORSELEN** | `SFX_TvStatic.wav` pelan |
| **0:16–0:24** | `Jilid1_BengkelPorselen` (Babak 1) | Gunting Bedah berkilat di viewmodel FPS; ruangan berubah dari dinding berjamur menjadi putih bersih berkilau. | *"Buang rasa malumu. Rasakan ringannya."* | `MUS_PianoSoft.wav` naik → `SFX_ScissorSnip.wav` |
| **0:24–0:34** | `Jilid1_BengkelPorselen` (Babak 2 & 3) | **HARD CUT KE GELAP!** Lengan pucat Ampas muncul di lorong; pemain berlari masuk lemari besi dan mengintip lewat celah saat Ampas lewat perlahan. | *"Tapi sesuatu di bawah lantai tidak pernah benar-benar mati."* | `SFX_DistantBang.wav` → `MUS_ChaseDrone.wav` + `SFX_LockerCreak.wav` + `SFX_Heartbeat.wav` |
| **0:34–0:44** | `Jilid1_BengkelPorselen` (Babak 4) | Tangan porselen Nara retak di depan Cermin Raksasa Lantai 3; Aksa menarik tuas lantai; kamera jatuh bebas ke kegelapan. | *"Tinggal satu cacat terakhir: dirimu sendiri."* | `SFX_PitFallWet.wav` + `SFX_PadlockEcho.wav` |
| **0:44–0:55** | `Jilid2_ParaPenghuniBawahLantai` (Babak 1 & 2) | POV di gorong-gorong gelap & kolam air asin; Jarum Jahit Besar di tangan kanan; efek kamera sedikit bergetar saat mendeteksi Dinding Palsu & *Tear Vision* menyingkap pintu tersembunyi. | **JILID II: PARA PENGHUNI BAWAH LANTAI** / *"Jahit kembali lukamu."* | `SFX_StitchThread.wav` + `SFX_ResonanceHum.wav` |
| **0:55–1:06** | `Jilid2_ParaPenghuniBawahLantai` (Babak 3 & 4) | Aula megah **Katedral Putih** tanpa bayangan; Para Pengawas manekin tanpa wajah bergerak patah-patah; semburan Api Putih menyapu pilar marmer. | *"Tahan napasmu. Jangan tunjukkan perasaan."* | `MUS_MechanicalChoir.wav` + `SFX_OverseerAlarm.wav` + `SFX_WhiteFire.wav` |
| **1:06–1:14** | `Jilid3_RumahTanpaDinding` (Babak 1 & 4) | Gelombang Putih menghapus warna & elemen HUD menjadi kotak putih kosong; montase cepat menuju Cermin Terakhir di Titik Nol → **CERMIN PECAH!** | **JILID III: RUMAH TANPA DINDING** | `SFX_EcgBeep.wav` → `SFX_MirrorShatter.wav` → *1 detik sunyi* |
| **1:14–1:24** | `Jilid3_RumahTanpaDinding` (Kintsugi) | Garis emas Kintsugi menyala di seluruh dinding retak; dinding & atap meluruh perlahan membuka langit pagi yang cerah dan berawan. | *"Runtuhkan dindingnya. Jadilah utuh kembali."* | `MUS_KintsugiWarm.wav` |
| **1:24–1:30** | Title Card | Key Art `KeyArt_RumahTanpaDinding.png` dengan logo judul **RUMAH TANPA DINDING — TRILOGI PENUH (v1.0.0)** + badge Steam / itch.io / PC Windows. | **TERSEDIA SEKARANG DI PC (STEAM & ITCH.IO)** | Tail `MUS_KintsugiWarm.wav` fade-out |

---

## Tips Rekam Cepat dari Unity 6
1. Buka setiap scene di Unity 6 dan matikan HUD debug (jangan tekan `F3`).
2. Gunakan **OBS Studio** (`1920×1080`, `60 FPS`, CBR `16000 kbps`) atau **Unity Recorder** (`com.unity.recorder`).
3. Untuk screenshot diam resolusi tinggi dari dalam game, tekan **`F12`** kapan saja saat Play Mode (atau klik **`Tools > Horror Game > Store Media: Capture High-Res Screenshot (1920x1080)`** di Editor) — gambar otomatis tersimpan ke `StorePage/Media/InGame/`.

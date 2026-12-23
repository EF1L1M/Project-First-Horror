# Panduan Blind Playtesting Eksternal (`v0.8.0-beta.2`)

Dokumen ini adalah protokol standar untuk menguji **Rumah Tanpa Dinding (Jilid I–III)** oleh **5–15 orang luar tanpa dibantu sama sekali** (*blind playtesting*), agar kita bisa menemukan titik bingung, ketidakadilan AI, bug *softlock*, atau penurunan FPS sebelum naik ke `v0.9.0-rc.1`.

---

## 1. Aturan Emas Blind Playtesting (Untuk Moderator)
1. **Jangan memberi petunjuk arah atau puzzle** meskipun pemain tampak bingung selama 1–2 menit. Amati apa yang membuat mereka bingung (pencahayaan? teks objektif? tata letak pintu?).
2. **Minta pemain bicara keras (*Think-Aloud Protocol*):** *"Ceritakan saja apa yang sedang kamu pikirkan saat bermain—tidak ada jawaban salah, yang diuji adalah gamenya, bukan kamu."*
3. **Biarkan telemetri bekerja otomatis:** Game sudah dilengkapi `PlaytestTelemetryLogger` yang mencatat lokasi *stuck*, kematian, kejaran, serta FPS rata-rata & 1% Low ke folder `PlaytestReports/`.
4. **Beritahu hanya 1 tombol ekstra untuk penguji:** Tekan **`F8`** kapan saja jika menemukan bug, bingung arah, terasa terlalu sulit/tidak adil, atau terasa patah-patah (lag). Tombol `F3` menampilkan profiler AI & 60+ FPS bila moderator ingin mengecek performa.

---

## 2. Langkah Persiapan Uji Coba
1. Buka Unity 6 → jalankan **`Tools > Horror Game > Build Full Trilogy + Main Hub (Beta 1-Click)`**.
   - Proses ini otomatis membakar **Static Occlusion Culling**, memasang **LOD Group**, mengaktifkan **GPU Instancing**, dan menempelkan `PerformanceProfilerHUD` + `PlaytestTelemetryLogger` ke semua chapter.
2. (Disarankan) Build standalone `.exe` melalui `File > Build Profiles` agar penguji bermain di luar Unity Editor tanpa gangguan UI Editor.
3. Siapkan headphone (wajib agar audio 3D langkah musuh, reverb, dan bisikan Ampas bekerja optimal).

---

## 3. Cara Mengumpulkan Laporan Otomatis
Setiap kali sesi chapter selesai (*Victory*, *Game Over*, atau *Quit*), game otomatis membuat dua file laporan di:
- **Windows:** `%USERPROFILE%\AppData\LocalLow\<CompanyName>\HorrorGameUnity\PlaytestReports\`
  - `playtest_<NamaScene>_<Timestamp>.md` *(mudah dibaca langsung)*
  - `playtest_<NamaScene>_<Timestamp>.json` *(untuk agregasi data)*

Kumpulkan file `.md` dari setiap penguji lalu evaluasi metriknya terhadap target kelulusan RC di bawah.

---

## 4. Target KPI Kelulusan menuju `v0.9.0-rc.1`
| Metrik | Target Lulus | Tindakan Jika Belum Tercapai |
|---|---|---|
| **Penyelesaian tanpa dibantu** | ≥ 85% penguji tamat per jilid | Perjelas kontras cahaya / *leading lines* & petunjuk catatan di titik `STUCK_OBJECTIVE` |
| **Softlock / Terjebak Permanen** | **0 kasus** | Periksa log `STUCK_AREA_LOOP` & posisi pintu/lemari |
| **Kematian per Chapter (Rata-rata)** | 0 – 3 kali (menegangkan tapi adil) | Sesuaikan `chaseSpeed`, `chaseRampDuration`, atau `safeTimeBeforeNudge` di `StalkerAI` / `AIDirector` |
| **Performa Stabil 60+ FPS** | Rata-rata ≥ 60 FPS, 1% Low ≥ 50 FPS | Turunkan jumlah *shadow-casting lights* atau perketat `LODGroup` cull height |
| **Integritas Save `.bak`** | 100% lolos tes korup | Jalankan `Tools > Horror Game > QA: Run Save Corruption Recovery (.bak) Self-Test` |

---

## 5. Kuesioner Singkat Pasca-Main (5 Pertanyaan untuk Penguji)
1. **Navigasi:** Di bagian mana kamu sempat bingung harus ke mana atau harus melakukan apa?
2. **Kejaran & AI:** Saat dikejar Ampas / Para Pengawas, apakah terasa menegangkan dan adil, atau terasa mustahil kabur?
3. **Kenyamanan Visual & Audio:** Apakah gelapnya pas setelah kalibrasi Gamma? Apakah kamera/guncangan membuat pusing?
4. **Dampak Cerita:** Pada momen mana twist cerita (Jilid I / II / III) paling terasa mengena atau justru terlewat?
5. **Bug & Kelancaran:** Apakah ada momen FPS drop, suara terputus, atau interaksi yang tidak merespons?

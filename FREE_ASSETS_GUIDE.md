# Panduan Aset 3D, Tekstur PBR, & Audio Foley 100% Gratis (CC0 / Royalty-Free)

Proyek ini sudah memiliki **Tekstur PBR Prosedural + Normal Map**, **FPS Viewmodel Tangan/Alat**, **Stalker Animator Bridge + Generator Controller**, serta **Slot Override Audio per Permukaan** sehingga Anda bisa mengganti tampilan & suara kapan saja dengan aset 3D/audio gratis tanpa perlu mengubah script!

---

## 1. Model Karakter 3D Rigged & Animasi Gratis (Mixamo — Gratis 100%)

Gunakan **[Mixamo](https://www.mixamo.com/)** (gratis dengan akun Adobe, bebas komersial):

| Karakter di Trilogi | Rekomendasi Model Gratis (Mixamo / Sketchfab CC0) | Animasi Gratis untuk `StalkerAnimator.controller` |
|---|---|---|
| **Ampas** (Jilid I–III) | Mixamo: *Parasite L Starkie* / *Mutant* / *Vampire A Lusth* (tambahkan material gelap/jahitan) | `Idle` → *Zombie Idle*, `Walk` → *Zombie Walk*, `RunChase` → *Zombie Run*, `Attack` → *Zombie Attack / Reach*, `PullFromLocker` → *Grab*, `Jumpscare` → *Scream* |
| **Aksa** (Sosok Sempurna) | Mixamo: *Remy* / *Y Bot* (material porselen putih mengilap) | *Standing Idle*, *Walking*, *Pull Lever* |
| **Para Pengawas** (Manekin Tanpa Wajah) | Mixamo: *X Bot* / *Ch36* (setelan jas gelap + kepala putih polos) | *Walk*, *Fast Run* (script `OverseerMannequinAI` otomatis membuat geraknya patah-patah!) |
| **Aksa Kecil / Bayangan Anak** | Mixamo: *AJ* / *Timmy* (skala `0.65`) | *Terrified / Crouching Idle* |
| **Tangan FPS (Viewmodel)** | Unity Asset Store gratis: *FPS Hands Low Poly* / *Starter Assets FPS* | Pasang sebagai child `FPS_Viewmodel`, isi slot `Custom Rig Root` di `FPSViewmodelController`. |

### Cara Pasang Model 3D Rigged dalam 3 Langkah:
1. Di Unity, klik **`Tools > Horror Game > Generate Default Stalker Animator Controller`** → membuat `Assets/HorrorFramework/Animations/StalkerAnimator.controller`.
2. Buka `StalkerAnimator.controller`, lalu drag klip animasi `.fbx` gratis dari Mixamo (set Animation Type = **Humanoid**) ke 6 state: `Idle`, `Walk`, `RunChase`, `Attack`, `PullFromLocker`, `Jumpscare`.
3. Drag prefab karakter `.fbx` Anda menjadi child dari **`Ampas_Stalker` / `Ampas_Companion` / `Overseer_Left`**, pasang `StalkerAnimator.controller` di komponen `Animator`-nya. **`StalkerAnimatorBridge` akan otomatis menyembunyikan kapsul placeholder dan menggerakkan animasi 3D Anda!**

---

## 2. Environment 3D & Properti Ruangan Gratis (CC0)

- **[Poly Haven (CC0)](https://polyhaven.com/models):** Furnitur realistis PBR gratis (meja, kursi, lampu, pintu, lemari, rak, cangkir kopi, telepon) — langsung format `.fbx`/`.blend` dengan tekstur PBR lengkap!
- **[Quaternius (CC0)](https://quaternius.com/):** Paket *Horror Props*, *Hospital Pack* (ranjang rumah sakit & monitor ECG untuk Jilid III Babak 2!), dan *Classroom Pack* (ruang kelas Jilid II Epilog!).
- **[Kenney Assets (CC0)](https://kenney.nl/assets):** Paket *Furniture Kit* & *Retro Urban Kit* (TV tabung, pintu, pipa gorong-gorong).
- **[Unity Asset Store (Free Filter)](https://assetstore.unity.com/):** Cari *"Horror Corridor Free"*, *"Abandoned Hospital Free"*, atau *"Modular Interior Free"*.

---

## 3. Tekstur PBR Fotografi & Decal Gratis (CC0)

- **[AmbientCG (CC0)](https://ambientcg.com/)** & **[Poly Haven Textures (CC0)](https://polyhaven.com/textures):**
  - Cari: *Plaster Mold / Damaged Concrete* (Rumah Pikiran Jilid I), *Old Wood Planks* (Lantai 1), *White Marble* (Bengkel Porselen & Katedral Putih), *Wet Mud / Ground* (Labirin Bawah Lantai Jilid II), *Cracks / Grunge Decals* (retakan porselen).
  - Cukup ganti tekstur pada material di `Assets/HorrorFramework/Materials/` (`_BaseMap` & `_BumpMap`).
- **Baked Lighting:** Seluruh tembok/lantai sudah otomatis ditandai `ContributeGI`. Setelah mengganti model/tekstur, buka **`Window > Rendering > Lighting`** → klik **`Generate Lighting`** untuk baked lightmap yang dramatis dan ringan di FPS!

---

## 4. Audio Foley & SFX Horror Gratis (CC0 / Royalty-Free)

- **[Sonniss GDC Game Audio Bundle (Gratis, Royalty-Free)](https://sonniss.com/gameaudiogdc):** Ribuan rekaman foley profesional (langkah kaki kayu/beton/air/lumpur/marmer, pintu berderit, gembok, gunting, pecahan kaca, ambience).
- **[Freesound.org (Filter License: Creative Commons 0)](https://freesound.org/):** Detak jantung, isakan tangis, bisikan, monitor ECG rumah sakit, hujan.

### Cara Pasang Audio Asli:
Pilih objek **`GameSystems`** di Hierarchy → komponen **`HorrorAudioManager`** → buka **`Library`**:
- Isi **`Wood Steps`**, **`Metal Steps`**, **`Water Steps`**, **`Mud Steps`**, **`Marble Steps`** dengan array `.wav` foley langkah kaki asli.
- Isi slot **`Piano Soft`**, **`Mechanical Choir`**, **`Child Sob`**, **`Mirror Shatter`**, **`Heartbeat`**, dll. Slot mana pun yang diisi otomatis menggantikan audio prosedural bawaan!

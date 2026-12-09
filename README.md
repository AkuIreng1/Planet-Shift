# 🌌 Gravity Shift: Planet Eco-Reactor
### *Stellar Alignment & Planetary Decoding — Virtual Reality Educational Game*

![Unity](https://img.shields.io/badge/Unity-6.5%20(6000.5.10f1)-black?style=for-the-badge&logo=unity)
![Platform](https://img.shields.io/badge/Platform-Meta%20Quest%20Standalone%20(Android)-blue?style=for-the-badge&logo=meta)
![XR](https://img.shields.io/badge/XR-OpenXR%20%26%20XRI-purple?style=for-the-badge)
![Language](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp)

**Gravity Shift: Planet Eco-Reactor** adalah prototipe aplikasi pembelajaran astronomi interaktif berbasis **Virtual Reality (VR)** untuk perangkat **Meta Quest Standalone**. Alih-alih sekadar menghafal tata surya lewat diagram 2D, pemain terjun langsung ke ruang kosmos $360^\circ$ menggunakan **Cosmic Gravity Gauntlets** untuk menarik Matahari dan menyusun delapan planet ke lintasan orbitnya secara berurutan, mempelajari fakta astronomi holografik, mengerjakan kuis evaluasi, serta meraih bonus **Kristal Energi Kosmik**.

---

## 👨‍🚀 Tim Pengembang (Kelompok 1)

| No | Nama Mahasiswa | NRP | Peran & Fokus Kontribusi |
| :-: | :--- | :---: | :--- |
| **1** | **Achmad Farid Maulana** | `5125521005` | Perancangan PRD, Dokumentasi & Sistem Gameplay |
| **2** | **Kenzou El Phillio Marvelouse** | `5125521014` | Integrasi Unity XR, *Cutscene* Kabin ISS & *Airlock*, Sistem Orbit & Audio |
| **3** | **Muhammad Renuki Koesworo** | `5125521029` | Desain UI Hologram, Aset 3D & Evaluasi Pengujian |

* 🎓 **Program Studi:** D3 Teknologi Multimedia Broadcasting — Departemen Teknologi Multimedia Kreatif
* 🏛️ **Institusi:** Politeknik Elektronika Negeri Surabaya (PENS) PSDKU Lamongan (2026)
* 👩‍🏫 **Dosen Pengampu:** Evianita Dewi Fajrianti, S.Tr.T., M.Tr.T.

---

## 🎮 Alur Permainan (*End-to-End User Flow*)

1. **🛰️ Menu Utama di Kabin ISS (`Menu Utama` Scene)**
   * Pemain berada di dalam kabin Stasiun Luar Angkasa Internasional (`ISS_Cabin_Environment`) menghadap antarmuka hologram (`MainMenuCanvas`) dengan opsi **Start**, **Settings**, **Credits**, dan **Quit** (disertai dialog konfirmasi).
   * Interaksi tombol menggunakan *XR Ray Interactor* dan tombol *Trigger* pada kontroler VR lengkap dengan efek suara *hover* dan *click*.
2. **🚪 Cutscene Transisi Pintu Airlock**
   * Saat tombol **Start** ditekan, menu disembunyikan, terjadi jeda pelepasan segel tekanan (*airlock unlock*), kedua daun pintu (`Airlock_Door_Left` & `Airlock_Door_Right`) bergeser terbuka secara dramatis, lalu pemain melayang keluar kabin menuju ruang kosmos diiringi *fade-out* audio *ambiance* `deep space` menuju *scene* **`Planet Shift`**.
3. **☀️ Tutorial Kontrol & Penempatan Matahari**
   * Pemain mempelajari kontrol dasar **Cosmic Gravity Gauntlets** (*arahkan retikel → tahan Trigger untuk menarik objek dengan tractor beam → lepaskan Trigger pada slot*).
   * Matahari ditarik dan dikunci pada *anchor* pusat tata surya, memunculkan panel fakta Matahari serta delapan lintasan orbit kosong.
4. **🪐 Penyusunan Delapan Planet (Merkurius – Neptunus)**
   * **✅ Penempatan Benar:** Planet *snap* ke slot orbit, slot menyala **cyan/hijau**, audio `planet_orbit_lock_correct` berbunyi, HUD progres bertambah (`+1/8`), dan panel fakta holografik planet muncul.
   * **❌ Penempatan Salah:** Planet ditolak kembali ke posisi awal, slot menyala **merah/amber**, audio `wrong_orbit_reject` berbunyi, dan **Smart Hint** muncul otomatis setelah 2 kali kesalahan pada slot yang sama.
5. **🧠 Kuis Evaluasi & 💎 Bonus Kristal Kosmik**
   * Setelah seluruh planet tersusun (`8/8`), panel kuis pilihan ganda muncul berdasarkan fakta astronomi yang telah dipelajari.
   * Setelah kuis selesai, layar hasil menampilkan **Skor Akhir**, **Ketepatan Jawaban**, model 3D **Kristal Energi Kosmik**, serta tombol **Ulangi (*Retry*)** (reset penuh *state* sesi) dan **Kembali ke Menu**.

---

## 🛠️ Spesifikasi Teknis & Arsitektur Proyek

### Lingkungan Pengembangan
* **Game Engine:** Unity `6.5` (`6000.5.10f1`)
* **XR SDK:** XR Interaction Toolkit (XRI) & OpenXR Plugin
* **Target Build:** Android / Meta Quest Standalone (Target performa `72 FPS`)
* **Asset Management:** Git Large File Storage (`Git LFS`) untuk aset 3D (`.glb`, `.fbx`), tekstur, dan audio.

### Daftar Skrip C# Utama (`Assets/Scripts/`)
* **Menu & Transisi Kabin:** `ISSMenuCutsceneController.cs`, `MainMenuManager.cs`, `MainMenuVisualEnhancer.cs`, `ISSMenuNavigation.cs`, `CloseButtonHandler.cs`, `GameplayEntryTransition.cs`
* **Mekanik Gravitasi & Orbit:** `GravityTractor.cs`, `OrbitalSlot.cs`, `PlanetOrbitLineManager.cs`, `GravityShiftAudio.cs`
* **Antarmuka Hologram & Progres:** `PlanetLayer3DViewer.cs`, `HologramPageSlider.cs`, `HologramSciFiTheme.cs`, `HologramSoundTrigger.cs`, `HologramUIHelper.cs`, `PlanetProgressUI.cs`, `ObjectiveUIManager.cs`
* **Evaluasi & Kuis:** `PlanetQuizManager.cs`

---

## 📂 Struktur Direktori Repositori

```text
Planet-Shift/
├── Assets/
│   ├── 3D_Asset/          # Model 3D ISS Cabin, Space Ship Hallway, Solar System, Astronaut Glove, Milky Way
│   ├── Prefab/            # Prefab lingkungan, kristal energi kosmik, shader hologram, dan klip audio
│   ├── Scenes/            # Scene utama: "Menu Utama.unity" dan "Planet Shift.unity"
│   ├── Scripts/           # Seluruh skrip logika C# permainan
│   └── XRI/               # Profil konfigurasi XR Interaction Toolkit & XR Device Simulator
├── Packages/              # Daftar dependensi package Unity (manifest.json)
├── ProjectSettings/       # Konfigurasi proyek, Input System, OpenXR, dan Android Build Settings
├── .gitattributes         # Pelacakan file aset besar menggunakan Git LFS
└── .gitignore             # Pengecualian folder cache Unity (Library, Temp, Builds)

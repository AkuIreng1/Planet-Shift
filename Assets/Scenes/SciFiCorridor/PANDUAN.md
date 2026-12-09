# Sci-Fi Corridor → Unity

## Isi paket
- `Corridor.obj` – 23 bagian mesh koridor (dinding, lantai, langit-langit, pipa, pintu, dll.) dengan posisi asli dari file .blend.
- `Textures/` – tekstur asli per bagian + peta `*_MS.png` (Metallic di R, Smoothness di A) yang sudah dikonversi dari Roughness.
- `Editor/SciFiCorridorBuilder.cs` – skrip yang membuat material dan merakit koridor.

## Langkah
1. Salin folder `SciFiCorridor` ke dalam `Assets/` proyek Unity (jadi `Assets/SciFiCorridor/...`).
2. Tunggu import selesai (tekstur besar, bisa beberapa menit).
3. Menu **Tools > Sci-Fi Corridor > Build Corridor**.
4. Objek `SciFi_Corridor` muncul di Hierarchy (Left, Right, FloorCeiling, Door).

## Pengaturan
Di bagian atas skrip: `ModuleCount` = jumlah modul (tiap modul 8 unit, memanjang ke sumbu +Z).

## Cara rakitnya
- Sisi kiri = bagian dinding asli; sisi kanan = cermin sisi kiri terhadap tengah langit-langit.
- Lantai dan langit-langit lebih panjang dari 8 unit, jadi disusun dengan panjangnya sendiri (tidak saling tumpang tindih).
- Pilar di tiap sambungan modul, pintu di ujung awal koridor.

## Catatan
- Material pakai URP Lit (otomatis pakai Standard jika bukan URP). Material tanpa tekstur (logam gelap, lampu biru, panel putih) memakai warna dari file .blend.
- Jika bump terlihat terbalik pada tekstur `*_Normal.png` (bukan `_OpenGL`), centang **Flip Green Channel** di import setting tekstur itu.
- Kabel (Catenary) dan `Tubo pilar` berupa kurva Blender, jadi tidak ikut diekspor.
- `Pared cerrada` dan `Ventana` ada di file tetapi tidak dipakai otomatis karena letaknya di luar koridor; tarik dari `Corridor.obj` jika ingin dipakai.
- Tambahkan lampu/baked lighting sendiri; bahan emisif biru dan putih sudah siap.

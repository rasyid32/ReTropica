# ReTropica - Camera Reference Analysis

**Phase 1B · 25 November 2026 · Proposed sampai diuji pada Phase 2B**

Sumber visual utama adalah screenshot pengguna **Screenshot 2026-11-25 102247.png**, berukuran 1392 × 793 px. Analisis ini memisahkan bentuk yang terlihat, interpretasi satu frame, dan parameter awal yang diusulkan. Arah kamera mengikuti [ReTropica-GDD](../Design/ReTropica-GDD.md) dan brief Phase 1B.

## Pembacaan gambar

| Aspek | Observasi pada screenshot | Implikasi Proposed untuk ReTropica |
| --- | --- | --- |
| Sudut pandang dan elevasi | Permukaan jalan dan puncak tajuk terlihat luas. Sisi batang, batu, dan volume kanopi masih terlihat. Garis horizon ada di luar bingkai. Ini adalah pandangan tinggi dan miring. | Pertahankan sudut dari atas yang memperlihatkan permukaan pijakan serta sisi akar, bangunan, dan tebing. |
| Proyeksi | Massa vegetasi di tepi dekat tampak besar, sedangkan gugus jauh menipis dalam ukuran. Sebagian aset dapat berbeda ukuran. Satu frame tidak membuktikan proyeksi, nilai lensa, atau posisi kamera asli. | Bandingkan perspektif moderat dan orthographic menggunakan tinggi karakter di layar yang sebanding. |
| Framing pemain | Karakter berada sekitar tengah layar. Jika dihitung kasar dari puncak topi ke kaki, tingginya sekitar 8–9% frame. Lebarnya sekitar 3%. Bayangannya berada terpisah dari siluet karakter. | Karakter kecil tetap terbaca dengan satu aksen warna, bentuk kepala jelas, dan bidang tanah yang relatif lapang di sekitarnya. |
| Skala karakter dan lingkungan | Pohon dominan tampil beberapa kali lebih tinggi dari karakter di layar. Tajuk, rumpun semak, dan batu membentuk tiga tingkatan ukuran yang membuat area terasa seperti miniatur. | Pertahankan dominasi tajuk besar di sisi jalur. Gunakan gulma, pakis, dan bebatuan sebagai pembanding skala dekat kaki. |
| Komposisi | Jalan hangat berkelok dari bingkai bawah ke ruang tengah. Ruang lapang di dekat karakter diselingi rumpun tepi dan jalur yang kembali terlihat di kejauhan. | Gunakan tepi jalan dan perubahan hamparan tumbuhan untuk mengarahkan mata ke posisi scan dan akses berikutnya. |
| Foreground dan background | Kanopi dekat terpotong di tepi bingkai, mengapit ruang bermain. Latar berisi massa tajuk kecil, dengan kontras detail lebih rendah dari area tengah. | Gunakan foreground sebagai bingkai di tepi. Letakkan player, rute, sasaran, dan warga bekerja pada lapisan tengah yang paling jelas. |
| Siluet dan kepadatan vegetasi | Tajuk gelap yang runcing berselang dengan tajuk lebih bulat. Massa kecil bergerombol di pangkal pohon dan berjeda di dekat jalur. | Ganti pohon dominan dengan tajuk tropis melebar, rumpun pisang dengan daun memanjang, dan akar tunjang mangrove. Pertahankan variasi tinggi dan celah memiliki fungsi. |
| Geometri organik dan karakter buatan tangan | Tajuk punya gugus daun bertumpuk dengan tepi melengkung, batang melebar ke pangkal, dan rumput terbaca sebagai rumpun berdaun. Detail dipilih pada siluet dan sambungan bentuk. | Bentuk ketidakteraturan besar terlebih dahulu. Tempatkan detail pada ujung daun, cabang, akar, dan pertemuan benda dengan tanah. |
| Distribusi warna | Hijau tua menguasai massa, hijau kekuningan muncul pada bidang terang, jalan jingga memberi bidang hangat yang luas, dan aksen merah karakter menarik mata. | Gunakan tanah oker dan hijau bertingkat dengan aksen terakota yang lebih tertahan. Sisakan warna mint untuk sinyal pemindai. |
| Tanah dan jalur | Tepi jalur melebur ke rumput dengan bentuk tidak rata. Jejak relief kecil dan kerikil jarang memberi skala. Permukaan tanah mendukung siluet karakter. | Pertahankan bagian tengah jalur tenang. Pakai transisi tanah lembap, rumput pendek, dan akar di tepi secara terarah. |
| Material | Kayu, tanah, batu, dan daun terbaca lewat warna besar, tepian lembut, dan pantulan tertahan. Detail tekstur mikro tidak dominan. | Gunakan material matte dominan, roughness sesuai bahan, dan variasi warna skala besar yang tetap terbaca saat kamera menjauh. |
| Pencahayaan dan bayangan | Pencahayaan hangat dengan arah matahari yang jelas. Bayangan pohon cukup kuat dan jatuh ke jalur, dengan sisi terang pada tajuk. | Pertahankan bayangan pengikat objek ke tanah. Gunakan ambient fill agar warga, jalur, dan tumbuhan tidak menyatu dalam gelap. |
| Depth of field | Sebagian area depan dan latar jauh tampak lebih lembut dari area pemain. Gambar tidak menunjukkan besarnya blur, parameter lensa, atau teknik pascaproses yang digunakan. | Baseline dengan DoF mati. Uji blur jauh ringan setelah jalur, karakter, sasaran, dan marker lolos pemeriksaan keterbacaan. |
| Keterbacaan | Jalur terang, jeda vegetasi, dan aksen karakter bekerja bersama. Tajuk yang memotong tepi juga menunjukkan potensi oklusi jika pola itu meluas ke tengah layar. | Atur ruang lewat komposisi level dulu. Cadangkan fade untuk kanopi tertentu dan pertahankan siluet penghalang scan yang sebenarnya. |

Satu frame tidak memperlihatkan gerak kamera, batas follow, variasi framing selama pemain berjalan, atau perilaku kanopi saat menutupi karakter. Angka cakupan karakter di atas adalah perkiraan visual pada gambar asli.

## Perbandingan proyeksi

| Kandidat | Kekuatan | Hal yang diuji |
| --- | --- | --- |
| Perspektif moderat | Perbedaan ukuran objek dekat dan jauh membantu kedalaman ruang. Bayangan dan perubahan skala menegaskan volume miniatur. | Awasi foreground yang membesar, perubahan skala saat beda elevasi, dan keterbacaan target di sisi layar. |
| Orthographic | Skala siluet konsisten dengan jarak kamera. Lebih mudah menyelaraskan kebutuhan ruang di jalur sempit. | Uji apakah pemisahan nilai warna, overlap, elevasi, dan parallax follow tetap memberi kedalaman yang cukup. |

**Proposed.** Mulai dari perspektif. Uji orthographic menggunakan **Orthographic Size 5,7 m** sebagai pembanding tinggi bidang pandang di titik fokus, dengan sudut dan rute yang sama. Samakan tinggi karakter di layar sebelum menilai kedua kandidat.

## Baseline kamera Proposed

| Parameter | Nilai awal dan definisi |
| --- | --- |
| Proyeksi dan FOV | Perspektif. FOV vertikal **34°**. Rentang uji awal **32–38°**. |
| Sudut | Pitch **47° turun dari horizontal**, yaw **32° dari +Z menuju +X**, roll **0°**. Rotasi tetap selama eksplorasi. |
| Jarak dan tinggi | **18,5 m** dari pivot bidik. Kamera sekitar **13,5 m** di atas pivot dengan jarak horizontal sekitar **12,6 m**. Pivot berada **0,65 m** di atas pijakan pemain. Kamera sekitar **14,2 m** di atas pijakan datar. |
| Follow offset | Dalam koordinat dunia, posisi kamera relatif ke pivot bidik sekitar **(-6,7, +13,5, -10,7) m**. Geser pivot **0,9 m** maju sepanjang arah kamera yang diproyeksikan ke lantai, agar lebih banyak jalur terlihat di atas pemain. |
| Follow damping | Nilai smooth time awal **0,25 detik** horizontal dan **0,35 detik** vertikal. Uji pembalikan arah, perubahan elevasi, dan penghentian gerak. |
| Posisi dan ukuran pemain | Pusat siluet di **47–53% lebar** dan **52–58% tinggi** frame dari tepi atas saat bergerak di area terbuka. Tinggi siluet **7–10% frame**, diukur dari kepala ke kaki tanpa bayangan. |
| Orientasi kontrol | WASD menggunakan sumbu kamera yang diproyeksikan ke permukaan horizontal. Kontrol tetap konsisten saat kamera mengikuti dan saat pemain berjalan di tanjakan. |
| Oklusi | Bentuk level menyediakan celah pandang. Untuk kanopi yang ditandai, gunakan fade lokal **0,15–0,25 detik** dengan histeresis pendek pada kemunculan kembali. Pisahkan kanopi dari batang. Siluet batu, tebing, dan collider penghalang scan tetap konsisten dengan feedback scan. |
| Depth of field | **Off** pada baseline. Kandidat A/B menggunakan URP Gaussian Far **Start 23 m**, **End 32 m**, dan **Max Radius 0,4**. Abaikan blur bila sasaran yang dapat dipindai atau marker kehilangan keterbacaan. [Unity URP - Depth of Field](https://docs.unity.com/en-us/engine/6000.3/manual/post-processing-and-full-screen-effects/urp/effect-list/depth-of-field-urp/volume-override-reference) |

Jarak dan offset saling berhubungan. Setel jarak atau FOV terlebih dahulu untuk mendapatkan ukuran pemain, lalu koreksi framing dengan offset. Pitch, yaw, dan proyeksi adalah usulan ReTropica, terpisah dari interpretasi gambar.

## Rencana validasi Phase 2B

1. Gunakan rute uji yang sama dari desa ke jembatan, belokan batu, dan celah akar mangrove. Rekam Game View perspektif serta orthographic di titik yang sama pada 1920 × 1080 dan 1280 × 720.
2. Ukur tinggi siluet dan letak pusat karakter. Periksa apakah pemain terlihat di tanjakan, saat berhenti, dan ketika berbelok.
3. Baca target dan marker pada jarak baseline **6 m**, lalu pindah melewati batu. Cocokkan tampilan penghalang dengan sinyal terhalang dan posisi alternatif.
4. Lalui sisi depan rumah, bawah kanopi, dan tepi tebing. Periksa pekerjaan warga, sumbu WASD, serta hilangnya dan munculnya kanopi tanpa berkedip.
5. Bandingkan DoF mati dan Gaussian ringan pada lintasan yang sama. Pertahankan setting yang menjaga keterbacaan dan biaya frame.

**TBD.** Proyeksi final, sudut final, aspect ratio tambahan, pengaturan batas kamera, ambang oklusi, dan apakah DoF layak dipakai pada build kompetisi.

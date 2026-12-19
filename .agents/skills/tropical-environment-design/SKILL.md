---
name: tropical-environment-design
description: Rancang layout pulau, komposisi, ekologi visual, rute pemain, keterbacaan scan, dan ruang kerja warga untuk zona tropis ReTropica.
---

# Tropical Environment Design

## Pemicu dan rujukan

Gunakan untuk desain pulau, level, jalur, landmark, vegetasi, atau penataan kondisi restorasi. Padukan dengan [retropica-art-direction](../retropica-art-direction/SKILL.md) untuk lembar konsep dan evaluasi visual. Padukan dengan [unity-gameplay-architecture](../unity-gameplay-architecture/SKILL.md) saat layout memerlukan collider scan, navigasi, atau akses runtime.

Baca [AGENTS.md](../../../AGENTS.md), bagian tantangan, daerah, dan progres pada [GDD](../../../Docs/Design/ReTropica-GDD.md), lalu [Art Direction](../../../Docs/Art/ReTropica-Art-Direction.md), [Camera Reference Analysis](../../../Docs/Art/ReTropica-Camera-Reference-Analysis.md), dan [Asset Production List](../../../Docs/Art/ReTropica-Asset-Production-List.md).

## Workflow

1. Petakan rute utama, posisi scan, landmark, jalur pulang, dan cabang pendek selama warga bekerja. Mulai dari desa–sungai–mangrove. Perlakukan hutan hujan, pesisir, serta dermaga sebagai perluasan yang mengikuti fase dan cakupan.
2. Hubungkan Limited Scan Radius, Scan Obstruction, dan Restoration Chain ke geometri yang terbaca. Tempatkan titik pandang alternatif serta rute yang terbuka setelah jembatan atau saluran pulih. Uji dari dua arah dan dari posisi sebelum akses terbuka.
3. Susun foreground sebagai bingkai, midground untuk gerak dan scan, dan background sebagai orientasi. Gunakan kelompok tajuk lebar, semak, dan penutup tanah sesuai substrat, kondisi air, cahaya, dan kebutuhan kamera.
4. Beri identitas zona. Desa punya rumah kayu, titik kumpul, dan petak bibit; sungai punya belokan dan batu; mangrove punya akar tunjang dan alur pasang. Gunakan layering tajuk untuk hulu dan pita pasir, pandan, atau kayu dermaga untuk pesisir sesuai konteks.
5. Periksa dua titik kerja terpisah dan jalur warga ke lokasi serta kembali. Sinkronkan secara desain peralihan Damaged, Restoring, dan Restored dengan ruang kerja, collider, dan akses.

## Persyaratan dan batas

- Gunakan karakteristik tropis Indonesia dan rujukan ekologi dalam Art Direction. Hindari pinus dominan dan variasi berbasis acak yang menghilangkan keterbacaan jalur.
- Utamakan ruang mata kamera sebelum memakai fade. Penghalang yang terlihat dan layer scan harus menjelaskan kegagalan yang sama. Pelihara pijakan serta jalur navigasi warga di antara dekorasi.
- Greybox dapat memakai primitives. Untuk aset final, pilih kit buatan Blender dan evaluasi ulang ketika tata letak berubah.

## Validasi dan selesai

- [ ] Pemain dapat mengenali landmark, posisi awal scan, penyebab terhalang, pendekatan lain, dan jalur yang berubah setelah pemulihan.
- [ ] Kamera menjaga pemain, scan target, dan warga terbaca. Rute NPC dan dua titik kerja diuji, atau diberi status belum diuji bila hanya konsep.
- [ ] Layout menjelaskan urutan lokasi, batas vertical slice, kit yang bisa dipakai ulang, dan bukti review sesuai fase.

Jika posisi scan bertabrakan dengan oklusi, atur celah, elevasi, atau anchor sebelum menyesuaikan baseline lensa. Jika rute warga buntu, uji ulang titik pendekatan, lebar jalur, dan collider. Catat pengecualian yang perlu diputuskan pada fase terkait.

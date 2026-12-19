# ReTropica · Handover rigging Phase 6E

Mulai rigging dari salinan [source modeling Phase 6D](C:/gamedev/ReTropica/ArtSource/Blender/Characters/Phase-6D/ReTropica_Characters_6D.blend). Source memakai Blender −Y ke depan, Z ke atas, satu unit per meter, dan pivot model di tanah. Mesh hasil impor menghadap −Z lokal di Unity. Pemasangan pada gameplay root +Z memakai rotasi lokal Y 180°.

## Hierarki visual dan neutral pose

Setiap collection memakai `RT_Char_<ID>_Body`, `RT_Char_<ID>_Clothing`, dan `RT_Char_<ID>_Hair`. Unity memakai tiga renderer di bawah root prefab `RT_Char_<ID>`. Body berisi kepala, detail wajah, tangan, anggota badan, dan pakaian dasar. Clothing berisi pakaian lapis luar, alas kaki, dan beberapa aksesori. Hair berisi massa rambut dan aksesori kepala. Tas tetap memakai prefab tersendiri. Gunakan A-pose yang tersimpan sebagai rest pose awal.

| Model | Fokus rigging dan pose uji |
| --- | --- |
| Player | Bahu dan siku untuk memindai. Uji dua strap, pemasangan tas, dan kontak tangan dengan scanner. |
| Worker01 | Topi jerami dan lapisan lengan. Uji pandangan, kontak palu, dan tumit. |
| Worker02 | Ikat kepala dan simpul. Uji rotasi badan dan genggaman garu. |
| Worker03 | Lebar bahu, pinggul, dan apron. Uji membungkuk dan jongkok ringan. |
| Worker04 | Siluet ramping dengan rambut jambul dan kain silang. Uji membawa alat serta berbalik arah. |
| Villager01 | Kepang panjang dan blus berlapis. Uji clearance pada bahu dan saat melambai. |
| Villager02 | Sanggul dan blus silang. Uji sudut pinggul dan lipatan saat duduk. |
| Villager03 | Topi lebar dan rompi. Uji clearance tangan di sekitar brim ketika melambai. |
| Villager04 | Sanggul kelabu dan tunik. Uji kelim, paha, dan kontak dengan bangku. |
| Child01 | Lengan dan kaki lebih pendek serta kepala relatif besar. Uji langkah cepat dan pendaratan. |
| Child02 | Rambut bob dan pinafore. Uji ayun tangan, langkah, dan kelim saat bermain. |

Detail dimensi dan triangle count ada pada [dokumen produksi](C:/gamedev/ReTropica/Docs/Art/ReTropica-Character-Production.md). Collection menyimpan marker `Landmark_Pelvis`, `Anchor_Hand_L`, `Anchor_Hand_R`, dan `Anchor_Backpack`.

Scene kerja menyusun collection sebagai lineup di sekitar origin. Untuk ekspor ulang dari salinan, gunakan posisi objek Body atau objek Mesh peralatan sebagai offset lineup. Kurangi vektor tersebut dari lokasi seluruh objek dalam collection, termasuk empty attachment, sebelum ekspor. Ini mengembalikan origin ke tanah atau grip sambil mempertahankan posisi marker terhadap mesh.

## Hierarki tulang yang diusulkan

- Root → Hips → Spine → Chest → Neck → Head.
- Chest → Clavicle.L/R → UpperArm.L/R → LowerArm.L/R → Hand.L/R.
- Hips → UpperLeg.L/R → LowerLeg.L/R → Foot.L/R → Toe.L/R.
- Hand.R memiliki socket scanner atau alat. Hand.L memiliki socket tangan pendukung, tergantung pose kerja. Tambahkan tulang jari setelah kebutuhan genggaman terbukti.

Gunakan nama dan sumbu tulang yang konsisten untuk dewasa, dengan rest length mengikuti karakter. Anak memakai nama tulang yang sama dan template rest pose dengan panjang tungkai yang disesuaikan. Uji satu Avatar dewasa dan satu Avatar anak terlebih dahulu. Retarget satu klip jalan dan koreksi cadence, tinggi pelvis, serta kedua kontak kaki sebelum ekspor massal.

## Urutan pemeriksaan deformasi

1. Periksa loop tekuk pada bahu, siku, pergelangan, pelvis, lutut, dan leher. Uji lengan di atas kepala serta tekukan paha 90° pada pose duduk. Pertahankan tiga loop di siku dan lutut. Koreksi pole atau densitas hanya pada bagian yang runtuh saat diberi bobot.
2. Uji kontak telapak dan genggaman tertutup. Ibu jari merupakan pulau geometri yang dapat dibobot bersama tangan. Bila kontak alat memerlukan gerak jari mandiri, periksa kebutuhan sambungan dan pemisahan jari setelah pose uji.
3. Koreksi bobot apron, pinafore, dan tunik saat duduk. Jika diperlukan, pisahkan topi berdasarkan island dan ikat secara rigid ke kepala. Koreksi strap terhadap bahu dan beri kontrol tambahan pada kepang setelah menilai clipping.
4. Tempel `Grip_Point` pada socket tangan. Selaraskan `Work_Contact` dengan papan, dasar saluran, atau debris. Uji `Secondary_Grip` untuk garu dan sekop. Gunakan `Scan_Emission_Point` pada presentasi visual. Posisi dan perilaku `Scanner Anchor` gameplay tetap memakai prefab lama.
5. Uji Avatar humanoid, arah root, dan satu klip in-place pada Unity sebelum menerapkan tahap berikutnya ke seluruh cast.

## Pustaka animasi yang direncanakan

| Peran | Klip |
| --- | --- |
| Penjelajah | Idle, Walk, Scan, Holding Scanner, Scan Completion Feedback. |
| Pekerja | Idle, Walk, Carry Tools, Hammering, Raking, Picking Debris, Clearing Garbage, Completion Celebration, Returning to Village. |
| Warga perempuan | Idle, Walk, Look Around, Sit Down, Sitting Idle, Stand Up, Waving, Simple Daily Activity. |
| Anak | Playful Idle, Walk, Run, Playing Together, Small Playful Jump, Waving, Laughing Gesture. |

Pakai ulang Idle dan Walk dewasa bila kontak kaki cocok. Variasikan cadence atau titik mulai bila klip sama. Movement dan state tetap berasal dari gameplay ketika Animator di-cull. Phase 6D memeriksa mesh statis. Deformasi, bobot kulit, kompatibilitas Avatar, dan biaya animasi menunggu uji Phase 6E.

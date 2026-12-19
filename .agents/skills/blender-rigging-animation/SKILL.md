---
name: blender-rigging-animation
description: Rig, skin, dan animasikan player atau warga ReTropica di Blender, siapkan FBX animasi, dan validasi Unity Avatar serta Animator.
---

# Blender Rigging and Animation

## Pemicu dan rujukan

Gunakan saat membuat atau memperbaiki armature, skinning, deformasi, klip gameplay, atau kompatibilitas Avatar. Gunakan [blender-game-asset-modeling](../blender-game-asset-modeling/SKILL.md) untuk perbaikan mesh sebelum skinning dan [blender-unity-pipeline](../blender-unity-pipeline/SKILL.md) untuk handoff.

Baca [AGENTS.md](../../../AGENTS.md), bagian karakter dan rig pada [Art Direction](../../../Docs/Art/ReTropica-Art-Direction.md), standar rig/FBX pada [Visual Standards](../../../Docs/Art/ReTropica-Visual-Standards.md), serta bagian Community Restoration pada [GDD](../../../Docs/Design/ReTropica-GDD.md).

## Workflow

1. Cek skala, orientasi, pose netral, dan topologi bahu, panggul, siku, lutut, pergelangan, serta tangan. Benahi loop sebelum skinning jika pose uji menunjukkan lipatan yang runtuh.
2. Gunakan hierarki tulang, penamaan kiri/kanan, dan root yang konsisten. Evaluasi shared humanoid rig untuk proporsi yang sesuai. Pisahkan kontrol IK/FK dari tulang deformasi jika memakai control rig.
3. Jadikan automatic weights sebagai titik awal. Uji beberapa pose ekstrem dan kontak alat. Koreksi bobot manual, periksa normalisasi, clipping antarbagian, dan perpindahan weight yang bocor.
4. Utamakan Idle dan Walk yang dapat dipakai ulang; Scan untuk player; Carry Tools dan loop kerja untuk warga. Pilih Repairing, Digging, Planting, Clearing Debris, dan Completion sesuai aset dan zona. Gunakan antisipasi, follow-through, timing, dan perpindahan berat yang terbaca dari kamera kecil.
5. Bake klip yang diperlukan untuk FBX. Pisahkan gerak in-place dan root motion sesuai kebutuhan implementasi; pastikan kecepatan siklus jalan sesuai gerak karakter di Unity. Validasi satu sampel Avatar, bone mapping, root, klip, dan Animator sebelum membuat banyak variasi.

## Persyaratan dan batas

- Gunakan IK untuk kontak kaki dan alat bila membantu. Cek bahwa perpindahan IK/FK menjaga pose jika rig atau klip memakainya.
- Kontak tangan, ujung alat, tanah, dan target harus terbaca. Jaga transisi datang, mulai kerja, loop, lalu selesai. Gameplay memulai timer dari pekerjaan yang benar-benar dimulai, sebagaimana ditetapkan GDD.
- Jangan memasang Rigify atau add-on tambahan tanpa persetujuan. Hindari foot sliding, gerak kaku, clipping mesh, dan lipatan sendi yang tidak wajar.

## Validasi dan selesai

- [ ] Pose deformasi, kontak kaki, socket alat, dan loop diperiksa dari beberapa sudut serta kamera gameplay yang tersedia.
- [ ] Source rig, klip, dan pengaturan ekspor tercatat. Pemetaan Avatar, arah root, durasi klip, dan transisi Animator divalidasi setelah impor yang disetujui.
- [ ] Nyatakan terpisah pemeriksaan di Blender dan pemeriksaan di Unity. Lulus Blender belum membuktikan kompatibilitas Avatar.

Jika gerak meluncur, cocokkan cadence, panjang langkah, dan kecepatan runtime sebelum menambah variasi. Jika Avatar atau pose gagal setelah FBX, isolasi perbedaan sumbu, rest pose, bone mapping, dan bake pada satu klip. Pertahankan source rig untuk iterasi.

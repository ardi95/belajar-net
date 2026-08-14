# Project Rules

Gunakan file ini sebagai ringkasan cepat. Aturan detail dipisah ke folder `rules`.

## Prioritas Penting

- Wajib pakai MCP `Context7` saat butuh pembuatan kode yang bergantung pada library/API, langkah setup/konfigurasi, atau dokumentasi library/API.
- Saat memakai `Context7`, resolve Library ID dulu lalu ambil dokumentasi yang relevan sebelum implementasi.
- Jangan menjalankan aplikasi/server secara otomatis. Anggap user biasanya sudah menjalankannya; cukup jalankan build/test yang relevan kecuali user meminta hal lain.
- Untuk scope interview atau pair programming, prioritaskan struktur yang sederhana, konsisten, dan mudah dijelaskan. Jangan memaksakan arsitektur berat bila kebutuhan belum menuntut.
- Status code, bentuk validation error, pagination, dan dokumentasi API adalah kontrak penting project ini.
- Jika menambah endpoint atau flow baru, utamakan buat/update dokumentasi modul tersebut di folder `docs`.
- Jika perubahan menyentuh auth, session, cookie, CORS, callback URL, env, database schema, atau startup config: cek konsistensi config dan verifikasi test yang relevan.

## Index Rules

- `rules/01-general.mdx`
  Aturan umum coding, Context7, typing, async, logging, migration, dan maintainability.
- `rules/02-api-contract.mdx`
  Kontrak API penting: validation, status code, pagination, sorting, dan upload file.
- `rules/03-docs-and-frontend.mdx`
  Aturan dokumentasi API, Swagger/OpenAPI, dan sudut pandang frontend/integrator.
- `rules/04-runtime-and-environment.mdx`
  Aturan env, appsettings, Docker, auth/cookie/CORS lokal, dan runtime development.
- `rules/05-testing-and-verification.mdx`
  Kapan harus build/test, aturan smoke test, dan cara verifikasi runtime aktif.
- `rules/06-architecture.mdx`
  Tanggung jawab folder/layer dan struktur project yang cocok untuk fullstack .NET.

## Catatan

- File `AGENTS.md` ini tetap dipakai sebagai ringkasan cepat.
- Detail aturan harus dirujuk dari file `rules/*.mdx`.

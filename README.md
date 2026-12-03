# Laboratorul 4 — Catalog de cărți

Continuarea cumulativă a aplicației ASP.NET Core Razor Pages + EF Core din Lab 2 și Lab 3.

## Funcționalități Lab 4

- Selecție de editură în pagina Edituri; după selectare, sunt afișate cărțile editurii și autorii lor (`PublisherIndexData`).
- Proprietatea calculată `Author.FullName`, afișată în paginile relevante; este marcată `[NotMapped]`, deci nu cere modificarea schemei bazei de date.
- Sortarea cărților după titlu și autor, ascendent/descendent.
- Căutarea cărților după titlu, prenumele autorului sau numele autorului.
- Selecția unei categorii în pagina Categorii afișează toate cărțile asociate, cu titlul și autorul.
- Păstrează funcționalitățile cumulative Lab 2 și Lab 3: CRUD, selectarea categoriilor prin checkbox și relația many-to-many.

## Aplicare pe branch-ul corect

1. În repository-ul GitHub cu Lab 2 și Lab 3, fă commit pentru Lab 3 și creează branch-ul nou:

   ```bash
   git switch Laborator3
   git pull
   git switch -c Laborator4
   ```

2. Aplică fișierele din acest pachet peste proiectul existent. Păstrează fișierele din `Migrations/` deja generate pentru Lab 2 și Lab 3.
3. Deschide proiectul în Visual Studio 2026 și rulează aplicația. Lab 4 adaugă doar proprietăți calculate și interogări/pagini; nu adaugă coloane/tabele noi, deci nu este necesară o migrare nouă pentru Lab 4.
4. Testează:
   - Edituri → selectează o editură → verifică lista cărților și autorilor;
   - Cărți → apasă antetele Titlu/Autor pentru sortare ascendentă și descendentă;
   - Cărți → caută după titlu, prenume sau nume de autor;
   - Categorii → selectează fiecare categorie și verifică lista completă de cărți cu autori.
5. După testare, publică branch-ul:

   ```bash
   git add .
   git commit -m "Lab 4: related data, sorting and search"
   git push -u origin Laborator4
   ```

   În Moodle, trimite URL-ul repository-ului public; folosește un link direct către branch dacă activitatea sau instructorul îl cere explicit.

> Proiectul nu a putut fi compilat în mediul de generare, deoarece aici nu este instalat SDK-ul .NET. Dacă pornești de la un repository gol și folosești doar acest snapshot, generează migrarea inițială pentru întregul model înainte de `Update-Database`; nu crea migrare Lab 4 peste o bază Lab 3 deja actualizată.

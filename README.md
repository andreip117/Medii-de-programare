# Laboratorul 3 — Catalog de cărți

Aplicație cumulativă ASP.NET Core Razor Pages + Entity Framework Core pentru CRUD asupra tabelelor `Books`, `Authors`, `Publishers` și `Categories`. Aceasta este etapa de laborator 3, continuarea bazei Lab 2.

## Cerințe implementate

- Modelul `Book`: `ID`, `Title`, `AuthorID`/`Author`, `PublisherID`/`Publisher`, `Price` (`decimal(6, 2)`) și `PublishingDate`.
- Modelele `Author` și `Publisher`, fiecare cu relația către cărți.
- Paginile Index, Create, Details, Edit și Delete pentru Cărți, Autori, Edituri și Categorii.
- Selectoare pentru autor și editură în formularul de carte; editura este opțională.
- Validare pentru câmpurile obligatorii și pentru intervalul prețului.
- Relație many-to-many între `Book` și `Category`, prin entitatea de legătură `BookCategory`.
- Selectare de categorii cu checkbox în paginile Create/Edit ale cărților; categoriile apar în Index și Details.
- Ștergerea unui autor cu cărți asociate este blocată; la ștergerea unei edituri, cărțile rămân fără editură; ștergerea unei categorii elimină doar legăturile ei.

## Deschidere și inițializare în Visual Studio

1. Deschide `MediiProgramareLab2.csproj` în Visual Studio 2026 (workload **ASP.NET and web development**).
2. Verifică în `appsettings.json` conexiunea LocalDB. Dacă folosești alt server SQL Server, schimbă valoarea `DefaultConnection`.
3. Dacă pornești de la Lab 2, fă commit pentru etapa Lab 2, apoi creează branch-ul `Laborator3` (`git switch -c Laborator3`) înainte de a aplica schimbările Lab 3. Păstrează fișierele migration Lab 2 în proiect.
4. Deschide **Tools → NuGet Package Manager → Package Manager Console** și setează proiectul implicit la `MediiProgramareLab2`. Pentru continuarea unei baze Lab 2 existente rulează:

   ```powershell
   Add-Migration BookCategoryModif
   Update-Database
   ```

   Dacă folosești numai acest snapshot pe o bază goală, rulează `Add-Migration InitialCreate` în loc de `BookCategoryModif`, apoi `Update-Database`.

5. Datele demonstrative includ 3 categorii și 3 cărți. Cartea cu ID 1 are două categorii, iar celelalte au câte una. Verifică datele în aplicație; poți adăuga și altele din formulare.
6. Testează CRUD pentru toate entitățile. Editează o carte și schimbă checkbox-urile, creează o carte nouă cu cel puțin o categorie, apoi redeschide paginile Index/Details pentru a confirma persistența selecțiilor.
7. După testare, salvează și publică branch-ul:

   ```bash
   git add .
   git commit -m "Lab 3: book categories many-to-many"
   git push -u origin Laborator3
   ```

   Trimite în Moodle linkul repository-ului public; folosește link direct către branch numai dacă activitatea Moodle/instructorul cere explicit asta.

> Nu am putut compila proiectul în mediul de generare deoarece aici nu este instalat SDK-ul .NET. Migrarea pentru această etapă trebuie generată local cu PMC. Rulează pașii de mai sus în Visual Studio; dacă template-ul de pe calculatorul tău folosește alt target framework, aliniază `TargetFramework` și versiunile EF Core la versiunea instalată.

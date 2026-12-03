# Laboratorul 2 — Catalog de cărți

Aplicație ASP.NET Core Razor Pages + Entity Framework Core pentru CRUD asupra tabelelor `Books`, `Authors` și `Publishers`.

## Cerințe implementate

- Modelul `Book`: `ID`, `Title`, `AuthorID`/`Author`, `PublisherID`/`Publisher`, `Price` (`decimal(6, 2)`) și `PublishingDate`.
- Modelele `Author` și `Publisher`, fiecare cu relația către cărți.
- Paginile Index, Create, Details, Edit și Delete pentru toate cele trei entități.
- Selectoare pentru autor și editură în formularul de carte; editura este opțională.
- Validare pentru câmpurile obligatorii și pentru intervalul prețului.
- Ștergerea unui autor cu cărți asociate este blocată; la ștergerea unei edituri, cărțile rămân în baza de date fără editură.

## Deschidere și inițializare în Visual Studio

1. Deschide `MediiProgramareLab2.csproj` în Visual Studio 2026 (workload **ASP.NET and web development**).
2. Verifică în `appsettings.json` conexiunea LocalDB. Dacă folosești alt server SQL Server, schimbă valoarea `DefaultConnection`.
3. Deschide **Tools → NuGet Package Manager → Package Manager Console** și setează proiectul implicit la `MediiProgramareLab2`.
4. Rulează comenzile pentru baza de date Code First:

   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

5. Migrarea inițială include date demonstrative: 3 edituri (Humanitas, Nemira, Arthur), 2 autori și 2 cărți. Verifică-le în aplicație; poți adăuga și alte înregistrări din formulare.
6. Testează Create, Index, Details, Edit și Delete pentru fiecare entitate și verifică faptul că autorul/editura afișate sunt corecte.

> Nu am putut compila proiectul în mediul de generare deoarece aici nu este instalat SDK-ul .NET. Rulează pașii de mai sus în Visual Studio; dacă template-ul de pe calculatorul tău folosește alt target framework, aliniază `TargetFramework` și versiunile EF Core la versiunea instalată.

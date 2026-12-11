# Raamatukogu xUnit-testid

Testid kasutavad rakenduse `ILibraryServices` teenust ja EF Core InMemory andmebaasi. Iga test loob eraldi fixture'i, mille andmebaasi nimi sisaldab uut GUID-i; fixture lisab iga kord oma raamatud, lugeja ja aktiivse laenutuse ning sulgeb konteksti testi lõpus. Nii ei sõltu testid käivitamise järjekorrast ega pärisandmetest.

`GetCurrentlyBorrowedBooksAsync` tagastab aktiivse laenutusega raamatud, mitte `Loan`-kirjed. Seetõttu kontrollib vastav test, et aktiivselt laenutuses olev raamat leitakse ning tagastatud laenutusega raamatut tulemuses ei ole.

Käivita testid Visual Studio Test Explorerist või käsuga `dotnet test ShopTARpe25.TestProject.csproj`.

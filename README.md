# CCTVG Centrum Dowodzenia 6.1.1 PRO FIX — x86

**Status: kod i receptura budowania, nie gotowy instalator.** Bazą jest zapisany pakiet `CCTVG_6_0_PRO_AKTUALIZACJA_KOD.zip`, który sam powstał z wcześniejszego projektu desktop5. Nie potwierdzono tożsamości z binarnym `CCTVG_6_0_PRO_TEST_Setup_x86.exe`; nie nadpisuj działającej instalacji bez porównania i kopii. Należy sprawdzić, czy wersja TEST nie zawiera dodatkowych funkcji wymagających scalenia.

## Zmiany
- Jawny punkt wejścia `Main` z `[STAThread]` przed inicjalizacją Windows Forms; poprawka prawdopodobnej przyczyny `RPC_E_CHANGED_MODE (0x80010106)`.
- Jedno współdzielone zadanie inicjalizujące środowisko WebView2, ponowna próba po błędzie; brak blokującego oczekiwania na wątku UI. Po niepowodzeniu w AI Workspace użyj przycisku Odśwież. Nie wymusza czyszczenia profilu.
- Widok zakładek, dwóch oraz trzech stron WWW AI równocześnie; istniejący moduł AI przez API pozostawiono osobno. Logowanie dostawców może wymagać zwykłej przeglądarki; sesje w przeglądarce zewnętrznej i WebView2 nie są automatycznie wymienne.
- Zmiana malowania wolnej przestrzeni nagłówków kart oraz tła wyboru; efekt wizualny wymaga testu Windows.
- Tylko `win-x86`, `PlatformTarget=x86`, samodzielny runtime .NET, Inno Setup w 32-bitowym trybie instalacji. Weryfikacja PE32/I386 aplikacji, instalatora, CoreCLR i WebView2Loader podczas budowania. Brak wersji x64 w tym wydaniu. Instalator i aplikacja bez podpisu cyfrowego, dopóki nie zostanie podpisana autoryzowanym certyfikatem.
- Katalog danych lokalnych (`%LOCALAPPDATA%\CCTVG5`) i istniejące funkcje biznesowe niezmienione w źródle. Nie sprawdzono migracji z wersji TEST.

## Budowanie
1. Na maszynie Windows zainstaluj .NET 8 SDK oraz Inno Setup 6.3+; na docelowym komputerze potrzebny jest również Microsoft Edge WebView2 Runtime zgodny z systemem. Wymagany internet przy pierwszym przywracaniu pakietów NuGet, chyba że są już lokalnie dostępne.
2. Rozpakuj ZIP do zwykłego folderu. Uruchom `BUILD_X86.cmd` albo w PowerShell `./build-windows.ps1`. Przy blokadzie polityki skryptów użyj zaufanej procedury administratora, nie zmieniaj globalnych zabezpieczeń.
3. Po pomyślnej kompilacji powstanie `desktop5/out/CCTVG_6_1_1_PRO_FIX_Setup_x86.exe`. Skrypt wypisze SHA256; nie jest to podpis cyfrowy.
4. Zrób kopię katalogów danych i obecnej instalacji. Przed aktualizacją produkcyjną sprawdź na czystej 32-bitowej maszynie Windows 10 obsługiwanej przez .NET i WebView2. Następnie sprawdź aktualizację kopii instalacji TEST.

## Ograniczenia
W środowisku roboczym nie ma kompilatora .NET, Inno Setup ani Windows. Nie zweryfikowano kompilacji, logowania, renderowania, 4K, kompatybilności rzeczywistej wersji TEST ani wydajności. Nie uruchamiano dostarczonego instalatora. Nie zmieniano usług online ani danych klientów. 

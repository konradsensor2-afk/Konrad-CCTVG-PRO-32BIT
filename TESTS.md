# Plan i status kontroli 6.1.1 PRO FIX x86

Kontrole statyczne: XML projektu, RID i PlatformTarget, konfiguracja Inno, jawne Main/STA, trzy wywołania wspólnej inicjalizacji, obecność widoku trzech stron i przycisku ponowienia, zachowanie ścieżki danych i modułu API, integralność ZIP. Wyniki w `STATIC_CHECKS.txt`.

## Testy nieuruchomione — wymagają Windows
- Kompilacja .NET, pakowanie Inno, rzeczywiste PE32 plików wynikowych i hash.
- Instalacja na rzeczywistym 32-bitowym Windows 10 oraz uruchomienie na x64 Windows w trybie x86; brak WebView2 powinien zwrócić czytelny błąd, nie zawiesić programu.
- Pulpit, ChatGPT, Claude, Gemini i Google AI Studio: ładowanie; brak 0x80010106; nawigacja i odświeżanie; ponowienie po przerwanym połączeniu.
- Przełączenie zakładka → 2 → 3 → zakładka (także podczas ładowania); zachowanie sesji, brak duplikacji okien, logowanie zewnętrzne, wyjście z programu podczas inicjalizacji.
- Zachowanie CRM, kosztów, ustawień i danych przy aktualizacji kopii; porównanie z aktualną wersją TEST.
- Full HD/4K, 100/150/200% DPI, F10/F11, tryb nocny i pasy nagłówków; brak nieczytelnych lub niedostępnych elementów.
- API: wyłącznie z autoryzowanymi kluczami i świadomością odrębnych opłat, nie wykonywano żądań w tej sesji.

Bramka release: wszystkie obowiązkowe testy Windows muszą przejść, przed wydaniem należy zweryfikować zgodność ze źródłami faktycznej wersji TEST.

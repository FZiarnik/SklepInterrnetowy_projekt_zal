SKLEP INTERNETOWY – SPRZĘT NARCIARSKI

OPIS PROJEKTU
Projekt przedstawia aplikację internetową typu sklep internetowy, przeznaczoną do sprzedaży sprzętu narciarskiego, takiego jak narty, snowboardy, kaski, gogle oraz kijki narciarskie.
Aplikacja została wykonana w technologii ASP.NET Core MVC z wykorzystaniem Entity Framework Core oraz relacyjnej bazy danych SQL Server. Projekt został zaprojektowany zgodnie z architekturą MVC (Model–View–Controller).

WYKORZYSTANE TECHNOLOGIE
ASP.NET Core MVC  
Entity Framework Core  
SQL Server  
ASP.NET Core Identity (logowanie i role użytkowników)  
Razor Views  
REST API (CRUD)  

STRUKTURA PROJEKTU
Projekt składa się z następujących głównych elementów:

Folder Models:
Zawiera klasy reprezentujące dane przechowywane w bazie danych.
Najważniejsze modele:
- Product – produkt sklepu
- Category – kategoria produktu
- Order – zamówienie użytkownika
- OrderItem – pozycja zamówienia

Folder Controllers:
Zawiera kontrolery odpowiedzialne za logikę aplikacji.
- ProductsController – obsługa produktów
- CategoriesController – obsługa kategorii
- OrdersController – obsługa zamówień
- ProductsApiController – API CRUD dla produktów

Folder Views:
Zawiera widoki Razor odpowiedzialne za interfejs użytkownika.
- Views/Products – widoki produktów
- Views/Categories – widoki kategorii
- Views/Orders – widoki zamówień
- Views/Home – strona główna

Folder wwwroot:
Zawiera pliki statyczne, takie jak arkusze stylów CSS oraz obrazy.

OPIS STRUKTURY BAZY DANYCH

Tabela Categories:
Tabela przechowuje kategorie produktów.
Kolumny:
Id – klucz główny  
Name – nazwa kategorii  

Tabela Products:
Tabela przechowuje produkty dostępne w sklepie.
Kolumny:
Id – klucz główny  
Name – nazwa produktu  
Price – cena produktu  
Description – opis produktu  
ImageUrl – adres obrazka produktu  
CategoryId – klucz obcy do tabeli Categories  

Tabela Orders:
Tabela przechowuje zamówienia użytkowników.
Kolumny:
Id – klucz główny  
UserId – identyfikator użytkownika  
OrderDate – data złożenia zamówienia  

Tabela OrderItems:
Tabela przechowuje pozycje zamówień.
Kolumny:
Id – klucz główny  
OrderId – klucz obcy do tabeli Orders  
ProductId – klucz obcy do tabeli Products  
Name – nazwa produktu zapisana w momencie zakupu  
Quantity – ilość zamówionych sztuk  

ROLE UŻYTKOWNIKÓW

Administrator:
Administrator ma możliwość logowania się do systemu oraz zarządzania danymi sklepu.
Może dodawać, edytować i usuwać produkty oraz kategorie.
Administrator ma również dostęp do operacji CRUD poprzez API.

Użytkownik:
Użytkownik może zarejestrować konto, zalogować się do systemu, przeglądać produkty oraz składać zamówienia.
Po zalogowaniu użytkownik ma dostęp do listy swoich zamówień.

TWORZENIE UŻYTKOWNIKÓW
Użytkownicy mogą tworzyć konta poprzez formularz rejestracji dostępny na stronie.
Dodatkowo w aplikacji automatycznie tworzone są konta testowe:
- konto administratora admin@sklep.local pswd:Admin123!
- konto zwykłego użytkownika user@sklep.local pswd:User123!

DODAWANIE PRODUKTÓW
Produkty dodawane są przez administratora za pomocą formularza w panelu produktów.
Podczas dodawania produktu należy podać nazwę, cenę, opis, kategorię oraz opcjonalnie adres obrazka.

ZAMAWIANIE PRODUKTÓW
Zalogowany użytkownik może złożyć zamówienie, wybierając produkt oraz ilość.
Po zatwierdzeniu formularza zamówienie zapisywane jest w bazie danych.

ZAMÓWIENIA
Użytkownik ma dostęp do zakładki „Moje zamówienia”, gdzie może zobaczyć wszystkie swoje zamówienia wraz z listą zamówionych produktów.
Każde zamówienie zawiera datę oraz pozycje zamówienia.

PODSUMOWANIE
Projekt spełnia wymagania zadania:
zastosowano wzorzec MVC,
wykorzystano bazę danych z wieloma encjami,
zaimplementowano relacje pomiędzy tabelami,
zastosowano autoryzację użytkowników,
dodano API CRUD,
zastosowano formularze z walidacją danych.

Autor projektu:
Filip Ziarnik

# Zdůvodnění řešení a popis implementace

Projekt **WeatherCompare** je konzolová aplikace pro porovnávání počasí mezi městy. Aplikace získává data z externího HTTP API, zpracuje je a zobrazí uživateli přehledné výsledky včetně základních statistik.

## Zvolená architektura

Aplikace je rozdělena do několika vrstev podle odpovědnosti:

- **Objects** – doménové modely jako `Location`, `Weather` nebo `WeatherComparison`
- **Infrastructure** – komunikace s externím API a práce s HTTP požadavky
- **Core** – hlavní aplikační logika a zpracování dat
- **UI** – konzolové menu a výpis výsledků uživateli

## Doménové modely

Základ aplikace tvoří doménové objekty.

Třída `Location` reprezentuje město a jeho souřadnice. Třída `Weather` uchovává data o počasí z jednoho zdroje, například teplotu, vlhkost, tlak nebo rychlost větru. Třída `WeatherComparison` slouží k porovnání a agregaci získaných dat.

Modely jsou navržené tak, aby neobsahovaly závislosti na HTTP, API nebo konzoli. Díky tomu zůstávají čisté a použitelné i mimo konkrétní implementaci aplikace.

## Komunikace s API

Pro získávání počasí je vytvořené rozhraní `IWeatherProvider`. Konkrétní implementace, například `OpenMeteoProvider`, zajišťuje stažení dat z externího API, jejich zpracování a převedení na objekt `Weather`.

Použití rozhraní umožňuje snadno přidat další zdroj počasí bez nutnosti měnit zbytek aplikace. Stačí vytvořit novou třídu, která implementuje stejné rozhraní.

## Logika aplikace

Hlavní logika je soustředěná ve třídě `WeatherService`. Ta získává dostupné providery, volá je asynchronně a zpracovává výsledky.

Data jsou načítána pomocí `async/await`, aby aplikace zbytečně neblokovala běh programu při čekání na odpověď z API. Řešení je připravené i na více providerů, které by bylo možné volat paralelně pomocí `Task.WhenAll`.

Pokud některý provider selže, aplikace s tím umí pracovat a může pokračovat s daty z ostatních zdrojů. Tento princip zvyšuje odolnost celé aplikace.

## Uživatelské rozhraní

Uživatelská část je řešena pomocí konzolového menu. Uživatel zadá města, aplikace získá potřebná data a následně zobrazí výsledek.

UI vrstva pouze komunikuje s uživatelem a zobrazuje výstupy. Samotná logika výpočtů a získávání dat je umístěna mimo ni, hlavně ve službách a modelech.

## Zpracování chyb

Pro chyby při získávání počasí je vytvořena vlastní výjimka `WeatherFetchException`. Díky tomu lze lépe rozlišit chyby související s počasím od ostatních chyb aplikace.

Aplikace pracuje také s timeoutem a `CancellationToken`, aby nedocházelo k nekonečnému čekání na odpověď z API. Chyby jsou zachyceny a uživateli je zobrazena srozumitelná zpráva.
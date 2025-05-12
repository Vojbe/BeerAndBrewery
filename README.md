# NI-DNP – Semestrální práce

* Téma: `Pivo a pivovary (Beer and Brewery)`
* Stručný popis domény: `Základem databáze jsou záznamy pivovarů, které se skládají ze jména pivovaru a kontaktu (číslo nebo email). Každý pivovar má také adresu, která se skládá z ulice, čísla popisného, města a PSČ, a majitele, který má jméno, svoji domovskou lokaci (stát, ze kterého pochází) a případně firmu, přes kterou vlastní pivovar. Jeden majitel může vlastnit jeden či více pivovarů. Další důležitou osobou je mistr sládek. U každého sládka je zaevidováno jeho jméno, věk, délku jeho pivovarnické praxe v letech a také pracovní poměr, který se skládá z data začátku pracovního poměru a případně jeho konce. Pracovní poměr je spojen s určitým pivovarem. Podle pracovního poměru může mít sládek roli hlavní sládek. Dále má každý pivovar samozřejmě nějaké pivo nebo piva, které vyrábí. Pivo má název a pojí se k němu sládek a druh piva. Druh piva má zaznamenán název a stupňovitost. Ke každému druhu je pak připojen nějaký druh chmele a balení. U chmele je vždy uveden název odrůdy, použitá konzistence a země původu. Balení obsahuje údaje o použitém materiálu a objemu balení, který je měřen v mililitrech. Druh piva může mít více balení. Názvy tabulek a polí byly v implementaci přeloženy do angličtiny.`

![](diagram.png)

## Databáze

* Typ: Microsoft SQL Server
* Hlavní uživatelský účet: SA
  * Heslo: `28024337_c606A1eb2`

Databáze byla pouštěna v rámci Dockeru pomocí následujících příkazů:

```bash
docker pull mcr.microsoft.com/mssql/server:2022-latest
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=28024337_c606A1eb2" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```

Pro připojení byl využit následující connection string:

```json
{
  "ConnectionStrings": {
    "SqlConnection": "Server=localhost,1433;Database=BeerAndBrewery;User Id=SA;Password=28024337_c606A1eb2;TrustServerCertificate=True;"
  }
}
```

Tabulky v databázy byly vystavěny pomocí přístupu Code First za pomocí migrací. Data byly do nich vloženy [Insert Scriptem](BeerAndBrewery/Modules/Domain/Infrastructure/InsertScript.sql).

## Kategorie dotazů

| Kategorie | Název endpointu |
| ------ | ------ |
|    A    |   GetUsedInAllEndpoint     |
|    B    |   GetLocalNotInPragueEndpoint     |
|    C    |   GetWithOnlyOneHopEndpoint     |
|    D    |   GetUsedInAllEndpoint     |
|    F3    |  GetAllCombinationsEndpoint      |
|    F4    |  GetInactiveOrOldEndpoint      |
|    F5    |  GetFullOuterJoinEndpoint      |
|    H1    |  GetInactiveOrOldEndpoint      |
|    H2    |  GetWithOnlyOneHopEndpoint      |
|    H3    |  GetLocalNotInPragueEndpoint      |
|    I1    |  GetUsedInAllEndpoint      |
|    I2    |  GetUsedInAllEndpoint     |
|    M    |   GetInactiveOrOldEndpoint     |
|    N    |   POST endpointy     |
|    O    |   PUT endpointy     |
|    P    |   DELETE endpointy     |


## Frontend

Na frontendu byly použity CRUD endpointy pro práci s chmelem (Hop).

![](dnp1.png)

![](dnp2.png)

![](dnp3.png)

![](dnp4.png)

![](dnp5.png)

![](dnp6.png)

![](dnp7.png)

![](dnp8.png)

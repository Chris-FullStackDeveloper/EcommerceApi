Una semplice API REST sviluppata con ASP.NET Core, progettata per gestire un catalogo di prodotti.
Il progetto dimostra le basi della creazione di Web API, la definizione di modelli, routing, azioni CRUD basilari e l'utilizzo di strumenti OpenAPI/Swagger tramite Scalar.AspNetCore.

Aggiunti endpoint:
- HttpGet: ritorna tutti i prodotti
- HttpGet("id"): ritorna tutti i prodotti con un id specifico
- HttpPost: aggiungo un prodotto
- HttpPut: modifico un prodotto specificando il suo id

Configurazione di un database per la memorizzazione dei dati:
- Creazione di un Database Context
- Implementazione di Entity Framework
- Creazione di una tabella per il database attraverso DbSet, con l'aggiunta della lista Products (siccome può essere null la inizializzo con il set)
- Aggiunta della ConnectionString in appsettings.json
- Registrato il DbContext nella classe program tramite depnency injection







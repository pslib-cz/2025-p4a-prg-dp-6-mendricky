# Builder - konfigurace serveru

Tento projekt demonstruje implementaci konfigurace serveru pomocí návrhového vzoru **Builder** (konkrétně varianty **Fluent Step Builder**).

### Proč?

Zadání vyžadovalo:

1.  **Zamezení konstruktoru s mnoha parametry:** Builder umožňuje skládat objekt postupně.
2.  **Vynucení povinných hodnot:** Použitím rozhraní (`IAddressStep`, `IPortStep`) jsme vytvořili stavový automat, který uživatele nepustí k volitelným parametrům nebo k metodě `Build()`, dokud nezadá povinnou adresu a port.
3.  **Neměnnost (Immutability):** Třída `ServerConfig` má pouze gettery a její konstruktor je interní. Po vytvoření ji nelze změnit.
4.  **Čitelnost jako věta:** Metody jsou pojmenovány tak, aby řetězení tvořilo čitelný text: `ServerConfig.Create().AtAddress("...").OnPort(80)...`
5.  **Snadná rozšiřitelnost:** Přidání nového volitelného parametru znamená pouze přidání metody do `IOptionalSteps` a implementaci v `ServerConfigBuilder`.

## Požadavky vs Řešení

| Požadavek                            | Řešení v kódu                                                           |
| :----------------------------------- | :---------------------------------------------------------------------- |
| **Neměnnost**                        | Vlastnosti v `ServerConfig` jsou `get-only`, konstruktor je `internal`. |
| **Povinné parametry**                | Chaining rozhraní `IAddressStep` -> `IPortStep` -> `IOptionalSteps`.    |
| **Žádný public 6-param konstruktor** | Konstruktor je `internal`, přístup je přes `ServerConfig.Create()`.     |
| **Výchozí hodnoty**                  | Definované v `ServerConfigBuilder` (Connections=100, Timeout=30, atd.). |
| **Čitelnost jako věta**              | Metody `AtAddress`, `OnPort`, `WithEncryption`, `WithLogging`.          |

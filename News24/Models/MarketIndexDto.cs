
public record MarketIndexDto(
    string Name,
    string Symbol,
    decimal Value,
    decimal Change,
    decimal ChangePercentage,
    decimal Open,
    decimal PreviousClose,
    decimal High,
    decimal Low,
    DateTimeOffset LastUpdated
);
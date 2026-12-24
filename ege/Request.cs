namespace ege;

public record struct Request(TimeOnly Time, int ClientId, int SizeKb);

namespace Common.Domain.Outbox;

/// <summary>
/// Bazowa klasa dla wpisów Outbox w każdym module.
/// Każdy moduł definiuje własną encję dziedziczącą po tej klasie i mapuje ją do własnej tabeli w swoim DbContext.
/// </summary>
public abstract class OutboxMessageBase
{
    /// <summary>Unikalny identyfikator wiadomości.</summary>
    public Guid Id { get; set; }

    /// <summary>Pełna nazwa typu eventu (np. AssemblyQualifiedName) do deserializacji.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>Payload wiadomości (JSON).</summary>
    public string Payload { get; set; } = string.Empty;

    /// <summary>Data i czas utworzenia wpisu (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Data i czas przetworzenia (wysłania do kolejki); null = oczekuje.</summary>
    public DateTime? ProcessedAt { get; set; }
}

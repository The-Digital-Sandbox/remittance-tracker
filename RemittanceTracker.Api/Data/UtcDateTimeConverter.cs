using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace RemittanceTracker.Api.Data;

public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    toDatabase => toDatabase.ToUniversalTime(),
    fromDatabase => DateTime.SpecifyKind(fromDatabase, DateTimeKind.Utc));
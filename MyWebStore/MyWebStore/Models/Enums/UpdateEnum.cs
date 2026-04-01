namespace MyWebStore.Models.Enums;

/// <summary>
/// Represents the outcome of a database update operation.
/// Returned by service methods so controllers can react without catching exceptions.
/// </summary>
public enum UpdateEnum
{
    NoChanges = 0, // Entity existed but no field values had changed.
    Updated = 1,   // Entity was found and successfully persisted.
    NotFound = 2   // Entity with the given ID does not exist in the database.
}
using System;

namespace AndreyTalanin0x00.DbNullHelpers;

/// <summary>
/// Provides access to the database <c>NULL</c> value object.
/// </summary>
public static class DbNullConstants
{
    /// <summary>
    /// Provides the database <c>NULL</c> value object.
    /// </summary>
    public static readonly object Value = DBNull.Value;
}

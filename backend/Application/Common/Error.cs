using System.Text.Json.Serialization;

namespace TutoringScheduling.Application.Common;

/// <summary>
/// Why a <see cref="Result"/> or <see cref="Result{T}"/> failed. <see cref="Code"/>
/// is the machine-readable identifier clients branch on. Non-sealed so a use case
/// can attach extra data to a specific failure (see <c>MoveConflictError</c>)
/// while everything else rides on this shape.
/// </summary>
// No discriminator: serialize-only, so a subtype's extra fields reach the wire without a "$type".
[JsonDerivedType(typeof(MoveConflictError))]
public record Error(string Code, string Message);

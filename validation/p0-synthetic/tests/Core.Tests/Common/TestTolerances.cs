namespace WalkEdgeLight.Validation.Tests.Common;

/// <summary>
/// Shared physical-quantity tolerances for the Core unit tests.
/// These constants apply to the current PoC; integration tolerances are separate.
/// </summary>
internal static class TestTolerances
{
    /// <summary>Maximum Euclidean position error, in metres.</summary>
    internal const double PositionToleranceMetres = 1e-5;

    /// <summary>Maximum absolute signed-distance error, in metres.</summary>
    internal const double DistanceToleranceMetres = 1e-5;

    /// <summary>Maximum absolute plane-offset error, in metres.</summary>
    internal const double PlaneOffsetToleranceMetres = 1e-5;

    /// <summary>Maximum unit-normal vector difference, dimensionless.</summary>
    internal const double UnitNormalTolerance = 1e-5;
}

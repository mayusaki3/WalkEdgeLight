using System;
using System.Numerics;
using NUnit.Framework;
using WalkEdgeLight.Validation.Reconstruction;
using WalkEdgeLight.Validation.Tests.Common;

namespace WalkEdgeLight.Validation.Tests.Reconstruction;

/// <summary>
/// Unit tests for <see cref="GroundPlaneEstimator"/> according to the approved Core test specification.
/// Characterization cases preserve existing behavior, not future API guarantees.
/// </summary>
[TestFixture]
public sealed class GroundPlaneEstimatorTests
{
    /// <summary>
    /// CORE-GPE-TC-001: NullPoints.
    /// 入力: Fit(null)
    /// 期待: ArgumentNullException、ParamName=points
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_001_NullPoints()
    {
        // Explicitly verify the current null argument contract.
        Assert.That(() => { _ = GroundPlaneEstimator.FitLeastSquares(null!); },
            Throws.TypeOf<ArgumentNullException>().With.Property("ParamName").EqualTo("points"));
    }

    /// <summary>
    /// CORE-GPE-TC-002: EmptyPoints.
    /// 入力: Fit([])
    /// 期待: ArgumentException、ParamName=points
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_002_EmptyPoints()
    {
        Assert.That(() => { _ = GroundPlaneEstimator.FitLeastSquares(Array.Empty<Vector3>()); },
            Throws.TypeOf<ArgumentException>().With.Property("ParamName").EqualTo("points"));
    }

    /// <summary>
    /// CORE-GPE-TC-003: TwoPoints.
    /// 入力: Fit([(0,1,0),(1,1,0)])
    /// 期待: ArgumentException、ParamName=points
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_003_TwoPoints()
    {
        var points = new Vector3[] { new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 0f) };
        Assert.That(() => { _ = GroundPlaneEstimator.FitLeastSquares(points); },
            Throws.TypeOf<ArgumentException>().With.Property("ParamName").EqualTo("points"));
    }

    /// <summary>
    /// CORE-GPE-TC-004: MinimumHorizontalPlane.
    /// 入力: Fit([(0,1,0),(1,1,0),(0,1,1)])
    /// 期待: Normal=(0,1,0)、Offset=-1、各点のSignedDistance=0（許容誤差内）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_004_MinimumHorizontalPlane()
    {
        var points = new Vector3[] { new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 0f),
            new Vector3(0f, 1f, 1f) };
        var plane = GroundPlaneEstimator.FitLeastSquares(points);
        // Analytic plane: y = 1.
        Assert.That(Vector3.Distance(plane.Normal, Vector3.UnitY),
            Is.LessThanOrEqualTo(TestTolerances.UnitNormalTolerance));
        Assert.That(plane.Offset, Is.EqualTo(-1f).Within(TestTolerances.PlaneOffsetToleranceMetres));
        Assert.That(plane.SignedDistance(points[0]), Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[1]), Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[2]), Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
    }

    /// <summary>
    /// CORE-GPE-TC-005: TiltedPlane.
    /// 入力: Fit([(0,1,0),(1,2,0),(1,4,1),(2,5,1)])
    /// 期待: Normal=(-1,1,-2)/√6、Offset=-1/√6、各点のSignedDistance=0（許容誤差内）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_005_TiltedPlane()
    {
        var points = new Vector3[] { new Vector3(0f, 1f, 0f),
            new Vector3(1f, 2f, 0f),
            new Vector3(1f, 4f, 1f),
            new Vector3(2f, 5f, 1f) };
        var plane = GroundPlaneEstimator.FitLeastSquares(points);
        // Analytic plane y = 1 + x + 2z, normalized by sqrt(6).
        Assert.That(Vector3.Distance(plane.Normal, new Vector3(-0.408248290463863f, 0.408248290463863f, -0.816496580927726f)),
            Is.LessThanOrEqualTo(TestTolerances.UnitNormalTolerance));
        Assert.That(plane.Offset, Is.EqualTo(-0.408248290463863f).Within(TestTolerances.PlaneOffsetToleranceMetres));
        Assert.That(plane.SignedDistance(points[0]), Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[1]), Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[2]), Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[3]), Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
    }

    /// <summary>
    /// CORE-GPE-TC-006: LeastSquaresNonPlanar.
    /// 入力: Fit([(-1,-1.5,-1),(-1,1.5,1),(1,-0.5,-1),(1,4.5,1)])
    /// 期待: Normal=(-1,1,-2)/√6、Offset=-1/√6。各点のSignedDistanceは入力順に +0.5/√6, -0.5/√6, -0.5/√6, +0.5/√6（許容誤差内）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_006_LeastSquaresNonPlanar()
    {
        var points = new Vector3[] { new Vector3(-1f, -1.5f, -1f),
            new Vector3(-1f, 1.5f, 1f),
            new Vector3(1f, -0.5f, -1f),
            new Vector3(1f, 4.5f, 1f) };
        var plane = GroundPlaneEstimator.FitLeastSquares(points);
        // Alternating height residuals are orthogonal to 1, x and z; the fitted plane is unchanged.
        Assert.That(Vector3.Distance(plane.Normal, new Vector3(-0.408248290463863f, 0.408248290463863f, -0.816496580927726f)),
            Is.LessThanOrEqualTo(TestTolerances.UnitNormalTolerance));
        Assert.That(plane.Offset, Is.EqualTo(-0.408248290463863f).Within(TestTolerances.PlaneOffsetToleranceMetres));
        Assert.That(plane.SignedDistance(points[0]), Is.EqualTo(0.2041241452319315f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[1]), Is.EqualTo(-0.2041241452319315f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[2]), Is.EqualTo(-0.2041241452319315f).Within(TestTolerances.DistanceToleranceMetres));
        Assert.That(plane.SignedDistance(points[3]), Is.EqualTo(0.2041241452319315f).Within(TestTolerances.DistanceToleranceMetres));
    }

    /// <summary>
    /// CORE-GPE-TC-007: CollinearSamples.
    /// 入力: Fit([(0,1,0),(1,1,1),(2,1,2)])
    /// 期待: InvalidOperationException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_007_CollinearSamples()
    {
        var points = new Vector3[] { new Vector3(0f, 1f, 0f),
            new Vector3(1f, 1f, 1f),
            new Vector3(2f, 1f, 2f) };
        Assert.That(() => { _ = GroundPlaneEstimator.FitLeastSquares(points); },
            Throws.TypeOf<InvalidOperationException>());
    }

    /// <summary>
    /// CORE-GPE-TC-008: CoincidentSamples.
    /// 入力: Fit([(1,2,3),(1,2,3),(1,2,3)])
    /// 期待: InvalidOperationException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_008_CoincidentSamples()
    {
        var points = new Vector3[] { new Vector3(1f, 2f, 3f),
            new Vector3(1f, 2f, 3f),
            new Vector3(1f, 2f, 3f) };
        Assert.That(() => { _ = GroundPlaneEstimator.FitLeastSquares(points); },
            Throws.TypeOf<InvalidOperationException>());
    }

    /// <summary>
    /// CORE-GPE-TC-009: NearDegenerateSamples.
    /// 入力: Fit([(0,1,0),(0.0001,1,0),(0,1,0.0001)])
    /// 期待: InvalidOperationException（detは約3.33e-17で現行閾値未満）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_GPE_TC_009_NearDegenerateSamples()
    {
        var points = new Vector3[] { new Vector3(0f, 1f, 0f),
            new Vector3(0.0001f, 1f, 0f),
            new Vector3(0f, 1f, 0.0001f) };
        Assert.That(() => { _ = GroundPlaneEstimator.FitLeastSquares(points); },
            Throws.TypeOf<InvalidOperationException>());
    }

    /// <summary>
    /// CORE-GPE-TC-010: NonFiniteNaN.
    /// 入力: Fit([(NaN,1,0),(1,1,0),(0,1,1)])
    /// 期待: 戻り値のNormal全成分およびOffsetがNaN（明示判定）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_GPE_TC_010_NonFiniteNaN()
    {
        var points = new Vector3[] { new Vector3(float.NaN, 1f, 0f),
            new Vector3(1f, 1f, 0f),
            new Vector3(0f, 1f, 1f) };
        var plane = GroundPlaneEstimator.FitLeastSquares(points);
        Assert.That(float.IsNaN(plane.Normal.X), Is.True);
        Assert.That(float.IsNaN(plane.Normal.Y), Is.True);
        Assert.That(float.IsNaN(plane.Normal.Z), Is.True);
        Assert.That(float.IsNaN(plane.Offset), Is.True);
    }

    /// <summary>
    /// CORE-GPE-TC-011: NonFiniteInfinity.
    /// 入力: Fit([(0,+Infinity,0),(1,1,0),(0,1,1)])
    /// 期待: 戻り値のNormal全成分およびOffsetがNaN（明示判定）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_GPE_TC_011_NonFiniteInfinity()
    {
        var points = new Vector3[] { new Vector3(0f, float.PositiveInfinity, 0f),
            new Vector3(1f, 1f, 0f),
            new Vector3(0f, 1f, 1f) };
        var plane = GroundPlaneEstimator.FitLeastSquares(points);
        Assert.That(float.IsNaN(plane.Normal.X), Is.True);
        Assert.That(float.IsNaN(plane.Normal.Y), Is.True);
        Assert.That(float.IsNaN(plane.Normal.Z), Is.True);
        Assert.That(float.IsNaN(plane.Offset), Is.True);
    }
}

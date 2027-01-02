using System.Numerics;
using NUnit.Framework;
using WalkEdgeLight.Validation.Reconstruction;
using WalkEdgeLight.Validation.Tests.Common;

namespace WalkEdgeLight.Validation.Tests.Reconstruction;

/// <summary>
/// Unit tests for <see cref="Plane3"/> according to the approved Core test specification.
/// Characterization cases preserve existing behavior, not future API guarantees.
/// </summary>
[TestFixture]
public sealed class Plane3Tests
{
    /// <summary>
    /// CORE-PL-TC-001: StorePlane.
    /// 入力: PL((0,1,0),-1)
    /// 期待: Normal=(0,1,0)、Offset=-1を完全一致
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PL_TC_001_StorePlane()
    {
        var plane = new Plane3(Vector3.UnitY, -1f);
        Assert.That(plane.Normal, Is.EqualTo(Vector3.UnitY));
        Assert.That(plane.Offset, Is.EqualTo(-1f));
    }

    /// <summary>
    /// CORE-PL-TC-002: PositiveDistance.
    /// 入力: PL((0,1,0),-1).SignedDistance((2,3,-1))
    /// 期待: +2 m、距離誤差内
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PL_TC_002_PositiveDistance()
    {
        var plane = new Plane3(Vector3.UnitY, -1f);
        var actual = plane.SignedDistance(new Vector3(2f, 3f, -1f));
        Assert.That(actual, Is.EqualTo(2f).Within(TestTolerances.DistanceToleranceMetres));
    }

    /// <summary>
    /// CORE-PL-TC-003: OnPlane.
    /// 入力: PL((0,1,0),-1).SignedDistance((2,1,-1))
    /// 期待: 0 m、距離誤差内
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PL_TC_003_OnPlane()
    {
        var plane = new Plane3(Vector3.UnitY, -1f);
        var actual = plane.SignedDistance(new Vector3(2f, 1f, -1f));
        Assert.That(actual, Is.EqualTo(0f).Within(TestTolerances.DistanceToleranceMetres));
    }

    /// <summary>
    /// CORE-PL-TC-004: NegativeDistance.
    /// 入力: PL((0,1,0),-1).SignedDistance((2,-1,-1))
    /// 期待: -2 m、距離誤差内
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PL_TC_004_NegativeDistance()
    {
        var plane = new Plane3(Vector3.UnitY, -1f);
        var actual = plane.SignedDistance(new Vector3(2f, -1f, -1f));
        Assert.That(actual, Is.EqualTo(-2f).Within(TestTolerances.DistanceToleranceMetres));
    }

    /// <summary>
    /// CORE-PL-TC-005: NonUnitNormal.
    /// 入力: PL((0,2,0),-2)、SignedDistance((1,3,0))
    /// 期待: Normal=(0,2,0)、Offset=-2を完全一致、戻り値4を完全一致（幾何学的距離2ではない）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_PL_TC_005_NonUnitNormal()
    {
        var plane = new Plane3(new Vector3(0f, 2f, 0f), -2f);
        Assert.That(plane.Normal, Is.EqualTo(new Vector3(0f, 2f, 0f)));
        Assert.That(plane.Offset, Is.EqualTo(-2f));
        // Non-unit normals are retained; the result is not a metric distance.
        Assert.That(plane.SignedDistance(new Vector3(1f, 3f, 0f)), Is.EqualTo(4f));
    }

    /// <summary>
    /// CORE-PL-TC-006: DefaultPlane.
    /// 入力: default(Plane3)、SignedDistance((1,2,3))
    /// 期待: Normal=(0,0,0)、Offset=0、戻り値0（完全一致）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_PL_TC_006_DefaultPlane()
    {
        var plane = default(Plane3);
        Assert.That(plane.Normal, Is.EqualTo(Vector3.Zero));
        Assert.That(plane.Offset, Is.EqualTo(0f));
        Assert.That(plane.SignedDistance(new Vector3(1f, 2f, 3f)), Is.EqualTo(0f));
    }
}

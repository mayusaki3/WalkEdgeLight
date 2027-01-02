using NUnit.Framework;
using WalkEdgeLight.Validation.Sensors;

namespace WalkEdgeLight.Validation.Tests.Sensors;

/// <summary>
/// Unit tests for <see cref="CameraIntrinsics"/> according to the approved Core test specification.
/// Characterization cases preserve existing behavior, not future API guarantees.
/// </summary>
[TestFixture]
public sealed class CameraIntrinsicsTests
{
    /// <summary>
    /// CORE-CI-TC-001: StoreIntrinsics.
    /// 入力: CI(200,300,1.5,0.5,3,2)
    /// 期待: Fx=200, Fy=300, Cx=1.5, Cy=0.5, Width=3, Height=2（全項目完全一致）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_CI_TC_001_StoreIntrinsics()
    {
        var intrinsics = new CameraIntrinsics(200, 300, 1.5, 0.5, 3, 2);
        Assert.That(intrinsics.Fx, Is.EqualTo(200d));
        Assert.That(intrinsics.Fy, Is.EqualTo(300d));
        Assert.That(intrinsics.Cx, Is.EqualTo(1.5d));
        Assert.That(intrinsics.Cy, Is.EqualTo(0.5d));
        Assert.That(intrinsics.Width, Is.EqualTo(3));
        Assert.That(intrinsics.Height, Is.EqualTo(2));
    }

    /// <summary>
    /// CORE-CI-TC-002: StoreNonPositiveValues.
    /// 入力: CI(0,-1,-2,-3,0,-1)
    /// 期待: 全項目が入力と完全一致、例外なし
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_CI_TC_002_StoreNonPositiveValues()
    {
        var intrinsics = new CameraIntrinsics(0, -1, -2, -3, 0, -1);
        Assert.That(intrinsics.Fx, Is.EqualTo(0d));
        Assert.That(intrinsics.Fy, Is.EqualTo(-1d));
        Assert.That(intrinsics.Cx, Is.EqualTo(-2d));
        Assert.That(intrinsics.Cy, Is.EqualTo(-3d));
        Assert.That(intrinsics.Width, Is.EqualTo(0));
        Assert.That(intrinsics.Height, Is.EqualTo(-1));
    }

    /// <summary>
    /// CORE-CI-TC-003: StoreNonFiniteValues.
    /// 入力: CI(NaN,+Infinity,-Infinity,NaN,3,2)
    /// 期待: FxとCyはNaN、Fyは正Infinity、Cxは負Infinity、寸法一致
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_CI_TC_003_StoreNonFiniteValues()
    {
        var intrinsics = new CameraIntrinsics(double.NaN, double.PositiveInfinity,
            double.NegativeInfinity, double.NaN, 3, 2);
        Assert.That(double.IsNaN(intrinsics.Fx), Is.True);
        Assert.That(double.IsPositiveInfinity(intrinsics.Fy), Is.True);
        Assert.That(double.IsNegativeInfinity(intrinsics.Cx), Is.True);
        Assert.That(double.IsNaN(intrinsics.Cy), Is.True);
        Assert.That(intrinsics.Width, Is.EqualTo(3));
        Assert.That(intrinsics.Height, Is.EqualTo(2));
    }

    /// <summary>
    /// CORE-CI-TC-004: DefaultValue.
    /// 入力: default(CameraIntrinsics)
    /// 期待: 全6プロパティ=0
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_CI_TC_004_DefaultValue()
    {
        var intrinsics = default(CameraIntrinsics);
        Assert.That(intrinsics.Fx, Is.EqualTo(0d));
        Assert.That(intrinsics.Fy, Is.EqualTo(0d));
        Assert.That(intrinsics.Cx, Is.EqualTo(0d));
        Assert.That(intrinsics.Cy, Is.EqualTo(0d));
        Assert.That(intrinsics.Width, Is.EqualTo(0));
        Assert.That(intrinsics.Height, Is.EqualTo(0));
    }
}

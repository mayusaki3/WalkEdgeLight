using System;
using NUnit.Framework;
using WalkEdgeLight.Validation.Sensors;

namespace WalkEdgeLight.Validation.Tests.Sensors;

/// <summary>
/// Unit tests for <see cref="DepthFrame"/> according to the approved Core test specification.
/// Characterization cases preserve existing behavior, not future API guarantees.
/// </summary>
[TestFixture]
public sealed class DepthFrameTests
{
    /// <summary>
    /// CORE-DF-TC-001: StoreArraysAndDimensions.
    /// 入力: DF(2,2,[1,2,3,4],[true,false,true,false])
    /// 期待: Width=2, Height=2、配列内容一致、DepthMetresとValidがそれぞれ入力と同一参照。入力配列の要素0をそれぞれ9とfalseに変更後、同じ値を取得
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_001_StoreArraysAndDimensions()
    {
        var depth = new float[] { 1f, 2f, 3f, 4f };
        var validity = new bool[] { true, false, true, false };
        var frame = new DepthFrame(2, 2, depth, validity);
        Assert.That(frame.Width, Is.EqualTo(2));
        Assert.That(frame.Height, Is.EqualTo(2));
        Assert.That(frame.DepthMetres, Is.EqualTo(new float[] { 1f, 2f, 3f, 4f }));
        Assert.That(frame.Valid, Is.EqualTo(new bool[] { true, false, true, false }));
        Assert.That(frame.DepthMetres, Is.SameAs(depth));
        Assert.That(frame.Valid, Is.SameAs(validity));

        // The input arrays are retained, not copied.
        depth[0] = 9f;
        validity[0] = false;
        Assert.That(frame.DepthMetres[0], Is.EqualTo(9f));
        Assert.That(frame.Valid[0], Is.EqualTo(false));
    }

    /// <summary>
    /// CORE-DF-TC-002: MinimumDimensions.
    /// 入力: DF(1,1,[1],[true])
    /// 期待: 寸法1×1、同一参照、値1とtrue
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_002_MinimumDimensions()
    {
        var depth = new float[] { 1f };
        var validity = new bool[] { true };
        var frame = new DepthFrame(1, 1, depth, validity);
        Assert.That(frame.Width, Is.EqualTo(1));
        Assert.That(frame.Height, Is.EqualTo(1));
        Assert.That(frame.DepthMetres, Is.SameAs(depth));
        Assert.That(frame.Valid, Is.SameAs(validity));
        Assert.That(frame.DepthMetres[0], Is.EqualTo(1f));
        Assert.That(frame.Valid[0], Is.EqualTo(true));
    }

    /// <summary>
    /// CORE-DF-TC-003: ZeroWidth.
    /// 入力: DF(0,1,[],[])
    /// 期待: ArgumentOutOfRangeException、ParamName=width
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_003_ZeroWidth()
    {
        Assert.That(() => { _ = new DepthFrame(0, 1, Array.Empty<float>(), Array.Empty<bool>()); },
            Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("width"));
    }

    /// <summary>
    /// CORE-DF-TC-004: NegativeWidth.
    /// 入力: DF(-1,1,[],[])
    /// 期待: ArgumentOutOfRangeException、ParamName=width
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_004_NegativeWidth()
    {
        Assert.That(() => { _ = new DepthFrame(-1, 1, Array.Empty<float>(), Array.Empty<bool>()); },
            Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("width"));
    }

    /// <summary>
    /// CORE-DF-TC-005: ZeroHeight.
    /// 入力: DF(1,0,[],[])
    /// 期待: ArgumentOutOfRangeException、ParamName=width
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_005_ZeroHeight()
    {
        Assert.That(() => { _ = new DepthFrame(1, 0, Array.Empty<float>(), Array.Empty<bool>()); },
            Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("width"));
    }

    /// <summary>
    /// CORE-DF-TC-006: NegativeHeight.
    /// 入力: DF(1,-1,[],[])
    /// 期待: ArgumentOutOfRangeException、ParamName=width
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_006_NegativeHeight()
    {
        Assert.That(() => { _ = new DepthFrame(1, -1, Array.Empty<float>(), Array.Empty<bool>()); },
            Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("width"));
    }

    /// <summary>
    /// CORE-DF-TC-007: CountOverflow.
    /// 入力: DF(int.MaxValue,2,[],[])
    /// 期待: OverflowException（配列サイズ確保不要）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_007_CountOverflow()
    {
        Assert.That(() => { _ = new DepthFrame(int.MaxValue, 2, Array.Empty<float>(), Array.Empty<bool>()); },
            Throws.TypeOf<OverflowException>());
    }

    /// <summary>
    /// CORE-DF-TC-008: DepthLengthMismatch.
    /// 入力: DF(2,2,[1,2,3],[true,true,true,true])
    /// 期待: ArgumentException（型完全一致）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_008_DepthLengthMismatch()
    {
        Assert.That(() => { _ = new DepthFrame(2, 2, new float[] { 1f, 2f, 3f }, new bool[] { true, true, true, true }); },
            Throws.TypeOf<ArgumentException>());
    }

    /// <summary>
    /// CORE-DF-TC-009: ValidityLengthMismatch.
    /// 入力: DF(2,2,[1,2,3,4],[true,true,true])
    /// 期待: ArgumentException（型完全一致）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_DF_TC_009_ValidityLengthMismatch()
    {
        Assert.That(() => { _ = new DepthFrame(2, 2, new float[] { 1f, 2f, 3f, 4f }, new bool[] { true, true, true }); },
            Throws.TypeOf<ArgumentException>());
    }

    /// <summary>
    /// CORE-DF-TC-010: NullDepthArray.
    /// 入力: DF(1,1,null,[true])
    /// 期待: NullReferenceException
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_DF_TC_010_NullDepthArray()
    {
        // Deliberately exercise the current implicit null failure.
        Assert.That(() => { _ = new DepthFrame(1, 1, null!, new bool[] { true }); },
            Throws.TypeOf<NullReferenceException>());
    }

    /// <summary>
    /// CORE-DF-TC-011: NullValidityArray.
    /// 入力: DF(1,1,[1],null)
    /// 期待: NullReferenceException
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_DF_TC_011_NullValidityArray()
    {
        // Deliberately exercise the current implicit null failure.
        Assert.That(() => { _ = new DepthFrame(1, 1, new float[] { 1f }, null!); },
            Throws.TypeOf<NullReferenceException>());
    }

    /// <summary>
    /// CORE-DF-TC-012: DepthMismatchShortCircuitsNullValidity.
    /// 入力: DF(1,1,[],null)
    /// 期待: ArgumentException。valid.Lengthは評価に到達しない
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_DF_TC_012_DepthMismatchShortCircuitsNullValidity()
    {
        // An earlier length mismatch short-circuits the null validity array.
        Assert.That(() => { _ = new DepthFrame(1, 1, Array.Empty<float>(), null!); },
            Throws.TypeOf<ArgumentException>());
    }

    /// <summary>
    /// CORE-DF-TC-013: InvalidWidthPrecedesNullArrays.
    /// 入力: DF(0,1,null,null)
    /// 期待: ArgumentOutOfRangeException、ParamName=width
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_DF_TC_013_InvalidWidthPrecedesNullArrays()
    {
        // Dimension checking precedes either array access.
        Assert.That(() => { _ = new DepthFrame(0, 1, null!, null!); },
            Throws.TypeOf<ArgumentOutOfRangeException>().With.Property("ParamName").EqualTo("width"));
    }
}

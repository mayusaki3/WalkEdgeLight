using System;
using System.Numerics;
using NUnit.Framework;
using WalkEdgeLight.Validation.Reconstruction;
using WalkEdgeLight.Validation.Sensors;
using WalkEdgeLight.Validation.Tests.Common;

namespace WalkEdgeLight.Validation.Tests.Reconstruction;

/// <summary>
/// Unit tests for <see cref="PointReconstructor"/> according to the approved Core test specification.
/// Characterization cases preserve existing behavior, not future API guarantees.
/// </summary>
[TestFixture]
public sealed class PointReconstructorTests
{
    /// <summary>
    /// CORE-PR-TC-001: CameraPrincipalPoint.
    /// 入力: F, Cam(1,0)
    /// 期待: (0,0,2) m
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_001_CameraPrincipalPoint()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        var actual = PointReconstructor.ReconstructCameraPoint(frame, 1, 0);
        Assert.That(actual.HasValue, Is.True);
        Assert.That(Vector3.Distance(actual.GetValueOrDefault(), new Vector3(0f, 0f, 2f)),
            Is.LessThanOrEqualTo(TestTolerances.PositionToleranceMetres));
    }

    /// <summary>
    /// CORE-PR-TC-002: CameraTopLeft.
    /// 入力: F, Cam(0,0)
    /// 期待: (-0.5,0,1) m
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_002_CameraTopLeft()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        var actual = PointReconstructor.ReconstructCameraPoint(frame, 0, 0);
        Assert.That(actual.HasValue, Is.True);
        Assert.That(Vector3.Distance(actual.GetValueOrDefault(), new Vector3(-0.5f, 0f, 1f)),
            Is.LessThanOrEqualTo(TestTolerances.PositionToleranceMetres));
    }

    /// <summary>
    /// CORE-PR-TC-003: CameraBottomRight.
    /// 入力: F, Cam(2,1)
    /// 期待: (3,-1.5,6) m
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_003_CameraBottomRight()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        var actual = PointReconstructor.ReconstructCameraPoint(frame, 2, 1);
        Assert.That(actual.HasValue, Is.True);
        Assert.That(Vector3.Distance(actual.GetValueOrDefault(), new Vector3(3f, -1.5f, 6f)),
            Is.LessThanOrEqualTo(TestTolerances.PositionToleranceMetres));
    }

    /// <summary>
    /// CORE-PR-TC-004: NegativeU.
    /// 入力: F, Cam(-1,0)
    /// 期待: ArgumentOutOfRangeException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_004_NegativeU()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, -1, 0); },
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    /// <summary>
    /// CORE-PR-TC-005: UAtWidth.
    /// 入力: F, Cam(3,0)
    /// 期待: ArgumentOutOfRangeException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_005_UAtWidth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, 3, 0); },
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    /// <summary>
    /// CORE-PR-TC-006: NegativeV.
    /// 入力: F, Cam(0,-1)
    /// 期待: ArgumentOutOfRangeException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_006_NegativeV()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, 0, -1); },
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    /// <summary>
    /// CORE-PR-TC-007: VAtHeight.
    /// 入力: F, Cam(0,2)
    /// 期待: ArgumentOutOfRangeException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_007_VAtHeight()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, 0, 2); },
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    /// <summary>
    /// CORE-PR-TC-008: DepthWidthMismatch.
    /// 入力: FのDepthをDF(2,2,[1,2,3,4],[true,true,true,true])に置換、Cam(0,0)
    /// 期待: InvalidOperationException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_008_DepthWidthMismatch()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(2, 2, new float[] { 1f, 2f, 3f, 4f },
                new bool[] { true, true, true, true }));
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, 0, 0); },
            Throws.TypeOf<InvalidOperationException>());
    }

    /// <summary>
    /// CORE-PR-TC-009: DepthHeightMismatch.
    /// 入力: FのDepthをDF(3,1,[1,2,3],[true,true,true])に置換、Cam(0,0)
    /// 期待: InvalidOperationException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_009_DepthHeightMismatch()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 1, new float[] { 1f, 2f, 3f },
                new bool[] { true, true, true }));
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, 0, 0); },
            Throws.TypeOf<InvalidOperationException>());
    }

    /// <summary>
    /// CORE-PR-TC-010: InvalidFlag.
    /// 入力: FのValid[0]をfalseに変更、Cam(0,0)
    /// 期待: null
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_010_InvalidFlag()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        frame.Depth.Valid[0] = false;
        Assert.That(PointReconstructor.ReconstructCameraPoint(frame, 0, 0), Is.Null);
    }

    /// <summary>
    /// CORE-PR-TC-011: NaNDepth.
    /// 入力: FのDepthMetres[0]をNaNに変更、Cam(0,0)
    /// 期待: null
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_011_NaNDepth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        frame.Depth.DepthMetres[0] = float.NaN;
        Assert.That(PointReconstructor.ReconstructCameraPoint(frame, 0, 0), Is.Null);
    }

    /// <summary>
    /// CORE-PR-TC-012: PositiveInfinityDepth.
    /// 入力: FのDepthMetres[0]を+Infinityに変更、Cam(0,0)
    /// 期待: null
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_012_PositiveInfinityDepth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        frame.Depth.DepthMetres[0] = float.PositiveInfinity;
        Assert.That(PointReconstructor.ReconstructCameraPoint(frame, 0, 0), Is.Null);
    }

    /// <summary>
    /// CORE-PR-TC-013: NegativeInfinityDepth.
    /// 入力: FのDepthMetres[0]を-Infinityに変更、Cam(0,0)
    /// 期待: null
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_013_NegativeInfinityDepth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        frame.Depth.DepthMetres[0] = float.NegativeInfinity;
        Assert.That(PointReconstructor.ReconstructCameraPoint(frame, 0, 0), Is.Null);
    }

    /// <summary>
    /// CORE-PR-TC-014: ZeroDepth.
    /// 入力: FのDepthMetres[0]を0に変更、Cam(0,0)
    /// 期待: null
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_014_ZeroDepth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        frame.Depth.DepthMetres[0] = 0f;
        Assert.That(PointReconstructor.ReconstructCameraPoint(frame, 0, 0), Is.Null);
    }

    /// <summary>
    /// CORE-PR-TC-015: NegativeDepth.
    /// 入力: FのDepthMetres[0]を-1に変更、Cam(0,0)
    /// 期待: null
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_015_NegativeDepth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        frame.Depth.DepthMetres[0] = -1f;
        Assert.That(PointReconstructor.ReconstructCameraPoint(frame, 0, 0), Is.Null);
    }

    /// <summary>
    /// CORE-PR-TC-016: WorldTransform.
    /// 入力: FのPoseをPose((1,2,3),(0,0,s,s))に置換、World(0,0)
    /// 期待: (1,1.5,4) m（回転と並進の独立真値）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_016_WorldTransform()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(new Vector3(1f, 2f, 3f), new Quaternion(0f, 0f, 0.7071067811865476f, 0.7071067811865476f)),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        var actual = PointReconstructor.ReconstructWorldPoint(frame, 0, 0);
        Assert.That(actual.HasValue, Is.True);
        Assert.That(Vector3.Distance(actual.GetValueOrDefault(), new Vector3(1f, 1.5f, 4f)),
            Is.LessThanOrEqualTo(TestTolerances.PositionToleranceMetres));
    }

    /// <summary>
    /// CORE-PR-TC-017: WorldInvalidPoint.
    /// 入力: FのValid[0]をfalseに変更、World(0,0)
    /// 期待: null
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_017_WorldInvalidPoint()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        frame.Depth.Valid[0] = false;
        Assert.That(PointReconstructor.ReconstructWorldPoint(frame, 0, 0), Is.Null);
    }

    /// <summary>
    /// CORE-PR-TC-018: NullFrame.
    /// 入力: Cam(null,0,0)
    /// 期待: NullReferenceException
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_PR_TC_018_NullFrame()
    {
        // Null is deliberately passed to characterize the existing API.
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(null!, 0, 0); },
            Throws.TypeOf<NullReferenceException>());
    }

    /// <summary>
    /// CORE-PR-TC-019: NullDepth.
    /// 入力: FのDepthをnullに置換、Cam(0,0)
    /// 期待: NullReferenceException
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_PR_TC_019_NullDepth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            null!);
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, 0, 0); },
            Throws.TypeOf<NullReferenceException>());
    }

    /// <summary>
    /// CORE-PR-TC-020: ZeroFocalLengths.
    /// 入力: FのIntrinsicsをCI(0,0,1.5,0.5,3,2)に置換、Cam(0,0)
    /// 期待: 戻り値あり、X=-Infinity、Y=NaN、Z=1（非有限成分を明示判定）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_PR_TC_020_ZeroFocalLengths()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(0d, 0d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        var actual = PointReconstructor.ReconstructCameraPoint(frame, 0, 0);
        Assert.That(actual.HasValue, Is.True);
        var point = actual.GetValueOrDefault();
        Assert.That(float.IsNegativeInfinity(point.X), Is.True);
        Assert.That(float.IsNaN(point.Y), Is.True);
        Assert.That(point.Z, Is.EqualTo(1f));
    }

    /// <summary>
    /// CORE-PR-TC-021: WorldPropagatesRangeException.
    /// 入力: F, World(3,0)
    /// 期待: ArgumentOutOfRangeException
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_PR_TC_021_WorldPropagatesRangeException()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        Assert.That(() => { _ = PointReconstructor.ReconstructWorldPoint(frame, 3, 0); },
            Throws.TypeOf<ArgumentOutOfRangeException>());
    }

    /// <summary>
    /// CORE-PR-TC-022: NegativeIntrinsicWidth.
    /// 入力: FのIntrinsicsをCI(2,4,1.5,0.5,-1,2)に置換、Cam(0,0)
    /// 期待: InvalidOperationException（unsigned比較後の寸法不整合）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_PR_TC_022_NegativeIntrinsicWidth()
    {
        var frame = new SensorFrame(1L, 0d,
            new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, -1, 2),
            new Pose3(Vector3.Zero, Quaternion.Identity),
            new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
                new bool[] { true, true, true, true, true, true }));
        // The unsigned range comparison permits u=0; dimension mismatch follows.
        Assert.That(() => { _ = PointReconstructor.ReconstructCameraPoint(frame, 0, 0); },
            Throws.TypeOf<InvalidOperationException>());
    }
}

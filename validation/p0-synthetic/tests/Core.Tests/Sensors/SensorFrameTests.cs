using System.Numerics;
using NUnit.Framework;
using WalkEdgeLight.Validation.Sensors;

namespace WalkEdgeLight.Validation.Tests.Sensors;

/// <summary>
/// Unit tests for <see cref="SensorFrame"/> according to the approved Core test specification.
/// Characterization cases preserve existing behavior, not future API guarantees.
/// </summary>
[TestFixture]
public sealed class SensorFrameTests
{
    /// <summary>
    /// CORE-SF-TC-001: StoreFrame.
    /// 入力: SF(4294967297L,12.25,CI(2,4,1.5,0.5,3,2),Pose((1,2,3),I),DF(3,2,[1,2,3,4,5,6],[true,true,true,true,true,true]))
    /// 期待: FrameId=4294967297L、TimestampSeconds=12.25、Intrinsics全6項目、CameraToWorld全成分一致、Depthは同一参照
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_SF_TC_001_StoreFrame()
    {
        var intrinsics = new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2);
        var pose = new Pose3(new Vector3(1f, 2f, 3f), Quaternion.Identity);
        var depth = new DepthFrame(3, 2, new float[] { 1f, 2f, 3f, 4f, 5f, 6f },
            new bool[] { true, true, true, true, true, true });
        var frame = new SensorFrame(4294967297L, 12.25d, intrinsics, pose, depth);
        Assert.That(frame.FrameId, Is.EqualTo(4294967297L));
        Assert.That(frame.TimestampSeconds, Is.EqualTo(12.25d));
        Assert.That(frame.Intrinsics.Fx, Is.EqualTo(2d));
        Assert.That(frame.Intrinsics.Fy, Is.EqualTo(4d));
        Assert.That(frame.Intrinsics.Cx, Is.EqualTo(1.5d));
        Assert.That(frame.Intrinsics.Cy, Is.EqualTo(0.5d));
        Assert.That(frame.Intrinsics.Width, Is.EqualTo(3));
        Assert.That(frame.Intrinsics.Height, Is.EqualTo(2));
        Assert.That(frame.CameraToWorld.Position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
        Assert.That(frame.CameraToWorld.Rotation, Is.EqualTo(Quaternion.Identity));
        Assert.That(frame.Depth, Is.SameAs(depth));
    }

    /// <summary>
    /// CORE-SF-TC-002: StoreUnvalidatedValues.
    /// 入力: SF(-1,NaN,CI(0,0,0,0,0,0),default(Pose3),null)
    /// 期待: FrameId=-1、TimestampSecondsはNaN、Intrinsics全項目0、Poseの全成分0、Depth=null
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_SF_TC_002_StoreUnvalidatedValues()
    {
        var frame = new SensorFrame(-1L, double.NaN,
            new CameraIntrinsics(0d, 0d, 0d, 0d, 0, 0), default(Pose3), null!);
        Assert.That(frame.FrameId, Is.EqualTo(-1L));
        Assert.That(double.IsNaN(frame.TimestampSeconds), Is.True);
        Assert.That(frame.Intrinsics.Fx, Is.EqualTo(0d));
        Assert.That(frame.Intrinsics.Fy, Is.EqualTo(0d));
        Assert.That(frame.Intrinsics.Cx, Is.EqualTo(0d));
        Assert.That(frame.Intrinsics.Cy, Is.EqualTo(0d));
        Assert.That(frame.Intrinsics.Width, Is.EqualTo(0));
        Assert.That(frame.Intrinsics.Height, Is.EqualTo(0));
        Assert.That(frame.CameraToWorld.Position, Is.EqualTo(Vector3.Zero));
        Assert.That(frame.CameraToWorld.Rotation, Is.EqualTo(new Quaternion(0f, 0f, 0f, 0f)));
        Assert.That(frame.Depth, Is.Null);
    }

    /// <summary>
    /// CORE-SF-TC-003: StoreMismatchedDepth.
    /// 入力: SF(1,0,CI(2,4,1.5,0.5,3,2),Pose((0,0,0),I),DF(1,1,[1],[true]))
    /// 期待: 各項目完全一致、Depth同一参照、例外なし（不整合は保持）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_SF_TC_003_StoreMismatchedDepth()
    {
        var intrinsics = new CameraIntrinsics(2d, 4d, 1.5d, 0.5d, 3, 2);
        var pose = new Pose3(Vector3.Zero, Quaternion.Identity);
        var depth = new DepthFrame(1, 1, new float[] { 1f }, new bool[] { true });
        var frame = new SensorFrame(1L, 0d, intrinsics, pose, depth);
        Assert.That(frame.FrameId, Is.EqualTo(1L));
        Assert.That(frame.TimestampSeconds, Is.EqualTo(0d));
        Assert.That(frame.Intrinsics.Fx, Is.EqualTo(2d));
        Assert.That(frame.Intrinsics.Fy, Is.EqualTo(4d));
        Assert.That(frame.Intrinsics.Cx, Is.EqualTo(1.5d));
        Assert.That(frame.Intrinsics.Cy, Is.EqualTo(0.5d));
        Assert.That(frame.Intrinsics.Width, Is.EqualTo(3));
        Assert.That(frame.Intrinsics.Height, Is.EqualTo(2));
        Assert.That(frame.CameraToWorld.Position, Is.EqualTo(Vector3.Zero));
        Assert.That(frame.CameraToWorld.Rotation, Is.EqualTo(Quaternion.Identity));
        Assert.That(frame.Depth, Is.SameAs(depth));
    }
}

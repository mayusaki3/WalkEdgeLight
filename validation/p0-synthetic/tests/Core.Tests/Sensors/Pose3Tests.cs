using System.Numerics;
using NUnit.Framework;
using WalkEdgeLight.Validation.Sensors;
using WalkEdgeLight.Validation.Tests.Common;

namespace WalkEdgeLight.Validation.Tests.Sensors;

/// <summary>
/// Unit tests for <see cref="Pose3"/> according to the approved Core test specification.
/// Characterization cases preserve existing behavior, not future API guarantees.
/// </summary>
[TestFixture]
public sealed class Pose3Tests
{
    /// <summary>
    /// CORE-P3-TC-001: StorePose.
    /// 入力: Pose((1,2,3),(0,0,s,s))
    /// 期待: PositionとRotationの全成分が入力と完全一致
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_P3_TC_001_StorePose()
    {
        var position = new Vector3(1f, 2f, 3f);
        var rotation = new Quaternion(0f, 0f, 0.7071067811865476f, 0.7071067811865476f);
        var pose = new Pose3(position, rotation);
        Assert.That(pose.Position, Is.EqualTo(position));
        Assert.That(pose.Rotation, Is.EqualTo(rotation));
    }

    /// <summary>
    /// CORE-P3-TC-002: IdentityTransform.
    /// 入力: Pose((0,0,0),I).TransformPoint((1,-2,3))
    /// 期待: (1,-2,3) m、座標誤差内
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_P3_TC_002_IdentityTransform()
    {
        var pose = new Pose3(Vector3.Zero, Quaternion.Identity);
        var actual = pose.TransformPoint(new Vector3(1f, -2f, 3f));
        Assert.That(Vector3.Distance(actual, new Vector3(1f, -2f, 3f)),
            Is.LessThanOrEqualTo(TestTolerances.PositionToleranceMetres));
    }

    /// <summary>
    /// CORE-P3-TC-003: Translation.
    /// 入力: Pose((1,-2,3),I).TransformPoint((2,3,-1))
    /// 期待: (3,1,2) m、座標誤差内
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_P3_TC_003_Translation()
    {
        var pose = new Pose3(new Vector3(1f, -2f, 3f), Quaternion.Identity);
        var actual = pose.TransformPoint(new Vector3(2f, 3f, -1f));
        Assert.That(Vector3.Distance(actual, new Vector3(3f, 1f, 2f)),
            Is.LessThanOrEqualTo(TestTolerances.PositionToleranceMetres));
    }

    /// <summary>
    /// CORE-P3-TC-004: RotationAndTranslation.
    /// 入力: Pose((1,2,3),(0,0,s,s)).TransformPoint((1,0,0))
    /// 期待: (1,3,3) m、座標誤差内（Z軸正90度回転後に並進）
    /// </summary>
    [Test]
    [Category("Specification")]
    public void CORE_P3_TC_004_RotationAndTranslation()
    {
        var pose = new Pose3(new Vector3(1f, 2f, 3f), new Quaternion(0f, 0f, 0.7071067811865476f, 0.7071067811865476f));
        var actual = pose.TransformPoint(new Vector3(1f, 0f, 0f));
        // A positive 90-degree Z rotation maps +X to +Y before translation.
        Assert.That(Vector3.Distance(actual, new Vector3(1f, 3f, 3f)),
            Is.LessThanOrEqualTo(TestTolerances.PositionToleranceMetres));
    }

    /// <summary>
    /// CORE-P3-TC-005: StoreNonUnitRotation.
    /// 入力: Pose((1,2,3),(0,0,1,1))
    /// 期待: Position、Rotationの全成分が完全一致。正規化されない
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_P3_TC_005_StoreNonUnitRotation()
    {
        var position = new Vector3(1f, 2f, 3f);
        var rotation = new Quaternion(0f, 0f, 1f, 1f);
        var pose = new Pose3(position, rotation);
        Assert.That(pose.Position, Is.EqualTo(position));
        Assert.That(pose.Rotation, Is.EqualTo(rotation));
    }

    /// <summary>
    /// CORE-P3-TC-006: DefaultPose.
    /// 入力: default(Pose3)
    /// 期待: Position=(0,0,0)、Rotation=(0,0,0,0)（完全一致）
    /// </summary>
    [Test]
    [Category("Characterization")]
    public void CORE_P3_TC_006_DefaultPose()
    {
        var pose = default(Pose3);
        Assert.That(pose.Position, Is.EqualTo(Vector3.Zero));
        Assert.That(pose.Rotation, Is.EqualTo(new Quaternion(0f, 0f, 0f, 0f)));
    }
}

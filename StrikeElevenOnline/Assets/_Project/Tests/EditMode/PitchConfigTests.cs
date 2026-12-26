using NUnit.Framework;
using StrikeEleven.Config;
using StrikeEleven.Core;
using UnityEngine;

namespace StrikeEleven.Tests.EditMode
{
    public class PitchConfigTests
    {
        private PitchConfigSO _pitch;

        [SetUp]
        public void SetUp()
        {
            _pitch = ScriptableObject.CreateInstance<PitchConfigSO>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_pitch);
        }

        [Test]
        public void AttackDirection_HomePositiveX_AwayNegativeX()
        {
            Assert.AreEqual(1, _pitch.GetAttackDirectionX(TeamSide.Home));
            Assert.AreEqual(-1, _pitch.GetAttackDirectionX(TeamSide.Away));
        }

        [Test]
        public void GoalCenters_MatchHalfLength()
        {
            Assert.AreEqual(new Vector3(-_pitch.HalfLength, 0f, 0f), _pitch.GetDefendedGoalCenter(TeamSide.Home));
            Assert.AreEqual(new Vector3(_pitch.HalfLength, 0f, 0f), _pitch.GetDefendedGoalCenter(TeamSide.Away));
            Assert.AreEqual(new Vector3(_pitch.HalfLength, 0f, 0f), _pitch.GetTargetGoalCenter(TeamSide.Home));
            Assert.AreEqual(new Vector3(-_pitch.HalfLength, 0f, 0f), _pitch.GetTargetGoalCenter(TeamSide.Away));
        }

        [Test]
        public void ClampToPitch_EnforcesPitchBoundsWithMargin()
        {
            Vector3 clamped = _pitch.ClampToPitch(new Vector3(100f, 0f, -100f), 0.6f);
            Assert.AreEqual(_pitch.HalfLength - 0.6f, clamped.x, 0.001f);
            Assert.AreEqual(-_pitch.HalfWidth + 0.6f, clamped.z, 0.001f);
        }

        [Test]
        public void ClampToPenaltyBox_KeepsGoalkeepersInsideOwnBox()
        {
            Vector3 homeGk = _pitch.ClampToPenaltyBox(new Vector3(10f, 0f, 20f), TeamSide.Home, 0.55f);
            Assert.LessOrEqual(homeGk.x, -_pitch.HalfLength + _pitch.PenaltyBoxLength - 0.55f);
            Assert.GreaterOrEqual(homeGk.x, -_pitch.HalfLength + 0.55f);
            Assert.LessOrEqual(Mathf.Abs(homeGk.z), _pitch.PenaltyBoxWidth * 0.5f - 0.55f);

            Vector3 awayGk = _pitch.ClampToPenaltyBox(new Vector3(-10f, 0f, -20f), TeamSide.Away, 0.55f);
            Assert.GreaterOrEqual(awayGk.x, _pitch.HalfLength - _pitch.PenaltyBoxLength + 0.55f);
            Assert.LessOrEqual(awayGk.x, _pitch.HalfLength - 0.55f);
            Assert.LessOrEqual(Mathf.Abs(awayGk.z), _pitch.PenaltyBoxWidth * 0.5f - 0.55f);
        }

        [Test]
        public void KickoffPositions_FiveDistinctRolesWithinPitchBounds()
        {
            var roles = new[]
            {
                PlayerRole.Goalkeeper,
                PlayerRole.Defender,
                PlayerRole.MidfielderLeft,
                PlayerRole.MidfielderRight,
                PlayerRole.Forward
            };

            foreach (TeamSide side in new[] { TeamSide.Home, TeamSide.Away })
            {
                for (int i = 0; i < roles.Length; i++)
                {
                    Vector3 pos = _pitch.GetKickoffPosition(side, roles[i]);
                    Assert.Less(Mathf.Abs(pos.x), _pitch.HalfLength, $"{side} {roles[i]} X out of bounds");
                    Assert.Less(Mathf.Abs(pos.z), _pitch.HalfWidth, $"{side} {roles[i]} Z out of bounds");

                    for (int j = i + 1; j < roles.Length; j++)
                    {
                        Vector3 other = _pitch.GetKickoffPosition(side, roles[j]);
                        Assert.Greater(Vector3.Distance(pos, other), 1.5f, $"{side} {roles[i]} overlaps {roles[j]}");
                    }
                }
            }
        }

        [Test]
        public void Palette_AllColorsAreNonMagenta()
        {
            Color[] paletteColors =
            {
                Palette.TurfLight,
                Palette.TurfDark,
                Palette.SurroundGrass,
                Palette.ChalkWhite,
                Palette.HomePrimary,
                Palette.HomeSecondary,
                Palette.HomeGk,
                Palette.AwayPrimary,
                Palette.AwaySecondary,
                Palette.AwayGk,
                Palette.ActiveRing,
                Palette.RunIndicator,
                Palette.BallWhite,
                Palette.AccentGold,
                Palette.HudPanel,
                Palette.HudText
            };

            foreach (Color c in paletteColors)
            {
                Assert.AreNotEqual(Color.magenta, c, "Palette hex parsing fell back to Color.magenta");
            }
        }
    }
}

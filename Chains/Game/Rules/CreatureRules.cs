namespace Chains.Game.Rules
{
    public class CreatureRules
    {
        /// <summary>
        /// Creature disappears after ChallangeRating * DisposalTimeMinuteMultiplier minutes IF ChallangeRating is lower than NonDisposableCreatureChallengeRatingThreshold.
        /// </summary>
        public static int DisposalTimeMinuteMultiplier { get; set; } = 30;

        /// <summary>
        /// Creatures with at least this CR will stay on map
        /// </summary>
        public static int NonDisposableCreatureChallengeRatingThreshold { get; set; } = 17;

        /// <summary>
        /// A creature's full HP: challenge × HpPerChallengeRating + BaseHp (18 at challenge 1, 46 at 3, 88 at 6). Set
        /// with the combat numbers (CombatRules) and checked by the combat simulator (Game/Simulation).
        /// </summary>
        public static int HpPerChallengeRating { get; set; } = 14;
        public static int BaseHp { get; set; } = 4;
    }
}

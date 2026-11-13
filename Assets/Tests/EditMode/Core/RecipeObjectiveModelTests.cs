using System.Collections.Generic;
using NUnit.Framework;
using Studio.Core.Objectives;

namespace Studio.Core.Tests
{
    public sealed class RecipeObjectiveModelTests
    {
        [Test]
        public void ThemeNeutralObjective_TracksRequirementsAndCompletesWhenFulfilled()
        {
            var recipe = new Dictionary<int, int>
            {
                { 101, 5 },
                { 102, 3 }
            };

            var objective = new RecipeObjectiveModel("neutral_station_fixture", recipe);

            Assert.That(objective.ObjectiveId, Is.EqualTo("neutral_station_fixture"));
            Assert.That(objective.IsComplete, Is.False);
            Assert.That(objective.GetRequired(101), Is.EqualTo(5));
            Assert.That(objective.GetRequired(102), Is.EqualTo(3));
            Assert.That(objective.GetRemaining(101), Is.EqualTo(5));
            Assert.That(objective.GetRemaining(102), Is.EqualTo(3));

            // Partial delivery
            Assert.That(objective.EvaluateDeposit(101, 2), Is.EqualTo(2));
            Assert.That(objective.TryDeposit(101, 2), Is.True);
            Assert.That(objective.GetDelivered(101), Is.EqualTo(2));
            Assert.That(objective.GetRemaining(101), Is.EqualTo(3));
            Assert.That(objective.IsComplete, Is.False);

            // Rejects non-recipe material
            Assert.That(objective.EvaluateDeposit(999, 10), Is.Zero);
            Assert.That(objective.TryDeposit(999, 1), Is.False);

            // Rejects deposit exceeding remaining need
            Assert.That(objective.EvaluateDeposit(101, 10), Is.EqualTo(3));
            Assert.That(objective.TryDeposit(101, 4), Is.False);

            // Deliver remaining for material 101
            Assert.That(objective.TryDeposit(101, 3), Is.True);
            Assert.That(objective.GetRemaining(101), Is.Zero);
            Assert.That(objective.IsComplete, Is.False);

            // Deliver material 102 to complete
            Assert.That(objective.TryDeposit(102, 3), Is.True);
            Assert.That(objective.GetRemaining(102), Is.Zero);
            Assert.That(objective.IsComplete, Is.True);

            // Further deposits rejected once satisfied
            Assert.That(objective.EvaluateDeposit(102, 1), Is.Zero);
            Assert.That(objective.TryDeposit(102, 1), Is.False);
        }

        [Test]
        public void RejectsNegativeAndZeroDeposits()
        {
            var recipe = new Dictionary<int, int> { { 1, 4 } };
            var objective = new RecipeObjectiveModel("fixture_bounds", recipe);

            Assert.That(objective.TryDeposit(1, 0), Is.False);
            Assert.That(objective.TryDeposit(1, -2), Is.False);
            Assert.That(objective.GetDelivered(1), Is.Zero);
        }
    }
}

using System.Linq;
using Games.ScrapToSkyline.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Games.ScrapToSkyline.EditorTests
{
    public sealed class WorkerLifeTests
    {
        private const string Controller = "Assets/Games/ScrapToSkyline/Content/Art/Worker/Animations/AC_Worker.controller";

        [Test]
        public void ControllerHasFidgetAndCelebrateThatYieldToMovement()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(Controller);
            Assert.That(controller.parameters.Count(p => p.type == AnimatorControllerParameterType.Trigger && (p.name == "Fidget" || p.name == "Celebrate")), Is.EqualTo(2));
            var sm = controller.layers[0].stateMachine;
            var fidget = sm.states.Single(s => s.state.name == "Fidget").state;
            var celebrate = sm.states.Single(s => s.state.name == "Celebrate").state;
            Assert.That(fidget.motion, Is.Not.Null); Assert.That(celebrate.motion, Is.Not.Null);
            foreach (var state in new[] { fidget, celebrate })
                Assert.That(state.transitions.Any(t => !t.hasExitTime && t.conditions.Any(c => c.parameter == "Speed" && c.mode == AnimatorConditionMode.Greater)), Is.True,
                    state.name + " must leave immediately when the worker starts moving.");
            Assert.That(sm.anyStateTransitions.Any(t => t.destinationState == celebrate && t.conditions.Any(c => c.parameter == "Celebrate")), Is.True);
            Assert.That(controller.layers[0].iKPass, Is.True, "Cart grip IK must keep running.");
        }

        [Test]
        public void HelpersUseHiVisUniformVariant()
        {
            var art = Resources.Load<WorldArt>("WorldArt");
            Assert.That(art.helperMaterial, Is.Not.Null);
            Assert.That(art.helperMaterial.GetTexture("_BaseMap").name, Is.EqualTo("T_Worker_Helper"));
            Assert.That(GameFeelSettings.Default.workerCelebrateSeconds, Is.GreaterThan(.3f));
        }
    }
}

using System;
using System.Reflection;
using NUnit.Framework;

public sealed class CoreGameplay06Tests
{
    [TestCase("Model")]
    [TestCase("Cell")]
    [TestCase("Placement")]
    [TestCase("ClearAndEvents")]
    [TestCase("ClearParity")]
    [TestCase("LineDetectionOwnership")]
    [TestCase("Shapes")]
    [TestCase("Scores")]
    [TestCase("ScoreValue")]
    [TestCase("States")]
    public void CoreBehaviorRemainsEquivalent(string check)
    {
        try
        {
            var type = Type.GetType("CoreGameplay06Checks, Assembly-CSharp-Editor", true);
            var result = (string)type.GetMethod(check).Invoke(null, null);
            StringAssert.StartsWith("PASS:", result);
            TestContext.WriteLine(result);
        }
        catch (TargetInvocationException error) { throw error.InnerException ?? error; }
    }
}

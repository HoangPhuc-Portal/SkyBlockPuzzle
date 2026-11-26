using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class GameOverTests
{
    private const string HighScoreKey = "BlockBlast_HighScore";

    [TestCase(0)]
    [TestCase(474)]
    [TestCase(1000)]
    public void RecordCheckRestoresExistingHighScore(int storedRecord)
    {
        bool existed = PlayerPrefs.HasKey(HighScoreKey);
        int previous = PlayerPrefs.GetInt(HighScoreKey);
        try
        {
            PlayerPrefs.SetInt(HighScoreKey, storedRecord);
            RecordIsStrictAndResetPreservesHighScore();
            Assert.That(PlayerPrefs.HasKey(HighScoreKey), Is.True);
            Assert.That(PlayerPrefs.GetInt(HighScoreKey), Is.EqualTo(storedRecord));
        }
        finally
        {
            RestoreHighScore(existed, previous);
        }
    }

    [Test]
    public void RecordCheckRestoresMissingHighScoreKey()
    {
        bool existed = PlayerPrefs.HasKey(HighScoreKey);
        int previous = PlayerPrefs.GetInt(HighScoreKey);
        try
        {
            PlayerPrefs.DeleteKey(HighScoreKey);
            RecordIsStrictAndResetPreservesHighScore();
            Assert.That(PlayerPrefs.HasKey(HighScoreKey), Is.False);
        }
        finally
        {
            RestoreHighScore(existed, previous);
        }
    }

    private static void RestoreHighScore(bool existed, int previous)
    {
        if (existed)
        {
            PlayerPrefs.SetInt(HighScoreKey, previous);
        }
        else
        {
            PlayerPrefs.DeleteKey(HighScoreKey);
        }

        PlayerPrefs.Save();
    }

    [Test]
    public void RecordIsStrictAndResetPreservesHighScore()
    {
        var type = Type.GetType("GameOverChecks, Assembly-CSharp-Editor", true);
        try
        {
            var result = (string)type.GetMethod("RunScoreAndLock").Invoke(null, null);
            StringAssert.StartsWith("PASS:", result);
            TestContext.WriteLine(result);
        }
        catch (TargetInvocationException error)
        {
            throw error.InnerException ?? error;
        }
    }
}

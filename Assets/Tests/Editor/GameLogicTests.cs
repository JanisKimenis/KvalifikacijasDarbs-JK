using NUnit.Framework;
using UnityEngine;

public class GameLogicTests
{
    private GameObject testObject;

    [TearDown]
    public void TearDown()
    {
        if (testObject != null)
        {
            Object.DestroyImmediate(testObject);
        }
    }

    [Test]
    public void ChangeGameState_SetsRequestedState()
    {
        var gameState = CreateComponent<GameState>();

        gameState.ChangeGameState((int)GameState.gameState.inBattle);

        Assert.That(gameState.currentGameState, Is.EqualTo(GameState.gameState.inBattle));
    }

    [TestCase(0, UISelectToGameVersusAI.Difficulty.Easy)]
    [TestCase(1, UISelectToGameVersusAI.Difficulty.Normal)]
    [TestCase(2, UISelectToGameVersusAI.Difficulty.Hard)]
    public void OnDifficultyButtonClicked_SetsDifficulty(int index, UISelectToGameVersusAI.Difficulty expected)
    {
        var selection = CreateComponent<UISelectToGameVersusAI>();

        selection.OnDifficultyButtonClicked(index);

        Assert.That(selection.selectedDifficulty, Is.EqualTo(expected));
    }

    [TestCase(-1, UISelectToGameVersusAI.BattleBotType.Random)]
    [TestCase(0, UISelectToGameVersusAI.BattleBotType.Explo1)]
    [TestCase(1, UISelectToGameVersusAI.BattleBotType.Explo2)]
    [TestCase(2, UISelectToGameVersusAI.BattleBotType.Mage1)]
    [TestCase(3, UISelectToGameVersusAI.BattleBotType.Mage2)]
    public void OnPlayerBattleBotButtonClicked_SetsBattleBotType(int index, UISelectToGameVersusAI.BattleBotType expected)
    {
        var selection = CreateComponent<UISelectToGameVersusAI>();

        selection.OnPlayerBattleBotButtonClicked(index);

        Assert.That(selection.playerSelectedBattleBotType, Is.EqualTo(expected));
    }

    [TestCase(UISelectToGameVersusAI.BattleBotType.Mage1)]
    [TestCase(UISelectToGameVersusAI.BattleBotType.Mage2)]
    public void GetEnemyBattleBotType_PlayerMage_SelectsExplo(UISelectToGameVersusAI.BattleBotType playerType)
    {
        var selection = CreateComponent<UISelectToGameVersusAI>();
        selection.playerSelectedBattleBotType = playerType;

        selection.GetEnemyBattleBotType();

        Assert.That(
            selection.enemySelectedBattleBotType,
            Is.EqualTo(UISelectToGameVersusAI.BattleBotType.Explo1)
                .Or.EqualTo(UISelectToGameVersusAI.BattleBotType.Explo2));
    }

    [TestCase(UISelectToGameVersusAI.BattleBotType.Explo1)]
    [TestCase(UISelectToGameVersusAI.BattleBotType.Explo2)]
    public void GetEnemyBattleBotType_PlayerExplo_SelectsMage(UISelectToGameVersusAI.BattleBotType playerType)
    {
        var selection = CreateComponent<UISelectToGameVersusAI>();
        selection.playerSelectedBattleBotType = playerType;

        selection.GetEnemyBattleBotType();

        Assert.That(
            selection.enemySelectedBattleBotType,
            Is.EqualTo(UISelectToGameVersusAI.BattleBotType.Mage1)
                .Or.EqualTo(UISelectToGameVersusAI.BattleBotType.Mage2));
    }

    [Test]
    public void GetRandomPlayerBattleBotType_SelectsPlayableBattleBot()
    {
        var selection = CreateComponent<UISelectToGameVersusAI>();

        selection.GetRandomPlayerBattleBotType();

        Assert.That(
            selection.playerSelectedBattleBotType,
            Is.EqualTo(UISelectToGameVersusAI.BattleBotType.Explo1)
                .Or.EqualTo(UISelectToGameVersusAI.BattleBotType.Explo2)
                .Or.EqualTo(UISelectToGameVersusAI.BattleBotType.Mage1)
                .Or.EqualTo(UISelectToGameVersusAI.BattleBotType.Mage2));
    }

    private T CreateComponent<T>() where T : Component
    {
        testObject = new GameObject(typeof(T).Name);
        return testObject.AddComponent<T>();
    }
}

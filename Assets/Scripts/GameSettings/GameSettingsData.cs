// GameSettingsData.cs
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameSettingsData
{
    [Header("Partida")]
    public float matchDurationSeconds = 180f; // 180 = 3 min

    [Header("Animales")]
    public AnimalSpawnBoostTiming animalBoostTiming = AnimalSpawnBoostTiming.LastThird;
    [Range(20, 100)] public int animalSpawnBoostPercent = 60;
    public float baseSpawnIntervalSeconds = 4f; // 0 = Desactivado

    [Header("Objetos")]
    public TierWeights rarityWeights = TierWeights.Standard;
    public TypeWeights categoryWeights = TypeWeights.Default;
    public bool useAllItemsWhenListEmpty = true;
    public List<GameObject> allowedItemPrefabs = new();

    [Header("Cooldown dinámico")]
    public CooldownRubberBandConfig cooldownRubberBand = CooldownRubberBandConfig.Standard;
}
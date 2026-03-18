using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;




//System.Serializable
public abstract class Character : ScriptableObject
{
    public string name;
    public int health;
    public List<string> abilities; // Lista de habilidades del personaje

    /*public Character(string name, int health, int damage, List<string> abilities)
    {
        this.name = name;
        this.health = health;
        //this.damage = damage;
        this.abilities = abilities;
        //this.animator = animator;
    }
    */
}


[CreateAssetMenu(fileName = "CharacterData", menuName = "Game/Character Data")]
public class CharacterData : Character
{
    public RuntimeAnimatorController animatorController;
    public RuntimeAnimatorController habilitiesController;
    public AssetReferenceGameObject characterPrefab;
}


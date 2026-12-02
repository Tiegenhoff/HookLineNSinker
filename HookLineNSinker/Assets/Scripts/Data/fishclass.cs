using HookLineNSinker;
using UnityEngine;

public class Fishclass : MonoBehaviour
{
    public string title;
    public float catchrate;
    public float weight;
    public int money;
    public Rarity type;

    // added this (use an Enum for the different types but generally it'll be something like 1 = catfish)
    // anyways the important part is the number anyways the enum just makes it easier on us (don't worry about it too much)
    // Identifies the species of this fish using your Fish enum
    public Fish fishType;
    // Identifies the depth tier where this fish belongs
    public FishingDepth fishingDepth;
    
    // Called once after a fish has been instantiated for a catch.
    public void RollRarity()
    {
        type = new Rarity("Common", 1f).randomrarity();
    }

    public int getmoney()
    {
        return (int)(money * (type != null ? type.getmutiplyer() : 1f));
    }
    public string gettitle()
    {
        return title;
    }
    public float getcatchrate()
    {
        return catchrate;
    }
    public float getweight()
    {
        return weight;
    }
}

// Allows this script to use IEnumerator
using System.Collections;

// Allows this script to use List<T>, which is used to store fish
using System.Collections.Generic;
using UnityEngine;

// Keeps all of the casting-related code inside the project's namespace
namespace HookLineNSinker
{
    // Stores all fixed values used by the casting system
    public static class CastingConstants
    {
        // Stores the shortest possible amount of time that the casting function can wait
        public const float MIN_WAIT_SECONDS = 8f;

        // Stores the longest ppossible amount of time that the casting function can wait
        public const float MAX_WAIT_SECONDS = 15f;

        // Stores the smallest possible value that the random catch roll can produce
        public const float MIN_ROLL_VALUE = 0f;

        // Stores the largest possible value that the random catch roll can produce
        public const float MAX_ROLL_VALUE = 100f;

        // Stores the smallest valid catch rate that a fish can have
        public const float MIN_CATCH_RATE = 0f;
    }

    // Makes this class visible in the Unity Inspector while still allowing it to be serialized
    [System.Serializable]

    // Stores one fish and the enum name used to identify that fish
    public class FishEntry
    {
        // Stores the enum that identifies which fish this entry represents
        [SerializeField] private Fish fishType;

        // Stores a reference to the actual fishclass component
        [SerializeField] private Fishclass fish;

        // Allows other parts of the casting script to read the fish enum
        public Fish FishType => fishType;

        // Allows other parts of the casting script to acces the fishclass script
        public Fishclass Fish => fish;
    }

    // Makes this class visible in the Unity Inspector while still allowing it to be serialized
    [System.Serializable]

    // Stores all of the fish that can be caught at one particular depth
    public class DepthFishList
    {
        // Stores the depth that these fish belong to
        [SerializeField] private int depth;

        // Stores every fish that can be caught at this depth
        [SerializeField] private List<FishEntry> fish = new List<FishEntry>();

        // Allows the casting script to read the depth without directly changing it
        public int Depth => depth;

        // Allows the casting script to access the fish assigned to this depth
        public List<FishEntry> Fish => fish;
    }

    // Creates the main MonoBehaviour that will control the casting process
    public class CastingFunction : MonoBehaviour
    {
        // Stores all of the depth groups and the fish available at each depth
        [SerializeField] private List<DepthFishList> fishByDepth = new List<DepthFishList>();

        // Stores the currently running coroutine so that we can stop it when necessary
        private Coroutine castingCoroutine;

        // Stores a reference to the separate catch function script
        [SerializeField] private CatchFunction catchFunction;

        // Returns the prefabs used to rebuild caught-fish entries after restarting.
        public IEnumerable<Fishclass> GetConfiguredFish()
        {
            HashSet<Fishclass> seen = new HashSet<Fishclass>();
            foreach (DepthFishList group in fishByDepth)
            {
                if (group == null || group.Fish == null) continue;
                foreach (FishEntry entry in group.Fish)
                    if (entry != null && entry.Fish != null && seen.Add(entry.Fish))
                        yield return entry.Fish;
            }
        }

        // Starts the casting process using the depth provided by the caller
        public void Cast(int depth)
        {
            // Checks whether another casting coroutine is already running
            if (castingCoroutine != null)
            {
                // Stopes the currently running casting coroutine so that two casting processes do not run at the same time
                StopCoroutine(castingCoroutine);

                // Clears the reference to the old cororutine because it is no longer running
                castingCoroutine = null;
            }

            // Checks whether a catch function has been assigned in the Unity inspector
            if (catchFunction == null)
            {
                // Prints a warning so we know the catch function reference is missing
                Debug.LogWarning("CastingFunction does not have a CatchFunction assigned.");

                // Stops the casting process because there is nowhere to send the selected fish
                return;
            }

            // Starts the casting coroutine and gives it the depth that the player is fishing at
            castingCoroutine = StartCoroutine(CastingRoutine(depth));
        }

        // Handles the repeated waiting, rolling, fish selection, and catching process
        private IEnumerator CastingRoutine(int depth)
        {
            // Creates an infintie loop so the fishing process continues until it is stopped
            while (true)
            {
                // Creates a random waiting time between the minimum and maximum wait times
                float waitTime = Random.Range(CastingConstants.MIN_WAIT_SECONDS, CastingConstants.MAX_WAIT_SECONDS);
                var main = GetComponent<MainSystem>();
                if (main != null) waitTime *= 1f - main.EquippedBaitWaitReduction;

                // Waits for the randomly selected amount of time before attempting to catch a fish
                yield return new WaitForSeconds(waitTime);

                // Roll for a fish at this depth. If nothing qualifies, wait and roll again.
                Fishclass selectedFish = SelectFish(depth);

                // Checks whether a valid fish was found
                if (selectedFish != null)
                {
                    // Sends the depth and selected fish to the Catch function
                    if (catchFunction.Catch(depth, selectedFish))
                    {
                        castingCoroutine = null;
                        yield break;
                    }
                }
            }
        }

        // Selects one fish in proportion to its catch weight at this depth
        // Roll 0-100 once per attempt and choose the lowest threshold that contains it.
        // Thresholds are cumulative: a roll above every threshold means no bite.
        private Fishclass SelectFish(int depth)
        {
            DepthFishList group = GetFishForDepth(depth);
            if (group == null || group.Fish.Count == 0)
            {
                Debug.LogWarning("No fish have been configured for depth " + depth + ".");
                return null;
            }

            float roll = Random.Range(0f, 100f);
            float lowestThreshold = float.MaxValue;
            List<Fishclass> tied = new List<Fishclass>();
            foreach (FishEntry entry in group.Fish)
            {
                if (entry == null || entry.Fish == null) continue;
                float threshold = entry.Fish.catchrate;
                if (threshold <= 0f || threshold > 100f || roll >= threshold) continue;
                if (threshold < lowestThreshold)
                {
                    lowestThreshold = threshold;
                    tied.Clear();
                    tied.Add(entry.Fish);
                }
                else if (threshold == lowestThreshold)
                {
                    tied.Add(entry.Fish);
                }
            }
            return tied.Count == 0 ? null : tied[Random.Range(0, tied.Count)];
        }

        // Finds the fish list associated with the depth passed into the casting function
        private DepthFishList GetFishForDepth(int depth)
        {
            // Loops through every configured depth group
            foreach (DepthFishList depthFish in fishByDepth)
            {
                // Checks whether the current depth group is missing
                if (depthFish == null)
                {
                    // Skips the missing depth group and continues searching
                    continue;
                }

                // Checks whether this depth group matches the requested depth
                if (depthFish.Depth == depth)
                {
                    // Returns the matching depth group
                    return depthFish;
                }
            }

            // Returns null because no matching depth group was found
            return null;
        }

        // Apply a changed depth to an active wait; a fish already biting is left alone.
        public void UpdateCastingDepth(int depth)
        {
            if (castingCoroutine != null)
                Cast(depth);
        }

        // Stops the current casting process when another script tell this object to stop casting
        public void StopCasting()
        {
            // Checks whether a casting coroutine is currently running.
            if (castingCoroutine != null)
            {
                // Stops the currently running casting coroutine
                StopCoroutine(castingCoroutine);

                // Clears the coroutine reference because the coroutine is no longer running
                castingCoroutine = null;
            }
        }

        // Runs automatically when this GameObject is destroyed
        private void OnDestroy()
        {
            // Checks whether a casting coroutine is currently running
            if (castingCoroutine != null)
            {
                // Stops the casting coroutine so it does not continue running after this object is destroyed
                StopCoroutine(castingCoroutine);

                // Clears the coroutine reference because the object is being destoryed
                castingCoroutine = null;
            }
        }
    }
}

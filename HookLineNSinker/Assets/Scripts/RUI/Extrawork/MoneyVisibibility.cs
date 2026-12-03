using UnityEngine;

public class MoneyVisibibility : MonoBehaviour
{
    private bool hasBeenVisible;
    private void OnBecameVisible()
    {
        hasBeenVisible = true;
    }

    private void OnBecameInvisible()
    {
        if (!hasBeenVisible) return;

        Destroy(gameObject);
    }
}

using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ClickToCollect : MonoBehaviour
{
    private Collectible collectible;

    private void Awake()
    {
        collectible = GetComponent<Collectible>();
    }

    private void OnMouseDown()
    {
        if (collectible != null)
        {
            collectible.Collect(gameObject);
        }
    }
}
using TMPro;
using UnityEngine;

// Ilagay sa Player.
public class PlayerGarlic : MonoBehaviour
{
    [Header("Gamit")]
    [SerializeField] private KeyCode useKey = KeyCode.G;
    [SerializeField] private int maxCarry = 3;          // pinakamaraming puwedeng dalhin
    [SerializeField] private float repelRange = 15f;    // gaano kalapit dapat ang enemy
    [SerializeField] private float spawnPause = 30f;    // segundo na walang bagong enemy

    [Header("UI (lalabas lang kapag may hawak)")]
    [SerializeField] private GameObject garlicIcon;
    [SerializeField] private TMP_Text countText;        // optional

    private int _count;

    void Start()
    {
        RefreshUI();    // nakatago sa simula
    }

    void Update()
    {
        if (_count > 0 && Input.GetKeyDown(useKey)) UseGarlic();
    }

    public bool TryPickUp()
    {
        if (_count >= maxCarry) return false;

        _count++;
        RefreshUI();
        return true;
    }

    private void UseGarlic()
    {
        bool repelled = false;

        foreach (AIEnemyController enemy in FindObjectsOfType<AIEnemyController>())
        {
            Vector3 offset = enemy.transform.position - transform.position;
            offset.y = 0f;    // layo sa sahig lang, dahil nasa ilalim ang pivot ng enemy
            if (offset.magnitude > repelRange) continue;

            Destroy(enemy.gameObject);
            repelled = true;
        }

        if (!repelled) return;    // walang malapit, hindi mababawas ang bawang

        _count--;
        RefreshUI();

        foreach (RandomEnemySpawner spawner in FindObjectsOfType<RandomEnemySpawner>())
            spawner.PauseSpawning(spawnPause);
    }

    private void RefreshUI()
    {
        if (garlicIcon != null) garlicIcon.SetActive(_count > 0);

        if (countText != null)
        {
            countText.text = "x" + _count;
            countText.gameObject.SetActive(_count > 0);
        }
    }
}
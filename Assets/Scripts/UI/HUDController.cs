using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HUDController : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Cart cart;

    [Header("Прочность")]
    [SerializeField] private Slider durabilitySlider;
    [SerializeField] private TMP_Text durabilityText;

    [Header("Инвентарь")]
    [SerializeField] private TMP_Text cabbageCountText;
    [SerializeField] private TMP_Text repairCountText;
    [SerializeField] private TMP_Text inventoryCapacityText;

    [Header("Прогресс")]
    [SerializeField] private TMP_Text deliveredCabbageText;

    [Header("Конец игры")]
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button restartButton;

    private bool isGameEnded;
    private float lastDurability = -1f;
    private int requiredCabbage;

    private void OnEnable()
    {
        inventory.OnInventoryChanged += UpdateInventoryUI;
        inventory.OnInventoryChanged += UpdateProgressUI;

        restartButton.onClick.AddListener(RestartGame);
    }

    private void OnDisable()
    {
        inventory.OnInventoryChanged -= UpdateInventoryUI;
        inventory.OnInventoryChanged -= UpdateProgressUI;
        restartButton.onClick.RemoveListener(RestartGame);
    }

    private void Start()
    {
        GameObject spawner = GameObject.Find("ChestSpawner");
        requiredCabbage = spawner.GetComponent<ChestSpawner>().GetRequiredCabbage();
        endGamePanel.SetActive(false);
        UpdateInventoryUI();
        UpdateDurabilityUI();
        UpdateProgressUI();
    }

    private void Update()
    {
        if (isGameEnded)
            return;

        if (lastDurability != cart.CurrentDurability)
        {
            UpdateDurabilityUI();
        }

        if (cart.CurrentDurability <= 0)
        {
            ShowDefeat();
        }
    }

    public void UpdateInventoryUI()
    {
        cabbageCountText.text =
            $"Капуста: {inventory.GetItemCount(ItemType.Cabbage)}";

        repairCountText.text =
            $"Материалы: {inventory.GetItemCount(ItemType.RepairMaterial)}";

        inventoryCapacityText.text =
            $"Инвентарь: {inventory.ItemCount}/{inventory.Capacity}";
    }

    public void UpdateDurabilityUI()
    {
        durabilitySlider.maxValue = cart.MaxDurability;
        durabilitySlider.value = cart.CurrentDurability;
        durabilityText.text = $"Прочность: {cart.CurrentDurability:0}/{cart.MaxDurability:0}";
        lastDurability = cart.CurrentDurability;
    }

    public void UpdateProgressUI()
    {
        deliveredCabbageText.text = $"Доставлено: {cart.DeliveredCabbage}/{requiredCabbage}";
        if (cart.DeliveredCabbage >= requiredCabbage)
            ShowVictory();
    }

    public void ShowVictory()
    {
        if (isGameEnded)
            return;

        isGameEnded = true;

        resultText.text = "ПОБЕДА!";
        resultText.color = Color.green;

        endGamePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ShowDefeat()
    {
        if (isGameEnded)
            return;

        isGameEnded = true;

        resultText.text = "ПОРАЖЕНИЕ!";
        resultText.color = Color.red;

        endGamePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
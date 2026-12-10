using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PuzzleTestLevel : MonoBehaviour, IPuzzleSystem, ILevelPuzzleSetup
{
    [Header("Scene References")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private Transform player;

    [Header("Puzzle Prefabs")]
    [SerializeField] private PuzzleVisual platePrefab;
    [SerializeField] private PuzzleVisual leverPrefab;
    [SerializeField] private PuzzleVisual doorPrefab;
    [SerializeField] private PuzzleVisual hazardPrefab;
    [SerializeField] private PuzzleVisual exitPrefab;
    [SerializeField] private PuzzleVisual cheesePrefab;

    [Header("Hazard Settings")]
    [SerializeField] private int hazardDamage = 10;
    [SerializeField] private float damageInterval = 0.5f;

    [Header("Cheese Settings")]
    [SerializeField] private int cheeseHealAmount = 20;

    private PuzzleSystem puzzleSystem;

    private readonly List<PressurePlateElement> plates =
        new List<PressurePlateElement>();

    private readonly List<LeverElement> levers =
        new List<LeverElement>();

    private readonly List<DoorElement> doors =
        new List<DoorElement>();

    private readonly List<HazardElement> hazards =
        new List<HazardElement>();

    private readonly List<CheeseElement> cheeses =
        new List<CheeseElement>();

    private ExitElement exit;

    private readonly Dictionary<PuzzleElement, PuzzleVisual>
        visuals = new Dictionary<PuzzleElement, PuzzleVisual>();

    private readonly Dictionary<HazardElement, Vector2Int>
        hazardCells = new Dictionary<HazardElement, Vector2Int>();

    private readonly Dictionary<HazardElement, float>
        nextDamageTimes = new Dictionary<HazardElement, float>();

    private readonly Dictionary<DoorElement, MazeGate>
        doorGates = new Dictionary<DoorElement, MazeGate>();

    private IGeneratedMaze generatedMaze;
    private Button mobileLeverButton;
    private bool mobileInteractRequested;

    private readonly HashSet<CheeseElement> collectedCheeses =
        new HashSet<CheeseElement>();

    public bool AllObjectivesComplete =>
        puzzleSystem != null && puzzleSystem.AllObjectivesComplete;

    public int CheeseCount => collectedCheeses.Count;

    public int TotalCheeseCount => cheeses.Count;

    private void Awake()
    {
        if (tilemap == null || player == null ||
            playerManager == null)
        {
            Debug.LogError(
                "Assign Tilemap, Player and PlayerManager.");
            enabled = false;
            return;
        }

        if (platePrefab == null || leverPrefab == null ||
            doorPrefab == null || hazardPrefab == null ||
            exitPrefab == null || cheesePrefab == null)
        {
            Debug.LogError("Assign all six required puzzle prefabs.");
            enabled = false;
            return;
        }

        if (Application.isMobilePlatform || Touchscreen.current != null)
            CreateMobileLeverButton();

        BuildTestPuzzles();
    }

    private void CreateMobileLeverButton()
    {
        Canvas canvas = null;
        CanvasScaler[] canvasScalers = FindObjectsByType<CanvasScaler>();
        foreach (CanvasScaler canvasScaler in canvasScalers)
        {
            if (canvasScaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
            {
                canvas = canvasScaler.GetComponent<Canvas>();
                if (canvas != null)
                    break;
            }
        }

        if (canvas == null)
        {
            Debug.LogError("PuzzleTestLevel: mobile lever interaction requires a screen-space Canvas.", this);
            return;
        }

        TextMeshProUGUI sourceText = FindAnyObjectByType<TextMeshProUGUI>();
        if (sourceText == null || sourceText.font == null)
        {
            Debug.LogError("PuzzleTestLevel: mobile lever interaction requires a TextMeshPro font asset.", this);
            return;
        }

        GameObject buttonObject = new GameObject(
            "Mobile Lever Interaction",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Button));
        buttonObject.layer = canvas.gameObject.layer;
        buttonObject.transform.SetParent(canvas.transform, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = Vector2.zero;
        buttonRect.anchorMax = Vector2.zero;
        buttonRect.pivot = Vector2.zero;
        buttonRect.anchoredPosition = new Vector2(40f, 180f);
        buttonRect.sizeDelta = new Vector2(260f, 104f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.1f, 0.3f, 0.65f, 0.95f);

        mobileLeverButton = buttonObject.GetComponent<Button>();
        mobileLeverButton.targetGraphic = buttonImage;
        mobileLeverButton.onClick.AddListener(() => mobileInteractRequested = true);
        mobileLeverButton.gameObject.SetActive(false);

        GameObject labelObject = new GameObject(
            "Label",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        labelObject.layer = canvas.gameObject.layer;
        labelObject.transform.SetParent(buttonObject.transform, false);

        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.font = sourceText.font;
        label.fontSize = Mathf.Max(28f, sourceText.fontSize);
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.text = "Use Lever";
    }

    private bool HasAvailableLeverAt(Vector2Int cell)
    {
        foreach (LeverElement lever in levers)
        {
            if (!lever.IsResolved && lever.Cell == cell)
                return true;
        }

        return false;
    }

    private void BuildTestPuzzles()
    {
        // ---------------------------------
        // PRESSURE PLATES
        // ---------------------------------

        var plate1 = new PressurePlateElement(
            new Vector2Int(-10, -7));

        var plate2 = new PressurePlateElement(
            new Vector2Int(0, -7));

        var plate3 = new PressurePlateElement(
            new Vector2Int(-8, 0));

        plates.Add(plate1);
        plates.Add(plate2);
        plates.Add(plate3);

        // ---------------------------------
        // LEVERS
        // ---------------------------------

        var lever1 = new LeverElement(
            new Vector2Int(-5, -5));

        var lever2 = new LeverElement(
            new Vector2Int(5, -3));

        levers.Add(lever1);
        levers.Add(lever2);

        // ---------------------------------
        // CHEESE COLLECTIBLES
        // ---------------------------------

        var cheese1 = new CheeseElement(
            new Vector2Int(-11, -3), cheeseHealAmount);

        var cheese2 = new CheeseElement(
            new Vector2Int(-4, 0), cheeseHealAmount);

        var cheese3 = new CheeseElement(
            new Vector2Int(0, 1), cheeseHealAmount);

        var cheese4 = new CheeseElement(
            new Vector2Int(5, 1), cheeseHealAmount);

        var cheese5 = new CheeseElement(
            new Vector2Int(-2, -9), cheeseHealAmount);

        cheeses.Add(cheese1);
        cheeses.Add(cheese2);
        cheeses.Add(cheese3);
        cheeses.Add(cheese4);
        cheeses.Add(cheese5);

        // ---------------------------------
        // DOORS AND HAZARDS
        // Each has exactly one trigger.
        // ---------------------------------

        var door1 = new DoorElement(plate1);
        var door2 = new DoorElement(plate2);
        var door3 = new DoorElement(lever2);

        var hazard1 = new HazardElement(lever1);
        var hazard2 = new HazardElement(plate3);

        doors.Add(door1);
        doors.Add(door2);
        doors.Add(door3);

        hazards.Add(hazard1);
        hazards.Add(hazard2);

        // Hazard locations.
        hazardCells.Add(
            hazard1, new Vector2Int(8, 1));

        hazardCells.Add(
            hazard2, new Vector2Int(-6, 0));

        foreach (HazardElement hazard in hazards)
        {
            nextDamageTimes.Add(hazard, 0f);
        }

        // ---------------------------------
        // EXIT
        // All five cheeses are required.
        // ---------------------------------

        var objectives = new List<PuzzleElement>();

        objectives.AddRange(cheeses);

        exit = new ExitElement(objectives);

        // ---------------------------------
        // PUZZLE SYSTEM
        // ---------------------------------

        var elements = new List<PuzzleElement>();

        elements.AddRange(plates);
        elements.AddRange(levers);
        elements.AddRange(doors);
        elements.AddRange(hazards);
        elements.AddRange(cheeses);

        puzzleSystem = new PuzzleSystem(elements, exit);

        puzzleSystem.OnExitUnlocked += () =>
        {
            Debug.Log("All five cheeses collected! Exit unlocked.");
        };

        // ---------------------------------
        // SPAWN VISUALS
        // ---------------------------------

        for (int i = 0; i < plates.Count; i++)
        {
            Spawn(
                platePrefab,
                plates[i],
                plates[i].Cell,
                "Pressure Plate " + (i + 1)
            );
        }

        for (int i = 0; i < levers.Count; i++)
        {
            Spawn(
                leverPrefab,
                levers[i],
                levers[i].Cell,
                "Lever " + (i + 1)
            );
        }

        for (int i = 0; i < cheeses.Count; i++)
        {
            Spawn(
                cheesePrefab,
                cheeses[i],
                cheeses[i].Cell,
                "Cheese"
            );
        }

        SpawnFixedMazeDoor(door1,
            new Vector2Int(-11, 4), Vector2Int.right, "Door 1");

        SpawnFixedMazeDoor(door2,
            new Vector2Int(5, 2), Vector2Int.right, "Door 2");

        SpawnFixedMazeDoor(door3,
            new Vector2Int(-2, 2), Vector2Int.right, "Door 3");

        Spawn(hazardPrefab, hazard1,
            hazardCells[hazard1], "Hazard 1");

        Spawn(hazardPrefab, hazard2,
            hazardCells[hazard2], "Hazard 2");

        Spawn(exitPrefab, exit,
            new Vector2Int(7, 2), "Exit");
    }

    public void ConfigureForLevel(LevelConfig level, IMazeQuery maze, int seed)
    {
        ClearPuzzleLayout();

        generatedMaze = maze as IGeneratedMaze;
        if (generatedMaze == null)
            throw new InvalidOperationException(
                "Randomized puzzle setup requires a generated maze.");

        const int plateCount = 4;
        const int leverCount = 3;
        const int hazardCount = 4;
        int cheeseCount = level.PuzzlesRequired;
        if (cheeseCount < leverCount)
            throw new InvalidOperationException(
                $"Level {level.MazeWidth}x{level.MazeHeight} needs at least {leverCount} cheese for its generated gates.");

        List<MazeGate> gates = generatedMaze.CreateGates(
            leverCount,
            minimumRegionCellCount: 4,
            minimumAccessibleCellCount:
                plateCount + leverCount + cheeseCount - leverCount,
            seed: seed);

        HashSet<Vector2Int> gatedCells = new HashSet<Vector2Int>();
        foreach (MazeGate gate in gates)
            gatedCells.UnionWith(gate.BlockedRegionCells);

        List<Vector2Int> accessibleCells = GetPlacementCells(
            maze,
            level.MazeWidth,
            level.MazeHeight,
            gatedCells);
        int accessibleElementCount =
            plateCount + leverCount + cheeseCount - gates.Count;
        List<Vector2Int> routeCells =
            generatedMaze.FindPath(maze.SpawnCell, maze.ExitCell);
        HashSet<Vector2Int> accessibleCellSet =
            new HashSet<Vector2Int>(accessibleCells);
        List<Vector2Int> routePlacementCells = new List<Vector2Int>();
        foreach (Vector2Int cell in routeCells)
        {
            if (accessibleCellSet.Contains(cell))
                routePlacementCells.Add(cell);
        }
        if (routePlacementCells.Count >= accessibleElementCount)
            accessibleCells = routePlacementCells;

        System.Random random = new System.Random(seed);
        HashSet<Vector2Int> occupiedCells = new HashSet<Vector2Int>();

        for (int i = 0; i < plateCount; i++)
        {
            PressurePlateElement plate = new PressurePlateElement(
                TakeRandomCell(accessibleCells, occupiedCells, random));
            plates.Add(plate);
        }

        for (int i = 0; i < leverCount; i++)
        {
            LeverElement lever = new LeverElement(
                TakeRandomCell(accessibleCells, occupiedCells, random));
            levers.Add(lever);
        }

        List<Vector2Int> hazardLocations = new List<Vector2Int>();
        for (int i = 0; i < gates.Count; i++)
        {
            MazeGate gate = gates[i];
            occupiedCells.Add(gate.CheeseCell);
            cheeses.Add(new CheeseElement(gate.CheeseCell, cheeseHealAmount));
            hazardLocations.Add(gate.SpikeCell);
            occupiedCells.Add(gate.SpikeCell);
        }

        for (int i = gates.Count; i < hazardCount; i++)
        {
            List<Vector2Int> gatedPlacementCells = new List<Vector2Int>();
            foreach (Vector2Int cell in gatedCells)
            {
                if (!occupiedCells.Contains(cell) &&
                    cell != maze.SpawnCell &&
                    cell != maze.ExitCell)
                    gatedPlacementCells.Add(cell);
            }

            Vector2Int hazardCell = TakeRandomCell(
                gatedPlacementCells,
                occupiedCells,
                random);
            hazardLocations.Add(hazardCell);
        }

        for (int i = gates.Count; i < cheeseCount; i++)
        {
            Vector2Int cheeseCell = TakeRandomCell(
                accessibleCells,
                occupiedCells,
                random);
            cheeses.Add(new CheeseElement(cheeseCell, cheeseHealAmount));
        }

        for (int i = 0; i < hazardCount; i++)
        {
            HazardElement hazard = new HazardElement(plates[i]);
            hazards.Add(hazard);
            hazardCells.Add(hazard, hazardLocations[i]);
            nextDamageTimes.Add(hazard, 0f);
        }

        for (int i = 0; i < gates.Count; i++)
        {
            DoorElement door = new DoorElement(levers[i]);
            doors.Add(door);
            doorGates.Add(door, gates[i]);
        }

        exit = new ExitElement(new List<PuzzleElement>(cheeses));

        List<PuzzleElement> elements = new List<PuzzleElement>();
        elements.AddRange(plates);
        elements.AddRange(levers);
        elements.AddRange(doors);
        elements.AddRange(hazards);
        elements.AddRange(cheeses);
        puzzleSystem = new PuzzleSystem(elements, exit);
        puzzleSystem.OnExitUnlocked += () =>
            Debug.Log("All cheese collected! Exit unlocked.");

        for (int i = 0; i < plates.Count; i++)
        {
            Spawn(platePrefab, plates[i], plates[i].Cell, "Pressure Plate " + (i + 1));
        }

        for (int i = 0; i < levers.Count; i++)
        {
            Spawn(leverPrefab, levers[i], levers[i].Cell, "Lever " + (i + 1));
        }

        for (int i = 0; i < cheeses.Count; i++)
        {
            Spawn(cheesePrefab, cheeses[i], cheeses[i].Cell, "Cheese");
        }

        for (int i = 0; i < hazards.Count; i++)
        {
            Spawn(hazardPrefab, hazards[i], hazardCells[hazards[i]], "Spike " + (i + 1));
        }

        for (int i = 0; i < doors.Count; i++)
        {
            MazeGate gate = doorGates[doors[i]];
            Vector3 firstCell = maze.CellToWorld(gate.AccessibleCell);
            Vector3 secondCell = maze.CellToWorld(gate.BlockedCell);
            Vector3 doorPosition = (firstCell + secondCell) * 0.5f;
            Vector3 passageDirection = secondCell - firstCell;
            Quaternion doorRotation = GetGateRotation(passageDirection);
            PuzzleVisual doorVisual = SpawnAtWorld(
                doorPrefab,
                doors[i],
                doorPosition,
                doorRotation,
                "Door " + (i + 1));
            float cellDistance = Vector3.Distance(firstCell, secondCell);
            float gateThickness = cellDistance * 0.26f;
            Vector2 gateColliderSize =
                new Vector2(cellDistance, gateThickness);
            doorVisual.ConfigureGateCollider(gateColliderSize);
        }

        Spawn(exitPrefab, exit, maze.ExitCell, "Exit");
    }

    private void SpawnFixedMazeDoor(
        DoorElement door,
        Vector2Int cell,
        Vector2Int passageOffset,
        string objectName)
    {
        Vector3Int tileCell = new Vector3Int(cell.x, cell.y, 0);
        Vector3Int adjacentTileCell = new Vector3Int(
            cell.x + passageOffset.x,
            cell.y + passageOffset.y,
            0);
        Vector3 worldPosition = tilemap.GetCellCenterWorld(tileCell);
        Vector3 passageDirection =
            tilemap.GetCellCenterWorld(adjacentTileCell) - worldPosition;
        float cellDistance = passageDirection.magnitude;

        PuzzleVisual visual = SpawnAtWorld(
            doorPrefab,
            door,
            worldPosition,
            GetGateRotation(passageDirection),
            objectName);
        visual.ConfigureGateCollider(
            new Vector2(cellDistance, cellDistance * 0.26f));
    }

    private static Quaternion GetGateRotation(Vector3 passageDirection)
    {
        float doorAngle = Mathf.Repeat(
            Mathf.Atan2(passageDirection.y, passageDirection.x) *
                Mathf.Rad2Deg + 90f,
            180f);
        return Quaternion.Euler(0f, 0f, doorAngle);
    }

    private void ClearPuzzleLayout()
    {
        foreach (PuzzleVisual visual in visuals.Values)
        {
            if (visual != null)
                Destroy(visual.gameObject);
        }

        visuals.Clear();
        plates.Clear();
        levers.Clear();
        doors.Clear();
        hazards.Clear();
        cheeses.Clear();
        hazardCells.Clear();
        nextDamageTimes.Clear();
        doorGates.Clear();
        collectedCheeses.Clear();
        generatedMaze = null;
        exit = null;
        puzzleSystem = null;
    }

    private void Spawn(
        PuzzleVisual prefab,
        PuzzleElement element,
        Vector2Int cell,
        string objectName)
    {
        Vector3Int tileCell =
            new Vector3Int(cell.x, cell.y, 0);

        Vector3 worldPosition =
            tilemap.GetCellCenterWorld(tileCell);

        SpawnAtWorld(prefab, element, worldPosition, Quaternion.identity, objectName);
    }

    private PuzzleVisual SpawnAtWorld(
        PuzzleVisual prefab,
        PuzzleElement element,
        Vector3 worldPosition,
        Quaternion rotation,
        string objectName)
    {
        worldPosition.z = -0.1f;

        PuzzleVisual visual = Instantiate(
            prefab,
            worldPosition,
            rotation,
            transform
        );

        visual.Initialize(element, objectName, Color.white);

        visuals.Add(element, visual);
        return visual;
    }

    public void NotifyPlayerCell(Vector2Int playerCell)
    {
        if (puzzleSystem == null)
            return;

        bool interactPressed = mobileInteractRequested;
        mobileInteractRequested = false;
        interactPressed |=
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        PuzzleContext context = new PuzzleContext(
            playerCell,
            interactPressed
        );

        // Process all puzzle elements.
        puzzleSystem.Tick(context);

        if (mobileLeverButton != null)
            mobileLeverButton.gameObject.SetActive(HasAvailableLeverAt(playerCell));

        // Check cheese collection and healing.
        foreach (CheeseElement cheese in cheeses)
        {
            if (cheese.IsResolved &&
                collectedCheeses.Add(cheese))
            {
                playerManager.Heal(cheeseHealAmount);

                Debug.Log(
                    "Cheese collected: " +
                    collectedCheeses.Count + "/" + cheeses.Count
                );
            }
        }

        // Refresh all puzzle visuals.
        foreach (PuzzleVisual visual in visuals.Values)
        {
            visual.Refresh();
        }

        foreach (KeyValuePair<DoorElement, MazeGate> doorGate in doorGates)
        {
            generatedMaze.SetGateOpen(
                doorGate.Value,
                doorGate.Key.IsOpen);
        }

        // Check every active hazard.
        CheckHazardDamage(playerCell);
    }

    private void CheckHazardDamage(Vector2Int playerCell)
    {
        foreach (HazardElement hazard in hazards)
        {
            if (hazard.IsDisabled)
                continue;

            if (playerCell != hazardCells[hazard])
                continue;

            if (Time.time < nextDamageTimes[hazard])
                continue;

            nextDamageTimes[hazard] =
                Time.time + Mathf.Max(0.1f, damageInterval);

            playerManager.TakeDamage(hazardDamage);
        }
    }

    public void ResetPuzzles()
    {
        if (puzzleSystem == null)
            return;

        collectedCheeses.Clear();

        foreach (HazardElement hazard in hazards)
        {
            nextDamageTimes[hazard] = 0f;
        }

        puzzleSystem.ResetPuzzles();

        foreach (MazeGate gate in doorGates.Values)
            generatedMaze.SetGateOpen(gate, false);

        foreach (PuzzleVisual visual in visuals.Values)
        {
            visual.Refresh();
        }
    }

    private static List<Vector2Int> GetPlacementCells(
        IMazeQuery maze,
        int width,
        int height,
        HashSet<Vector2Int> gatedCells)
    {
        List<Vector2Int> cells = new List<Vector2Int>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = new Vector2Int(x, y);
                if (maze.IsWalkable(cell) &&
                    cell != maze.SpawnCell &&
                    cell != maze.ExitCell &&
                    !gatedCells.Contains(cell))
                    cells.Add(cell);
            }
        }

        return cells;
    }

    private static Vector2Int TakeRandomCell(
        List<Vector2Int> cells,
        HashSet<Vector2Int> occupiedCells,
        System.Random random)
    {
        List<Vector2Int> availableCells = new List<Vector2Int>();
        foreach (Vector2Int cell in cells)
        {
            if (!occupiedCells.Contains(cell))
                availableCells.Add(cell);
        }

        if (availableCells.Count == 0)
            throw new InvalidOperationException(
                "The generated maze has no unoccupied cells for puzzle elements.");

        Vector2Int selected = availableCells[random.Next(availableCells.Count)];
        occupiedCells.Add(selected);
        return selected;
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public sealed class MazeGrid : MonoBehaviour, IInteractable
{
    [SerializeField] private Grid grid;
    [SerializeField] private Tilemap wallMap;
    [SerializeField] private Tilemap pelletMap;
    [SerializeField] private Tilemap alarmBarrierMap;
    [SerializeField] private TileBase pelletTile;
    [SerializeField] private TileBase alarmBarrierTile;
    [SerializeField] private Transform playerSpawn;
    [SerializeField] private Transform guardSpawn;
    [SerializeField] private Transform cameraAnchor;
    [SerializeField] private Transform responderSpawn;
    [SerializeField] private Transform exitMarker;

    private readonly HashSet<Vector2Int> temporaryBlocks = new HashSet<Vector2Int>();
    private readonly HashSet<Vector3Int> originalPelletCells = new HashSet<Vector3Int>();

    public Vector2Int PlayerStart => WorldToCell(playerSpawn.position);
    public Vector2Int GuardStart => WorldToCell(guardSpawn.position);
    public Vector2Int CameraCell => WorldToCell(cameraAnchor.position);
    public Vector2Int ResponderStart => WorldToCell(responderSpawn.position);
    public Vector2Int ExitCell => WorldToCell(exitMarker.position);

    public bool Initialize()
    {
        if (grid == null || wallMap == null || pelletMap == null || alarmBarrierMap == null ||
            pelletTile == null || alarmBarrierTile == null || playerSpawn == null ||
            guardSpawn == null || cameraAnchor == null || responderSpawn == null || exitMarker == null)
        {
            Debug.LogError("Assign the Grid, tilemaps, tiles, and spawn/exit markers on MazeGrid.", this);
            return false;
        }

        originalPelletCells.Clear();
        foreach (Vector3Int cell in pelletMap.cellBounds.allPositionsWithin)
            if (pelletMap.GetTile(cell) == pelletTile)
                originalPelletCells.Add(cell);
        ResetMaze();

        if (!IsWalkable(PlayerStart) || !IsWalkable(GuardStart) || !IsWalkable(CameraCell) ||
            !IsWalkable(ResponderStart) || !IsWalkable(ExitCell))
        {
            Debug.LogError("Place every spawn, camera, and exit marker on a walkable maze cell.", this);
            return false;
        }
        return true;
    }

    public bool IsWalkable(Vector2Int cell)
    {
        Vector3Int tileCell = ToTileCell(cell);
        return wallMap.cellBounds.Contains(tileCell) &&
               !wallMap.HasTile(tileCell) &&
               !alarmBarrierMap.HasTile(tileCell) &&
               !temporaryBlocks.Contains(cell);
    }

    public Vector2Int WorldToCell(Vector2 position)
    {
        Vector3Int cell = grid.WorldToCell(new Vector3(position.x, position.y, 0f));
        return new Vector2Int(cell.x, cell.y);
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        return grid.GetCellCenterWorld(ToTileCell(cell));
    }

    public Vector2Int ClosestWalkableCell(Vector2Int desired)
    {
        if (IsWalkable(desired))
            return desired;

        int maxRadius = wallMap.cellBounds.size.x + wallMap.cellBounds.size.y;
        for (int radius = 1; radius <= maxRadius; radius++)
        for (int x = -radius; x <= radius; x++)
        for (int y = -radius; y <= radius; y++)
        {
            if (Mathf.Abs(x) + Mathf.Abs(y) != radius)
                continue;
            Vector2Int candidate = desired + new Vector2Int(x, y);
            if (IsWalkable(candidate))
                return candidate;
        }
        return PlayerStart;
    }

    public bool BlockTemporarily(Vector2Int cell)
    {
        if (!IsWalkable(cell) || IsSpecialCell(cell) || alarmBarrierTile == null)
            return false;

        temporaryBlocks.Add(cell);
        alarmBarrierMap.SetTile(ToTileCell(cell), alarmBarrierTile);
        return true;
    }

    public void Unblock(Vector2Int cell)
    {
        temporaryBlocks.Remove(cell);
        alarmBarrierMap.SetTile(ToTileCell(cell), null);
    }

    public bool Interact(GameObject actor)
    {
        Vector2Int cell = WorldToCell(actor.transform.position);
        Vector3Int tileCell = ToTileCell(cell);
        if (pelletMap.GetTile(tileCell) != pelletTile)
            return false;

        pelletMap.SetTile(tileCell, null);
        return true;
    }

    public void ResetMaze()
    {
        temporaryBlocks.Clear();
        alarmBarrierMap.ClearAllTiles();
        pelletMap.ClearAllTiles();
        foreach (Vector3Int cell in originalPelletCells)
            pelletMap.SetTile(cell, pelletTile);
    }

    private bool IsSpecialCell(Vector2Int cell)
    {
        return cell == PlayerStart || cell == GuardStart || cell == CameraCell ||
               cell == ResponderStart || cell == ExitCell;
    }

    private static Vector3Int ToTileCell(Vector2Int cell)
    {
        return new Vector3Int(cell.x, cell.y, 0);
    }
}

using Test;
using UnityEngine;

public interface ITile
{
    int X { get; }
    int Y { get; }
    TileData Data { get; }
    bool IsEmpty { get; }
    TileType Type { get; set; }
    void SetPosition(int x, int y);
}

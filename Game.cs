using System;

namespace GameOfLife;

public class Game
{
    private Grid grid, tempGrid;
    private static readonly (int row, int column)[] neighborOffsets =
    [
        (-1, 0),
        (1, 0),
        (0, -1),
        (0, 1),
        (-1, -1),
        (-1, 1),
        (1, -1),
        (1, 1)
    ];

    public bool IsRunning { get; private set; }
    public int Generation { get; private set; } = 0;
    public Game(int width, int height, int cellSize)
    {
        grid = new Grid(width, height, cellSize);
        tempGrid = new Grid(width, height, cellSize);
        grid.FillRandomCells();
    }
    public void Draw()
    {
        grid.Draw();
    }

    public int CountLiveNeighbors(int row, int column)
    {
        int countLiveNeighbors = 0;
        foreach (var (rowOffset, columnOffset) in neighborOffsets)
        {
            int neighborRow = (row + rowOffset + grid.Rows) % grid.Rows;
            int neighborColumn = (column + columnOffset + grid.Columns) % grid.Columns;
            countLiveNeighbors += grid.GetCellValue(neighborRow, neighborColumn) ? 1 : 0;
        }
        return countLiveNeighbors;
    }

    public void NextGeneration()
    {
        for (int row = 0; row < grid.Rows; row++)
        {
            for (int column = 0; column < grid.Columns; column++)
            {
                int liveNeighbors = CountLiveNeighbors(row, column);
                bool isAlive = grid.GetCellValue(row, column);

                bool nextState = liveNeighbors == 3 || (isAlive && liveNeighbors == 2);

                tempGrid.SetCellValue(row, column, nextState);
            }
        }
        (grid, tempGrid) = (tempGrid, grid);
        Generation++;
    }

    public void Start() => IsRunning = true;
    public void Stop() => IsRunning = false;
    public void ToggleRunningState() => IsRunning = !IsRunning;

    public void ToggleCell(int row, int column)
    {
        if (!IsRunning)
        {
            grid.ToggleCell(row, column);
        }
    }

    public void ClearGrid()
    {
        if (!IsRunning)
        {
            Generation = 0;
            grid.ClearAllCells();
        }
    }

    public void RestartGame()
    {
        if (!IsRunning)
        {
            Generation = 0;
            grid.FillRandomCells();
        }
    }

}

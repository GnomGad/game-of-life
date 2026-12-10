using Raylib_cs;

namespace GameOfLife;

public class Grid
{
    private readonly int cellSize;
    private readonly bool[,] cells;

    public int Rows => cells.GetLength(0);
    public int Columns => cells.GetLength(1);
    public Color AliveCellColor { get; set; } = Color.Green;
    public Color NonAliveCellColor { get; set; } = Color.Black;

    public Grid(int width, int height, int cellSize)
    {
        this.cellSize = cellSize;
        cells = new bool[height / cellSize, width / cellSize];
    }

    public void Draw()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                Color color = cells[row, column] ? AliveCellColor : NonAliveCellColor;
                Raylib.DrawRectangle(column * cellSize, row * cellSize, cellSize - 1, cellSize - 1, color);
            }
        }
    }

    public bool IsWithinBounds(int row, int column) => row >= 0 && row < Rows && column >= 0 && column < Columns;

    public void SetCellValue(int row, int column, bool value)
    {
        if (IsWithinBounds(row, column))
            cells[row, column] = value;
    }

    public bool GetCellValue(int row, int column) => IsWithinBounds(row, column) ? cells[row, column] : false;

    public void ToggleCell(int row, int column)
    {
        if (IsWithinBounds(row, column))
        {
            cells[row, column] = !cells[row, column];
        }
    }

    public void FillRandomCells()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                SetCellValue(row, column, Random.Shared.Next(0, 3) == 0);
            }
        }
    }

    public void ClearAllCells()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                SetCellValue(row, column, false);
            }
        }
    }
}
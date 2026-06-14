public interface ICellReader
{
    bool IsCellEmpty(GridPosition pos);
    bool CellContainsTag(GridPosition pos, string tag);
    Cell GetCell(GridPosition pos); // may return null if out-of-bounds or not created
}
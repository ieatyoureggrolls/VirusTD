using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Hosting;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using VirusTD.Interfaces;
using VirusTD.Models;

namespace VirusTD.Components.Layout
{
    public partial class Grid
    {
        //grid dimensions, if no parameters are passed when creating this grid.razor, defaults to a 10 x 10 grid
        [Parameter] public int Width { get; set; } = 10;
        [Parameter] public int Height { get; set; } = 10;

        [Parameter] public GridCell[,] GridCells {  get; set; }

        //This gets the project directory
        [Inject] private IWebHostEnvironment Env { get; set; } = default!;

        //is a property because it relies on an Inject
        private string mapDirectory => Path.Combine(Env.ContentRootPath, "Maps");
        string mapName = "";
        private List<MapItem> mapList = new();
        




        //Starts when blazor creates this component
        protected override void OnInitialized()
        {
            //Gets the name of a map .csv
            var mapsPath = Path.Combine(Env.ContentRootPath, "maps");
            if (Directory.Exists(mapsPath))
            {
                mapList = Directory.GetFiles(mapsPath, "*.csv")
                    .Select(f => new MapItem { Name = Path.GetFileNameWithoutExtension(f) })
                    .OrderBy(m => m.Name)
                    .ToList();
            }
        }

        public class MapItem
        {
            public string Name { get; set; }
        }
        

        private void BuildGrid()
        {
            GridCells = new GridCell[Width, Height];
            int id = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    GridCells[x,y] = new GridCell { Id = id++, X = x, Y = y};
                }
            }
        }

        public GridCell findCell(int x, int y)
        {
            GridCell cellToReturn = null;

            foreach (GridCell cell in GridCells)
            {
                if (cell.X == x && cell.Y == y)
                {
                    cellToReturn = cell;
                }
               
            
            }
            return cellToReturn; 
        }

        private void BuildGrid(CellType[] cellTypes)
        {
            GridCells = new GridCell[Width, Height];
            int id = 0;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    GridCells[x, y] = new GridCell { Id = id++, X = x, Y = y, Type = cellTypes[id] };
                }
            }
        }


        //private void OnClickAddTower(GridCell cell)
        //{
        //    // Tower placement goes here later.
        //    //simple type check
        //    cell.Type = cell.Type == CellType.Buildable ? CellType.Path : CellType.Buildable;
        //    Debug.WriteLine(cell.Type);
        //    Debug.WriteLine(cell.X + "" + cell.Y);
        //}

        private void OnClickAddTower(GridCell cell)
        {

        }

        private GridCell? SelectedCell;

        private void SelectCell(GridCell cell)
        {
            SelectedCell = cell;
        }

        private void HandleKeyDown(KeyboardEventArgs e, GridCell cell)
        {
            switch (e.Key.ToLower())
            {
                case "q":
                    AddOccupent(cell);
                    Debug.WriteLine("Add");
                    break;
                case "e":
                    RemoveOccupent(cell);
                    Debug.WriteLine("Remove");
                    break;

            }
        }

        private void AddZombie(GridCell cell)
        {
            cell.Occupant = new Zombie(cell.X, cell.Y, GridCells);
        }

        private void AddTower(GridCell cell)
        {
            cell.Occupant = new Tower(cell.X, cell.Y, GridCells);
        }
     

        private void RemoveOccupent(GridCell cell)
        {
            if (cell.Occupant != null)
            {
                cell.Occupant = null;
            }
        }

        private void AddOccupent(GridCell cell)
        {
            if (cell.Occupant != null) return;

            
            if (cell.Type == CellType.Path)
            {
                AddZombie(cell);
            }
            else if(cell.Type == CellType.Buildable)
            {  
                AddTower(cell); 
            }
            
        }


        private string GetMapPath(string name) 
        { 
            return Path.Combine(mapDirectory, name + ".csv");
        }
        private async Task<bool> LoadAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Debug.WriteLine("Map name is empty");
                return false;
            }

            string path = GetMapPath(name);
            if (!File.Exists(path))
            {
                Debug.WriteLine($"No map named '{name}'");
                return false;
            }

            try
            {
                string typeList = await File.ReadAllTextAsync(path);
                var types = typeList.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => Enum.Parse<CellType>(s.Trim()))
                    .ToList();

                if (types.Count != GridCells.Length)
                {
                    Debug.WriteLine($"Map '{name}' has {types.Count} cells, grid has {GridCells.Length} cells");
                    return false;
                }
                int typeListIndex = 0;
                for (int x = 0; x < Width; x++)
                {
                    for(int y = 0; y < Height; y++)
                    {
                        GridCells[x,y].Type = types[typeListIndex];
                        typeListIndex++;
                    }
                   
                }
                Debug.WriteLine("Loaded");
                return true;
            }
            catch (Exception ex)
            {
                //Enum.Parse throws if the file contains a value that isn't a CellType
                Debug.WriteLine($"FAILED: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SaveAsync(string name)
        {
            string[,] cellTypes = new string[Width, Height];
            try
            {
                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        cellTypes[x, y] = GridCells[x, y].Type.ToString();
                    }
                }
                //Writes the lines of cell types to /Maps/name.csv
                await File.WriteAllTextAsync(Path.Combine(mapDirectory, name + ".csv"), string.Join(",", cellTypes));
                Debug.WriteLine("Saved");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"FAILED: {ex.Message}");
                return false;
            }
        }
    }
}

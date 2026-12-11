using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Hosting;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using VirusTD.Interfaces;
using VirusTD.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VirusTD.Components.Layout
{
    public partial class Grid
    {
        //grid dimensions, if no parameters are passed when creating this grid.razor, defaults to a 10 x 10 grid
        [Parameter] public int Width { get; set; } = 10;
        [Parameter] public int Height { get; set; } = 10;

        [Parameter] public GridCell[,] GridCells { get; set; }

   

        //This gets the project directory
        [Inject] private IWebHostEnvironment Env { get; set; } = default!;

        //tower cost
        private int TOWER_COST = 10;
        //sell reduction
        private int SELL_REDUCTION = 4;

        //is a property because it relies on an Inject
        private string mapDirectory => Path.Combine(Env.ContentRootPath, "Maps");
        string mapName = "";
        private List<MapItem> mapList = new();
        private List<Tuple<int, int>> pathSequence = new();

        //Reference this for the path sequence. It lists the corridnates of each path cell in sequential ordet. The start cell is the first in the list, the second cell is the second in the list, etc
        public IReadOnlyList<Tuple<int, int>> PathSequence => pathSequence;

        public HomeBase? homeBase => FindHomeBase();

        public HomeBase? FindHomeBase()
        {
            foreach (GridCell cell in GridCells)
            {
                if (cell is HomeBase homeBase)
                {
                    return homeBase;
                }
            }

            return null;
        }





        //Starts when blazor creates this component
        protected override void OnInitialized()
        {
            //Gets the name of a map .csv
            var mapsPath = Path.Combine(Env.ContentRootPath, "Maps");
            if (Directory.Exists(mapsPath))
            {
                mapList = Directory.GetFiles(mapsPath, "*.csv")
                    .Where(f => !f.EndsWith("path.csv"))
                    .Select(f => new MapItem { Name = Path.GetFileNameWithoutExtension(f) })
                    .OrderBy(m => m.Name)
                    .ToList();
            }
        }

        public class MapItem
        {
            public string Name { get; set; }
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
                case "x":
                    //changes cell type between path and buildable
                    cell.Type = cell.Type == CellType.Path ? CellType.Buildable : CellType.Path;
                    break;
                case "z":
                    cell.Type = CellType.PathStart;
                    break;
                case "c":
                    cell.Type = CellType.PathEnd;
                    break;
                case "]":
                    GridCells[cell.X, cell.Y] = new HomeBase
                    {
                        Id = cell.Id,
                        X = cell.X,
                        Y = cell.Y
                    };
                    break;

            }
        }

        private void AddZombie(GridCell cell, List<Tuple<int, int>> pathSequence, int index = 0)
        {
            cell.Occupant = new Zombie(cell.X, cell.Y, GridCells, pathSequence, index);
        }

        private void AddTower(GridCell cell)
        {
            Debug.WriteLine("In Add tower");
            if(homeBase.Money >= TOWER_COST)
            {
                Debug.WriteLine("In if statement");
                cell.Occupant = new Tower(cell.X, cell.Y, GridCells);
                homeBase.deductMoney(TOWER_COST);
                
            }
            StateHasChanged();

        }


        private void RemoveOccupent(GridCell cell)
        {
            if (cell.Occupant != null)
            {
                cell.Occupant = null;
                homeBase.gainMoney(TOWER_COST - SELL_REDUCTION);
            }
        }

        private void AddOccupent(GridCell cell)
        {
            if (cell.Occupant != null) return;


            if (cell.Type == CellType.Path)
            {
                AddZombie(cell, pathSequence);
            }
            else if (cell.Type == CellType.Buildable)
            {
                
                AddTower(cell);
            }
            Debug.WriteLine(cell.X + " " + cell.Y);

        }

        //}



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
                var types = typeList
                    .Split(new[] { ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => Enum.Parse<CellType>(s.Trim()))
                    .ToList();

                if (types.Count != GridCells.Length)
                {
                    Debug.WriteLine($"Map '{name}' has {types.Count} cells, grid has {GridCells.Length} cells");
                    return false;
                }

                int typeListIndex = 0;
                for (int y = 0; y < Height; y++)
                {
                    for (int x = 0; x < Width; x++)
                    {
                        var type = types[typeListIndex];

                        if (type == CellType.HomeBase)
                        {
                            GridCells[x, y] = new HomeBase
                            {
                                Id = GridCells[x, y].Id,
                                X = x,
                                Y = y
                            };
                        }
                        else
                        {
                            GridCells[x, y].Type = type;
                        }

                        typeListIndex++;
                    }
                }

                loadPathSequence(mapDirectory, name);

                Debug.WriteLine("Loaded");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"FAILED: {ex.Message}");
                return false;
            }
        }

        private void loadPathSequence(string pathDirectory, string name)
        {
            pathSequence = new();
            string path = Path.Combine(pathDirectory, name + "path.csv");
            if (!File.Exists(path))
            {
                Debug.WriteLine($"No path sequence found for '{name}'");
                return;
            }

            try
            {
                string pathData = File.ReadAllText(path);
                var pathPoints = pathData
                    .Split(new[] { ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Select(s => s.Split(':'))
                    .Select(arr => new Tuple<int, int>(int.Parse(arr[0]), int.Parse(arr[1])))
                    .ToList();



                pathSequence = new List<Tuple<int, int>>(pathPoints);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"FAILED to load path sequence: {ex.Message}");
            }
        }


        public void DisplayPathSequence()
        {
            for (int i = 0; i < pathSequence.Count; i++)
            {
                Debug.WriteLine($"Cell:{i + 1} X: {pathSequence[i].Item1} Y: {pathSequence[i].Item2}");
            }
        }
    }
}

namespace VirusTD.Models
{
    public static class GameLoop
    {
        

        public static void gameloop(GridCell[,] GridCells) 
        {
   
            foreach (GridCell cell in GridCells) 
            {
                if (cell.Occupant is Tower tower)
                {
                    tower.FindTarget();
                    
                }                   
            }
            
        }

        public static void PreparationLoop() 
        {
        
        }

        public static void RoundLoop() 
        {
            


        }

    }
}

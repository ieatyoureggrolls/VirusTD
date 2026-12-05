using VirusTD.Interfaces;
using System.Diagnostics;

namespace VirusTD.Models
{
    public class Tower : Occupant
    {

        public GridCell[,] TheGrid { get; set; }

        public int Y { get; set; }
        public int X { get; set; }

        public Tower(int x, int y, GridCell[,] grid)
        {
            Y = y;
            X = x;
            TheGrid = grid;
        }

       
        public int Immunity { get; set
            {
                if (value < 0) { value = 0; }
                else if (value > 0) { field = value; }
            }
        } = 10;
        public int Illness { get; set 
            {
                if (value < 0) { value = 0;}
                else if (value > 0) { field = value; }
            }
        } = 0;
        public bool IsInfected { get; set; } = false;
        public int AttackDamage { get; set 
            {
                if (value < 0) { value = 1; }
                else if (value > 0) { field = value; }
            }
        } = 4;
        public int Cost { get; set; } = 10;
        public int Radius { get; set; } = 2;

        public int LowXRange => Math.Max(0, X - Radius);
        public int HighXRange => Math.Min(TheGrid.GetLength(0), X + Radius);
        public int LowYRange => Math.Max(0, Y - Radius);
        public int HighYRange => Math.Min(TheGrid.GetLength(1), Y + Radius);


        public void FindTarget()
        {
            //foreach (GridCell cell in GridCell) 
            //{
            //    if(cell.Occupant)
            //}

            foreach (GridCell cell in TheGrid)
            {
                if (cell.Occupant is Zombie zombie)
                {


                    if (IsWithinRange(zombie))
                    {

                        HitZombie(zombie);
                        if (zombie.health <= 0)
                        {
                            cell.Occupant = null;
                        }
                    }
                    

                }


            }
        }

        public bool IsWithinRange(Zombie zombie) 
        {
            if ((zombie.X <= HighXRange && zombie.X >= LowXRange) && (zombie.Y <= HighYRange && zombie.Y >= LowYRange)) 
            {
                return true;
            }
            

            return false;
        }

        public void HitZombie(Zombie zombie) 
        {

            zombie.health -= this.AttackDamage;
                                   
        }

        public void CheckInfected() 
        {
            if (Illness > Immunity)
            {
                IsInfected = true;
                Radius = 0;
            }
            else if (Illness < Immunity) 
            {
                IsInfected = false;
            }
        }

        
     
        public void Quarantined() 
        {

            Illness--;


        }

        

    }
}

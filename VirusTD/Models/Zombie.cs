using VirusTD.Interfaces;
using System.Diagnostics;

namespace VirusTD.Models
{
    public class Zombie : Occupant
    {

        public GridCell[,] TheGrid { get; set; }
        public int Radius { get; set; } = 1;

        public int X { get; set; }
        public int Y { get; set; }

        public IReadOnlyList<Tuple<int, int>> PathSequence;

        public bool explode;
        public int health = 5;
        public int ExplodeDamage;
        public int attack;

        public int Index { get; set; }

        public Zombie(int x, int y, GridCell[,] grid, IReadOnlyList<Tuple<int, int>> pathSequence, int index)
        {
            X = x;
            Y = y;
            TheGrid = grid;
            PathSequence = pathSequence;
            Index = index;

        }


         public int LowXRange => Math.Max(0, X - Radius);
        public int HighXRange => Math.Min(TheGrid.GetLength(0), X + Radius);
        public int LowYRange => Math.Max(0, Y - Radius);
        public int HighYRange => Math.Min(TheGrid.GetLength(1), Y + Radius);
        public void FindTarget()
        {
            foreach (GridCell cell in TheGrid)
            {
                if (cell.Occupant is Tower tower)
                {


                    if (IsWithinRange(tower))
                    {
                        AttackTower(tower);
                        
                    }
                    

                }


            }
        }

        public bool IsWithinRange(Tower tower)
        {
            if ((tower.X <= HighXRange && tower.X >= LowXRange) && (tower.Y <= HighYRange && tower.Y >= LowYRange))
            {
                return true;
            }


            return false;
        }

       

        public void AttackTower(Tower tower)
        {
            tower.Illness += tower.Illness + attack;
            tower.CheckInfected();
        }

        internal bool Move()
            //zombie spawns with a wave number
            
        {
            if(Index != PathSequence.Count)
            {

                
                
                this.X = PathSequence[Index].Item1;
                this.Y = PathSequence[Index].Item2;
                this.Index++;
                return false;
            }
            else
            {
                //Is on the cell before homebase
                return true;
            }
            
        }

        private void DamageHomeBase()
        {
            
        }

        static Random rand = new Random();
        public class BasicEnemy
        {
            int health = rand.Next(1, 4);
            int attack = rand.Next(0, 3);
            int speed = 3;
        }


        public class EliteEnemy()
        {
            int health = rand.Next(10, 20);
            int attack = rand.Next(1, 11);
            int speed = 2;
        }

        public class BossEnemy()
        {
            int health = rand.Next(30, 51);
            int attack = rand.Next(12, 26);
            int speed = 1;
        }
    }
}

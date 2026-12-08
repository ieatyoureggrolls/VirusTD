using VirusTD.Interfaces;
using System.Diagnostics;

namespace VirusTD.Models
{
    public class Zombie : Occupant
    {

        public GridCell[,] TheGrid { get; set; }
        

        public int X { get; set; }
        public int Y { get; set; }

        public IReadOnlyList<Tuple<int, int>> PathSequence;

        public bool explode;
        public int health
        {
            get; set
            {
                if(health <= 0)
                {
                    death(homeBase);
                }
            }
        } = 5;
        public int ExplodeDamage;
        public int attack = 1;

        public static int moneyEarn;

        public int Index { get; set; }

        private HomeBase homeBase;

        public Zombie(int x, int y, GridCell[,] grid, IReadOnlyList<Tuple<int, int>> pathSequence, int index, int difficulty = 0)
        {
            X = x;
            Y = y;
            TheGrid = grid;
            PathSequence = pathSequence;
            Index = index;
            homeBase = findHomeBase();
            switch (difficulty) 
            {
                case 1:
                    BasicEnemy(difficulty);
                    break;
                case 2:
                    EliteEnemy(difficulty);
                    break;
                case 3:
                    EliteEnemy(difficulty); 
                    break;
                case 4:
                    EliteEnemy(difficulty);
                    break;
                case 5:
                    BossEnemy(difficulty);
                    break;
                default:
                    BossEnemy(difficulty);
                    break;
            }

        }

        
        



        public int Radius { get; set; } = 1;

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
            tower.Illness += attack;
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
        public  HomeBase findHomeBase()
        {
            HomeBase homeBase = null;
            foreach (GridCell cell in TheGrid)
            {
                if(cell.Type == CellType.HomeBase)
                {
                    homeBase = (HomeBase?)cell;
                }
            }
            return homeBase;
        }

        private void DamageHomeBase(HomeBase homeBase)
        {
            homeBase.GetAttacked(health / 2);
        }

        static Random rand = new Random();
        public void BasicEnemy(int wavenumber)
        {
            health = Convert.ToInt16(rand.Next(1, 8) * ((wavenumber / 3) + 1));
            attack = rand.Next(0, 3);
            moneyEarn = (health / 50) + 1;
        }


        public void EliteEnemy(int wavenumber)
        {
            health = Convert.ToInt16(rand.Next(10, 20) * ((wavenumber / 3) + 1));
            attack = rand.Next(1, 11);
            moneyEarn = (health / 50) + 1;
        }

        public void BossEnemy(int wavenumber)
        {

             health = Convert.ToInt16(rand.Next(30, 51) * ((wavenumber / 3) + 1));
             attack = rand.Next(12, 26);
            moneyEarn = 5;
        }

        public void death(HomeBase homeBase)
        {
            
            homeBase.gainMoney(moneyEarn);
        }
    }
}

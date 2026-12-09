using VirusTD.Interfaces;
using VirusTD.Models;

namespace VirusTD
{
    //Type of cell
    public enum CellType { Buildable, Path, Homebase, PathStart, PathEnd, HomeBase}
    
    public class GridCell 
    {
        public int Id { get; set; }
        //x position
        public int X { get; set; }
        //y position
        public int Y { get; set; }
        public virtual CellType Type { get; set; } = CellType.Buildable;
        //If there is a tower or enemy, this could change. It's meant to be a way to check if a tower or an enemy is on a cell
        public Occupant? Occupant { get; set; }

        
    }

    public class HomeBase : GridCell
    {
        public override CellType Type
        {
            get => CellType.HomeBase;
            set { 
                if(Health < 0)
                {
                    Health = 0;
                }
            } 
        }
        public int Health { get; set
            {
                if (Health <= 0)
                {
                    alive = false;
                }
            } }
        public int Money 
        { get; set 
            {
                if (Money < 0)
                {
                    Money = 0;
                }
            }
        }
        
       
        public bool alive = true;

        public void GetAttacked(int damage)
        {
            Health -= damage;  
        }

        public void gainMoney(int amount)
        {
            Money += amount;
        }

        public void deductMoney(int amount)
        {
            Money -= amount;
        }
    }

}

using System.Collections;
using System.Diagnostics;
using VirusTD.Components.Layout;
using VirusTD.Interfaces;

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


        public int Immunity
        {
            get; set
            {
                if (value < 0) { value = 0; }
                else if (value >= 0) { field = value; }
            }
        } = 10;
        public int Illness
        {
            get; set
            {
                if (value < 0) { value = 0; }
                else if (value >= 0) { field = value; }
            }
        } = 0;
        public bool IsInfected { get; set; } = false;
        public int AttackDamage
        {
            get; set
            {
                if (value < 0) { value = 1; }
                else if (value > 0) { field = value; }
            }
        } = 4;

        public int healthyDamage
        {
            get; set
            {
                if (value < 0) { value = 1; }
                else if (value > 0) { field = value; }
            }
        } = 4;

        public int infectedDamage
        {
            get; set
            {
                if (value < 0) { value = 1; }
                else if (value > 0) { field = value; }
            }
        } = 1;

        public int health { get; set; } = 10;
        public int Cost { get; set; } = 10;
        public int Radius { get; set; } = 2;

        public int LowXRange => Math.Max(0, X - Radius);
        public int HighXRange => Math.Min(TheGrid.GetLength(0), X + Radius);
        public int LowYRange => Math.Max(0, Y - Radius);
        public int HighYRange => Math.Min(TheGrid.GetLength(1), Y + Radius);


        public void FindTarget(HomeBase homeBase)
        {

            if (IsInfected)
            {

                foreach (GridCell cell in TheGrid)
                {
                    if (cell.Occupant is Tower tower)
                    {
                        if (TowerIsWithinRange(tower))
                        {
                            InfectedAttacksTower(tower);
                        }
                    }
                }

            }
            else
            {

                foreach (GridCell cell in TheGrid)
                {

                    if (cell.Occupant is Tower tower && tower.IsInfected == true)
                    {
                        if (TowerIsWithinRange(tower))
                        {
                            AttacksInfectedtower(tower);
                            if (tower.health <= 0)
                            {
                                cell.Occupant = null;
                            }
                        }
                    }

                    if (cell.Occupant is Zombie zombie)
                    {


                        if (ZombieIsWithinRange(zombie))
                        {

                            HitZombie(zombie);
                            if (zombie.health <= 0)
                            {
                                zombie.death(homeBase);
                                cell.Occupant = null;
                            }
                        }


                    }


                }

            }




        }





        public bool ZombieIsWithinRange(Zombie zombie)
        {
            if ((zombie.X <= HighXRange && zombie.X >= LowXRange) && (zombie.Y <= HighYRange && zombie.Y >= LowYRange))
            {
                return true;
            }


            return false;
        }

        public bool TowerIsWithinRange(Tower tower)
        {
            if ((tower.X <= HighXRange+1 && tower.X >= LowXRange+1) && (tower.Y <= HighYRange+1 && tower.Y >= LowYRange+1))
            {
                return true;
            }


            return false;
        }

        public void HitZombie(Zombie zombie)
        {

            zombie.health -= AttackDamage;

        }

        public void InfectedAttacksTower(Tower tower)
        {
            tower.Illness += AttackDamage;
            tower.CheckInfected();
        }

        public void AttacksInfectedtower(Tower tower)
        {
            tower.health -= AttackDamage;

        }

        public void CheckInfected()
        {
            if (Illness >= Immunity)
            {
                IsInfected = true;
                AttackDamage = infectedDamage;
            }
            else if (Illness < Immunity)
            {
                IsInfected = false;
                AttackDamage = healthyDamage;
            }
        }

        public void CureInfection() 
        {
            Illness = 0;
            Immunity += 30;//was 2
            CheckInfected();
        }
        
     
        public void Quarantined() 
        {

            Illness--;


        }




    }
}

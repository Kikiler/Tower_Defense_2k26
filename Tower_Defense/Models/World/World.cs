using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualBasic;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

public class World(int startGold)
{
     public List<Entity> Entities
     {
          get => [..field];

     } = [];
     public Position[,] Grid
     {
          get;

     } = new Position[25, 40];

     public int Budget
     {
          get;
          set;
     } = startGold;

     private readonly int timeInSecBeforeNextWave = 30;

     public int CurrentWave
     {
          get;
          set;
     } = 0;

     

     public void Initialize()
     {
          for (int i = 0; i < 25; i++)
          {
               for (int j = 0; j < 40; j++)
               {
                    Grid[i,j] = new Position(i, j);
               }
          }
          
     }

     public void CreateNexus()
     {
          
     }

     public void CreateTowerAt(int x, int y)
     {
          
     }

     public void CreateMobFactory()
     {
          
     }
     
}
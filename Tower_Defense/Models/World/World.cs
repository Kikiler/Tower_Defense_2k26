using System.Collections.Generic;
using System.Linq;
using Tower_Defense.Models.Entities;
using Tower_Defense.Models.Mobs;
using Tower_Defense.Models.Towers;
using Tower_Defense.Models.Utils;

namespace Tower_Defense.Models.World;

public class World(int startGold)
{
     private List<Entity> _ents = [];
     public List<Entity> Entities
     {
          get => [.._ents];

     }
     
     private Nexus _nexus;
     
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

          _nexus = new Nexus(Grid[13, 39]);

     }
     
     /// <summary>create a tower at [i, j], i and j representing typical iterating pattern for array like data structures </summary>
     public void CreateBaseTowerAt(int i, int j)
     {
          _ents.Add(new BaseTower(Grid[i,j]));
     }

     public void CreateMobFactory()
     {
          
     }
     
     /// <summary>
     /// removes an entity who touched the nexus
     /// this method CHANGES ENTITIES so be careful to NOT give a copy of the list of entities in the world
     /// this method expects to get the real list containing all the entities of the world
     /// </summary>
     public void NexusKillOnTouch()
     {
          foreach (var ent in _ents.ToList())
          {
               if (ent is not Mob)
               {
                    continue;
               }
               if (_nexus.IsAround(ent.Position))
               {
                    _ents.Remove(ent);
               }
          }
     }
     
}
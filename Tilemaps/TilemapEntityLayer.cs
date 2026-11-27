using MonogameLibrary.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace MonogameLibrary.Tilemaps
{
    //public class TilemapEntityLayer : TilemapLayer
    //{
    //    private List<TilemapEntity> _entities = new List<TilemapEntity>();

    //    public TilemapEntityLayer(string name, Vector2 position) : base(name, position)
    //    {

    //    }


    //    public void AddEntity(TilemapEntity entity)
    //    {
    //        _entities.Add(entity);
    //    }


    //    public void RemoveEntity(TilemapEntity entity)
    //    {
    //        for (int i = 0; i < _entities.Count; i++)
    //        {
    //            if (_entities[i] == entity)
    //            {
    //                _entities.RemoveAt(i);
    //            }
    //        }
    //    }


    //    public void RemoveEntityAt(Point index)
    //    {
    //        for (int i = 0; i < _entities.Count; i++)
    //        {
    //            if (_entities[i].Index == index)
    //            {
    //                _entities[i].Destroy();
    //                _entities.RemoveAt(i);
    //            }
    //        }
    //    }


    //    public TilemapEntity GetEntity(Point index)
    //    {
    //        foreach (TilemapEntity entity in _entities)
    //        {
    //            if (entity != null && entity.Index == index)
    //            {
    //                return entity;
    //            }
    //        }
    //        return null;
    //    }


    //    public TilemapEntity GetEntity(int xIndex, int yIndex)
    //    {
    //        foreach (TilemapEntity entity in _entities)
    //        {
    //            if (entity.Index == new Point(xIndex, yIndex))
    //            {
    //                return entity;
    //            }
    //        }
    //        return null;
    //    }


    //    public override void Draw(SpriteBatch spriteBatch)
    //    {
    //        foreach (Entity entity in _entities)
    //        {
    //            if (entity != null)
    //            {
    //                entity.Draw(spriteBatch);
    //            }
    //        }
    //    }
    //}
}

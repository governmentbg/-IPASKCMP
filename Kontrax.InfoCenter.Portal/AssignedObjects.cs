using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.Caching;
using System.Web;

namespace Kontrax.InfoCenter.Portal
{
    public class AssignedObjects
    {
        private static MemoryCache _Cache;
        private static NameValueCollection _Config;

        public AssignedObjects(string name)
        {
            _Config = new NameValueCollection();
            _Cache = new MemoryCache(name, _Config);
        }

        public int this[int id]
        {
            get{ 
                var item = _Cache.Get(id.ToString());
                if (item != null)
                {
                    return (int)item;
                }
                else
                {
                    return -1;
                }
            }
        }

        public List<int> GetAllObjects()
        {
            return _Cache.Select(i => Convert.ToInt32(i.Key)).ToList();
        }

        public void Add(int ObjectID, int UserID){
            _Cache.Add(new CacheItem(ObjectID.ToString(), UserID),
                      new CacheItemPolicy
                      {
                          AbsoluteExpiration = DateTime.Now.AddMinutes(30)
                      });  
        }
    }
}
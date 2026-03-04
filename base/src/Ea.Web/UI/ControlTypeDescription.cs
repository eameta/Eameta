using System;
using System.Collections.Generic;
using Ea.Concurrent;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlTypeDescription
    {
        private readonly Type type;
        private readonly bool inherited;

        private List<ControlAnatomy> allMatched;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="inherited"></param>
        public ControlTypeDescription(Type type, bool inherited)
        {
            this.type = type;
            this.inherited = inherited;
        }

        /// <summary>
        /// 
        /// </summary>
        public Type Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool Inherited
        {
            get { return inherited; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetType"></param>
        /// <returns></returns>
        internal bool IsMatch(Type targetType)
        {
            return inherited ? type.IsAssignableFrom(targetType) : type == targetType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pool"></param>
        /// <param name="results"></param>
        internal void AppendAll(ControlAnatomyPool pool, List<ControlAnatomy> results)
        {
            if (inherited)
            {
                results.AddRange(EnsureFindAll(pool));
            }
            else
            {
                results.Add(pool.Get(type));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pool"></param>
        /// <returns></returns>
        private IEnumerable<ControlAnatomy> EnsureFindAll(ControlAnatomyPool pool)
        {
            return ConcurrentInitializer<List<ControlAnatomy>>.EnsureInitialized(ref allMatched,
                                                                                          delegate
                                                                                              {
                                                                                                  List<ControlAnatomy> cas = new List<ControlAnatomy>();
                                                                                                  foreach (ControlAnatomy ca in pool.GetChildren())
                                                                                                  {
                                                                                                      if (type.IsAssignableFrom(ca.Type))
                                                                                                      {
                                                                                                          cas.Add(ca);
                                                                                                      }
                                                                                                  }
                                                                                                  return cas;
                                                                                              });
        }
    }
}
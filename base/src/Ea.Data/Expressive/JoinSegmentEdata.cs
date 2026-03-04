using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class JoinSegmentEdata
    {
        private Dictionary<string, List<JoinSegmentEdata>> nexts = new Dictionary<string, List<JoinSegmentEdata>>();
        private Edata data;
        private JoinSegmentEdata parent;
        // 连接关系（即从上级到本节点），有正有负
        private JoinSegment joinSegment;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="parent"></param>
        /// <param name="joinSegment"></param>
        public  JoinSegmentEdata(Edata data, JoinSegmentEdata parent, JoinSegment joinSegment)
        {
            this.data = data;
            this.parent = parent;
            this.joinSegment = joinSegment;
        }

        /// <summary>
        /// 
        /// </summary>
        public Edata Data
        {
            get { return data; }
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSegmentEdata Parent
        {
            get { return parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSegment JoinSegment
        {
            get { return joinSegment; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool IsRegistered
        {
            get { return nexts.Count > 0; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nextSegment"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public bool TryGetNext(string nextSegment, out List<JoinSegmentEdata> list)
        {
            return nexts.TryGetValue(nextSegment, out list);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nextSegment"></param>
        /// <param name="list"></param>
        internal void Register(JoinSegment nextSegment, List<JoinSegmentEdata> list)
        {
            if (!nexts.ContainsKey(nextSegment.ToString()))
            {
                nexts.Add(nextSegment.ToString(), list);
            }
        }
    }
}

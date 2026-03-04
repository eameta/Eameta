using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(PurviewPointRight), false)]
    public sealed class PurviewPointRightCollection : RightItemExtensiveRightCollection<PurviewPointRight>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal PurviewPointRightCollection(ModuleRight owner) : base(owner)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool IsAllTrue()
        {
            foreach (PurviewPointRight item in this)
            {
                if (!item.IsAllTrue())
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 是否有最高的完全权限（由于有排它项存在，只能判断是否选中排它项的最高项）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal bool IsHighestTrue(IRunningContext runningContext)
        {
            PurviewPoint root = runningContext.Service<IPurviewPointService>().GetTreeByModule(Owner.ModuleId);

            foreach (PurviewPoint child in root.Children)
            {
                if (!IsTrue(child))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        private bool IsTrue(PurviewPoint root)
        {
            if (!TryGet(root.Id, out PurviewPointRight purviewPointRight) || !purviewPointRight.Value)
            {
                return false;
            }

            if (root.IsExclusiveContainer)
            {
                PurviewPoint highest = root.Children.NullsafeGetHighest();
                return highest == null || IsTrue(highest);
            }
            else if (root.IsExclusive)
            {
                return true;
            }

            //
            foreach(PurviewPoint child in root.Children)
            {
                if (!IsTrue(child))
                {
                    return false;
                }
            }

            return true;
        }
    }
}

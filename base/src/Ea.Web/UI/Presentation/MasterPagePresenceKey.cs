// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using Ea.Meta;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 母版布局标识
    /// </summary>
    public sealed class MasterPagePresenceKey: PresenceKey
    {
        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_LOCAL_ROOT = "MasterPage";

        private readonly Comb id;

        /// <summary>
        /// 母版布局标识
        /// </summary>
        /// <param name="id"></param>
        public MasterPagePresenceKey(Comb id)
        {
            this.id = id;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get { return id; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Presence Load(IRunningContext runningContext)
        {
            string metaPath = BuildMetaPath();
            MetaItem metaItem;
            if (!MetaUtil.TryGetEvery(runningContext, metaPath, false, out metaItem))
            {
                return null;
            }

            MasterPagePresence presence = metaItem.Deserialize<MasterPagePresence>(runningContext.Kernel);
            return presence;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, META_PATH_LOCAL_ROOT, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return MetaUtil.Combine(META_PATH_LOCAL_ROOT, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj is null || !(obj is MasterPagePresenceKey key))
            {
                return false;
            }

            return key != null && key.Id == id;
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(MasterPagePresenceKey op1, MasterPagePresenceKey op2)
        {
            return Equals(op1, op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(MasterPagePresenceKey op1, MasterPagePresenceKey op2)
        {
            return !Equals(op1, op2);
        }

        #region 创建工厂

        /// <summary>
        /// 
        /// </summary>
        internal sealed class Factory : IPresenceKeyFactory
        {
            /// <summary>
            /// 
            /// </summary>
            public string Root
            {
                get { return META_PATH_LOCAL_ROOT; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="pathSegments"></param>
            /// <returns></returns>
            public PresenceKey Create(Kernel kernel, string[] pathSegments)
            {
                return new MasterPagePresenceKey(Plain.DeserializeComb(pathSegments[1]));
            }
        }

        #endregion
    }
}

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
using System.Reflection;
using Ea.Meta;
using Ea.Web.Responsive;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 页面展现标识
    /// </summary>
    public sealed class ResponderPresenceKey: PresenceKey
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal const string META_PATH_LOCAL_ROOT = "Responder";

        private readonly Comb moldId;
        private readonly Comb responderId;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="moldId"></param>
        /// <param name="responderId"></param>
        public ResponderPresenceKey(Comb moldId, Comb responderId)
        {
            this.moldId = moldId;
            this.responderId = responderId;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb MoldId
        {
            get { return moldId; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb ResponderId
        {
            get { return responderId; }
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

            Logger.Context.SetMetaItem(metaItem);
            try
            {
                ResponderPresence presence = metaItem.Deserialize<ResponderPresence>(runningContext.Kernel);
                return presence;
            }
            finally
            {
                Logger.Context.ClearMetaItem();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, META_PATH_LOCAL_ROOT, Plain.Serialize(moldId), Plain.Serialize(responderId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return MetaUtil.Combine(META_PATH_LOCAL_ROOT, Plain.Serialize(moldId), Plain.Serialize(responderId));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return moldId.GetHashCode() ^ responderId.GetHashCode();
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

            if (obj is null || !(obj is ResponderPresenceKey key))
            {
                return false;
            }

            return key != null && key.responderId == responderId && key.moldId == moldId;
        }

        /// <summary>
        /// 重载操作符==
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator ==(ResponderPresenceKey op1, ResponderPresenceKey op2)
        {
            return Equals(op1, op2);
        }

        /// <summary>
        /// 重载操作符!=
        /// </summary>
        /// <param name="op1"></param>
        /// <param name="op2"></param>
        /// <returns></returns>
        public static bool operator !=(ResponderPresenceKey op1, ResponderPresenceKey op2)
        {
            return !Equals(op1, op2);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="responderExtension"></param>
        /// <returns></returns>
        public static ResponderPresenceKey Build(ResponderExtension responderExtension)
        {
            ArgumentValidation.CheckNull(nameof(responderExtension), responderExtension);
            return new ResponderPresenceKey(responderExtension.ResponderMoldId, responderExtension.ResponderId);
        }

        #region 创建工厂

        /// <summary>
        /// 
        /// </summary>
        internal sealed class Factory: IPresenceKeyFactory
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
                return new ResponderPresenceKey(Plain.DeserializeComb(pathSegments[1]), Plain.DeserializeComb(pathSegments[2]));
            }
        }

        #endregion
    }
}

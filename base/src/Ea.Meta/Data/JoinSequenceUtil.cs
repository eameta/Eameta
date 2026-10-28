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

using System.Text;
using Ea.Data.Expressive;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public static class JoinSequenceUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sequence"></param>
        /// <returns></returns>
        public static string GetDisplayName(IRunningContext runningContext, JoinSequence sequence)
        {
            if (sequence == null || sequence.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();
            foreach(JoinSegment segment in sequence)
            {
                AppendDisplayName(runningContext, builder, segment);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segment"></param>
        /// <returns></returns>
        public static string GetDisplayName(IRunningContext runningContext, JoinSegment segment)
        {
            StringBuilder builder = new StringBuilder();
            AppendDisplayName(runningContext, builder, segment);
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="builder"></param>
        /// <param name="segment"></param>
        private static void AppendDisplayName(IRunningContext runningContext, StringBuilder builder, JoinSegment segment)
        {
            builder.Append(segment.IsNegative ? '-' : '+');

            switch (segment.JoinType)
            {
                case JoinType.LeftOuterJoin:
                    builder.Append('㊧');
                    break;

                case JoinType.RightOuterJoin:
                    builder.Append('㊨');
                    break;

                case JoinType.FullJoin:
                    builder.Append('㊣');
                    break;
            }

            Bentity ownerBentity;
            runningContext.Service<IBentityService>().TryGet(segment.OwnerEntity.Name, out ownerBentity);

            Bfield bfield;
            if (ownerBentity != null && ownerBentity.Fields.TryGetByEntityItem(segment.CiteName, out bfield))
            {
                builder.Append(bfield.DisplayName.Get(runningContext) ?? bfield.Name);
            }
            else
            {
                builder.Append(segment.CiteName);
            }

            if (!string.IsNullOrEmpty(segment.BiciteTargetEntityName))
            {
                Bentity targetBentity;
                runningContext.Service<IBentityService>().TryGet(segment.BiciteTargetEntityName, out targetBentity);
                builder.Append("#").Append(targetBentity == null ? segment.BiciteTargetEntityName : (targetBentity.DisplayName.Get(runningContext) ?? targetBentity.EntityName));
            }

            if (segment.IsNegative)
            {
                builder.Append("(").Append(ownerBentity == null ? segment.OwnerEntityName : (ownerBentity.DisplayName.Get(runningContext) ?? ownerBentity.EntityName)).Append(")");
            }
        }
    }
}

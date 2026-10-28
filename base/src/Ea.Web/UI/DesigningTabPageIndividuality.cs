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

using Ea.Authorization;
using Ea.Individual;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.UI
{
    /// <summary>
    /// 设计时页签活动标签（仅作为个人设计信息，不进入元数据）
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("babe8b44-d91d-4a83-bc03-ee58b6b080c2")] //448bbeba1dd9834abc03ee58b6b080c2
    public sealed class DesigningTabPageIndividuality: Individuality
    {
        /// <summary>
        /// 设计时高亮标签的索引
        /// </summary>
        public string ActivePageIndex
        {
            get;
            set;
        }

        /// <summary>
        /// 获取指定控件的个人设计信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="control">控件</param>
        /// <param name="individuality"></param>
        /// <returns></returns>
        public static bool TryGet(IRunningContext runningContext, Control control, out DesigningTabPageIndividuality individuality)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(control), control);
            return TryGet<DesigningTabPageIndividuality>(runningContext, MetaUtil.BuildKey(control).ToString(), out individuality);
        }

        /// <summary>
        /// 获取或创建指定元模型的个人设计信息
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModelKey">控件所在位置（含设计标识的元模型路径）</param>
        /// <returns></returns>
        public static DesigningTabPageIndividuality GetOrCreate(IRunningContext runningContext, MetaModelKey metaModelKey)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(metaModelKey), metaModelKey);

            string target = metaModelKey.ToString();
            DesigningTabPageIndividuality individuality;
            if (TryGet<DesigningTabPageIndividuality>(runningContext, target, out individuality))
            {
                return individuality;
            }

            individuality = new DesigningTabPageIndividuality();
            individuality.UserKey = Principal.Current.Identity.UserKey;
            individuality.Target = target;
            return individuality;
        }
    }
}

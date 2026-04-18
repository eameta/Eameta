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
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Field;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Authentication
{
    /// <summary>
    /// 会话表规格
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("6e576d03-a43e-4bc7-8f45-82990d44564e")] //036d576e3ea4c74b8f4582990d44564e
    public sealed class IdentityBentitySpec : AbstractIdentityBentitySpec
    {
        DataItemResource runningDataItemResource;

        /// <summary>
        /// 登录后估值常用数据项资源
        /// </summary>
        public DataItemResource RunningDataItemResource
        {
            get => runningDataItemResource ??= CreateRunningDataItemResource();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private DataItemResource CreateRunningDataItemResource()
        {
            return DataItemResource.Create<Edata>(false, Id, nameof(Identity), nameof(Identity))
                .AddSpecs(Bentity.ToSpecs())
                .AddSpec(typeof(DataItemResourceEnvironmental), DataItemResourceEnvironmental.Instance)
                .AddDisplayName((_) => Resources.TypeRes_Ea_Authentication_IdentityBentitySpec_RunningDataItemResource);
        }
    }
}

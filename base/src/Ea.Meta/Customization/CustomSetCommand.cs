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
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class CustomSetCommand: AbstractCommand
    {
        private readonly Custom custom;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="custom"></param>
        public CustomSetCommand(Custom custom)
        {
#if DEBUG
            Debug.AssertIsNotNull(custom);
#endif
            this.custom = custom;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            CustomProvider customProvider = ((CustomService)Service<ICustomService>()).ProviderManager.GetProvider(custom.GetType());
            CustomItem customItem = new CustomItem(CustomUtil.Combine(customProvider.BasePath, custom.RelativePath));
            ISerializationCustom plainCustom = custom as ISerializationCustom;
            if (plainCustom != null)
            {
                customItem.Content = plainCustom.Serialize(Kernel);
            }
            else
            {
                customItem.Content = XmlUtil.Serialize(Kernel, custom);
            }
            RunningContext.Actuator<CustomAccessObject>().Set(customItem);
            Service<ICustomService>().RemoveCache(customItem.Path);
        }
    }
}

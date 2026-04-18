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
using System.Runtime.InteropServices;
using Ea.Web.Iconic;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a1d77403-10a1-4e7d-b57b-4fb890238e96")] //0374d7a1a1107d4eb57b4fb890238e96
    public sealed class DirectoryMenuItem : MenuItem, IMenuRegion
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsDirectory
        {
            get { return true; }
        }

        /// <summary>
        /// 开始页
        /// </summary>
        public ResponderKey StartResponderKey
        {
            get;
            set;
        }

        /// <summary>
        /// 开始图标
        /// </summary>
        public IconKey StartIconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 创建当前菜单的实例，并加入到父实例中
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="httpRequest"></param>
        /// <param name="parentInstance"></param>
        /// <returns></returns>
        internal override MenuItemInstance BuildInstanceImpl(IRunningContext runningContext, HttpRequest httpRequest, MenuItemInstance parentInstance)
        {
            MenuItemInstance instance = CreateInstance(runningContext);

            foreach (MenuItem child in Children)
            {
                try
                {
                    child.BuildInstanceImpl(runningContext, httpRequest, instance);
                }
                catch(Exception ex)
                {
                    if (runningContext.Kernel.SkipMetaError)
                    {
                        Logger.Error(child, ex);
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            if (Children.Count > 0 && instance.Children.Count > 0 && parentInstance != null)
            {
                parentInstance.Children.Add(instance);
            }

            return instance;
        }
    }
}
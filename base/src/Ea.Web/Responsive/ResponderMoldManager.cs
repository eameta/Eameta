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
using System.Globalization;
using System.Reflection;
using Ea.Web.Properties;
using Ea.Web.UI;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ResponderMoldManager
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Dictionary<Type, ResponderMold> typeDictionary = new Dictionary<Type, ResponderMold>();
        private readonly Dictionary<Comb, ResponderMold> idDictionary = new Dictionary<Comb, ResponderMold>();
        private readonly Dictionary<string, ResponderMold> localPathDictionary = new Dictionary<string, ResponderMold>();
        private readonly Type pageDesignEntryType;
        private readonly Type presencePageCreationType;
        private readonly IList<ResponderMold> configurables = new List<ResponderMold>();
        private readonly IList<ResponderMold> apis = new List<ResponderMold>();
        private readonly IList<ResponderMold> edataLocalizers = new List<ResponderMold>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal ResponderMoldManager(Kernel kernel)
        {
            // 响应者模块管理器很重要，尽量确保能启动，发生错误时记录日志，然后忽略
            foreach (Type handlerType in kernel.Extension.SimpleClassOr(typeof(AbstractPageControl), typeof(AbstractHttpHandler), typeof(AbstractAsyncHttpHandler)).Types)
            {
                try
                {
                    Add(new ResponderMold(kernel, handlerType));
                }
                catch(Exception ex)
                {
                    Logger.Fatal($"Fail to create ResponderMold \"{handlerType}\".", ex);
                }
            }

            pageDesignEntryType = kernel.Extension.SimpleClass(AddinTypes.Design | AddinTypes.Web, typeof (IPageDesignEntry)).GetFirst();
            presencePageCreationType = kernel.Extension.SimpleClass(AddinTypes.Design | AddinTypes.Web, typeof (IResponderPresencePageCreation)).GetFirst();

            // 按显示名排序可配置的页面模版
            ((List<ResponderMold>) configurables).Sort(delegate(ResponderMold mold1, ResponderMold mold2)
                                                        {
                                                            return string.Compare(mold1.GetDisplayName(kernel), mold2.GetDisplayName(kernel), true, CultureInfo.CurrentCulture);
                                                        });
            configurables = ((List<ResponderMold>) configurables).AsReadOnly();
            apis = ((List<ResponderMold>)apis).AsReadOnly();
            edataLocalizers = ((List<ResponderMold>)edataLocalizers).AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mold"></param>
        private void Add(ResponderMold mold)
        {
            try
            {
                typeDictionary.Add(mold.Type, mold);
                idDictionary.Add(mold.Id, mold);
                localPathDictionary.Add(mold.Path, mold);
                if (mold.Configurable)
                {
                    configurables.Add(mold);
                }
                if (mold.IsApi)
                {
                    apis.Add(mold);
                }
                if (typeof(IEdataLocalizer).IsAssignableFrom(mold.ExtensionType))
                {
                    edataLocalizers.Add(mold);
                }
            }
            catch(Exception ex)
            {
                throw new CodeException(String.Format("Fail to register ResponderMold({0}).", mold.Type), ex);
            }
        }

        /// <summary>
        /// 获取指定标识的响应者模版，找不到时抛出异常
        /// </summary>
        /// <param name="id"></param>
        internal ResponderMold Get(Comb id)
        {
#if DEBUG
            Debug.AssertIsNotEmpty(id);
#endif

            ResponderMold mold;
            if (idDictionary.TryGetValue(id, out mold))
            {
                return mold;
            }
            throw new ResponderException(Formatter.String(Resources.Ex_Ea_Web_Responsive_ResponderMoldManager_NotFoundById, id));
        }

        /// <summary>
        /// 获取指定类型的响应者模版，找不到时抛出异常
        /// </summary>
        /// <param name="type">页面类型</param>
        /// <returns></returns>
        internal ResponderMold Get(Type type)
        {
#if DEBUG
            Debug.AssertIsNotNull(type);
#endif

            ResponderMold mold;
            if (typeDictionary.TryGetValue(type, out mold))
            {
                return mold;
            }

            // 检查是否是泛型类型的内嵌类，给出更明确的错误提示
            if (type.IsNested && type.DeclaringType.IsGenericType)
            {
                throw new CodeException(string.Format("{0} shoudn't be nested in generic type {1}.", type, type.DeclaringType));
            }

            throw new ResponderException(Formatter.String(Resources.Ex_Ea_Web_Responsive_ResponderMoldManager_NotFoundByType, type));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        internal bool TryGet(Comb id, out ResponderMold mold)
        {
            return idDictionary.TryGetValue(id, out mold);
        }

        /// <summary>
        /// 尝试获取指定本地路径的响应者模版，找不到时返回假
        /// </summary>
        /// <param name="responderType"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        internal bool TryGet(Type responderType, out ResponderMold mold)
        {
#if DEBUG
            Debug.AssertIsNotNull(responderType);
#endif
            return typeDictionary.TryGetValue(responderType, out mold);
        }

        /// <summary>
        /// 尝试获取指定本地路径的响应者模版，找不到时返回假
        /// </summary>
        /// <param name="localPath"></param>
        /// <param name="mold"></param>
        /// <returns></returns>
        internal bool TryGet(string localPath, out ResponderMold mold)
        {
#if DEBUG
            Debug.AssertIsNotNull(localPath);
#endif
            return localPathDictionary.TryGetValue(localPath.ToLower(), out mold);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal ICollection<ResponderMold> GetAll()
        {
            return typeDictionary.Values;
        }

        /// <summary>
        /// 获取所有可配置的页面模版
        /// </summary>
        /// <value> </value>
        internal IList<ResponderMold> Configurables
        {
            get { return configurables; }
        }

        /// <summary>
        /// 获取所有API页面模版
        /// </summary>
        /// <value> </value>
        internal IList<ResponderMold> Apis
        {
            get { return apis; }
        }

        /// <summary>
        /// 获取所有单数据页面定位
        /// </summary>
        /// <value> </value>
        internal IList<ResponderMold> EdataLocalizers
        {
            get { return edataLocalizers; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type PageDesignEntryType
        {
            get { return pageDesignEntryType; }
        }

        /// <summary>
        /// 
        /// </summary>
        public Type PresencePageCreationType
        {
            get { return presencePageCreationType; }
        }
    }
}
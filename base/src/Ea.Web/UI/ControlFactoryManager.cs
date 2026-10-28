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
using System.Text;
using Ea.Web.UI.Designable;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ControlFactoryManager
    {
        private readonly List<IControlFactory> ascUnsealedTypeFactories = new List<IControlFactory>();
        private readonly List<IControlFactory> descUnsealedTypeFactories = new List<IControlFactory>();
        private readonly List<IControlFactory> interfaceFactories = new List<IControlFactory>();
        private readonly Dictionary<Type, IControlFactory> sealedTypeFactories = new Dictionary<Type, IControlFactory>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ControlFactoryManager(Kernel kernel)
        {
            foreach (IControlFactory factory in kernel.Extension.CreateInstances<IControlFactory>(AddinTypes.Web))
            {
                if (factory.ControlType.IsInterface)
                {
                    interfaceFactories.Add(factory);
                }
                else if (factory.ControlType.IsSealed)
                {
                    sealedTypeFactories.Add(factory.ControlType, factory);
                }
                else
                {
                    ascUnsealedTypeFactories.Add(factory);
                    descUnsealedTypeFactories.Add(factory);
                }
            }
            ascUnsealedTypeFactories.Sort(Asc);
            descUnsealedTypeFactories.Sort(Desc);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory1"></param>
        /// <param name="factory2"></param>
        /// <returns></returns>
        private static int Asc(IControlFactory factory1, IControlFactory factory2)
        {
            if (factory1.ControlType == factory2.ControlType)
            {
                return 0;
            }
            if (factory1.ControlType.IsAssignableFrom(factory2.ControlType))
            {
                return 1;
            }
            return factory2.ControlType.IsAssignableFrom(factory1.ControlType)
                         ? -1
                         : string.Compare(factory1.ControlType.FullName, factory2.ControlType.FullName, true, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="factory1"></param>
        /// <param name="factory2"></param>
        /// <returns></returns>
        private static int Desc(IControlFactory factory1, IControlFactory factory2)
        {
            if (factory1.ControlType == factory2.ControlType)
            {
                return 0;
            }
            if (factory1.ControlType.IsAssignableFrom(factory2.ControlType))
            {
                return -1;
            }
            return factory2.ControlType.IsAssignableFrom(factory1.ControlType)
                         ? 1
                         : string.Compare(factory2.ControlType.FullName, factory1.ControlType.FullName, true, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <param name="controlType"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions, Type controlType)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("creationOptions", creationOptions);
            ArgumentValidation.CheckNull("controlType", controlType);

            // 优先采用最接近的工厂来进行判断
            IControlFactory sealedTypeFactory;
            if (sealedTypeFactories.TryGetValue(controlType, out sealedTypeFactory))
            {
                if (!sealedTypeFactory.IsMatch(runningContext, creationOptions))
                {
                    return false;
                }
            }

            // 其次采用接口工厂判断
            foreach(IControlFactory interfaceFactory in interfaceFactories)
            {
                if (!interfaceFactory.ControlType.IsAssignableFrom(controlType))
                {
                    continue;
                }

                if (!interfaceFactory.IsMatch(runningContext, creationOptions))
                {
                    return false;
                }
            }

            // 采用类型工厂判断
            foreach(IControlFactory typeFactory in descUnsealedTypeFactories)
            {
                if (!typeFactory.ControlType.IsAssignableFrom(controlType))
                {
                    continue;
                }

                if (!typeFactory.IsMatch(runningContext, creationOptions))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="insertionOptions"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, ControlInsertionOptions insertionOptions, Control current)
        {
            ArgumentValidation.CheckNull("runningContext", runningContext);
            ArgumentValidation.CheckNull("insertionOptions", insertionOptions);
            ArgumentValidation.CheckNull("current", current);

            Type controlType = current.GetType();

            // 优先采用最接近的工厂来进行判断
            IControlFactory sealedTypeFactory;
            if (sealedTypeFactories.TryGetValue(controlType, out sealedTypeFactory))
            {
                if (!sealedTypeFactory.IsMatch(runningContext, insertionOptions, current))
                {
                    return false;
                }
            }

            // 其次采用接口工厂判断
            foreach (IControlFactory interfaceFactory in interfaceFactories)
            {
                if (!interfaceFactory.ControlType.IsAssignableFrom(controlType))
                {
                    continue;
                }

                if (!interfaceFactory.IsMatch(runningContext, insertionOptions, current))
                {
                    return false;
                }
            }

            // 采用类型工厂判断
            foreach (IControlFactory typeFactory in descUnsealedTypeFactories)
            {
                if (!typeFactory.ControlType.IsAssignableFrom(controlType))
                {
                    continue;
                }

                if (!typeFactory.IsMatch(runningContext, insertionOptions, current))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="creationOptions"></param>
        /// <param name="current"></param>
        public void Initialize(IRunningContext runningContext, ControlCreationOptions creationOptions, Control current)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(creationOptions), creationOptions);
            ArgumentValidation.CheckNull(nameof(current), current);

            Type controlType = current.GetType();

            // 采用类型工厂
            foreach (IControlFactory typeFactory in ascUnsealedTypeFactories)
            {
                if (!typeFactory.ControlType.IsAssignableFrom(controlType))
                {
                    continue;
                }

                typeFactory.Initialize(runningContext, creationOptions, current);
            }

            // 其次采用接口工厂
            foreach (IControlFactory interfaceFactory in interfaceFactories)
            {
                if (!interfaceFactory.ControlType.IsAssignableFrom(controlType))
                {
                    continue;
                }

                interfaceFactory.Initialize(runningContext, creationOptions, current);
            }

            // 最后采用最接近的工厂
            IControlFactory sealedTypeFactory;
            if (sealedTypeFactories.TryGetValue(controlType, out sealedTypeFactory))
            {
                sealedTypeFactory.Initialize(runningContext, creationOptions, current);
            }
        }

        /// <summary>
        /// 根据插入目标控件，分析出默认的创建参数
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="target"></param>
        /// <param name="targetProperty"></param>
        /// <returns></returns>
        public ControlCreationOptions BuildCreationOptions(IRunningContext runningContext, Control target, string targetProperty)
        {
            Control root = Control.GetRoot(target);
            root.SetDesiningRunningContext(runningContext);
            try
            {
                ControlCreationOptions creationOptions = new ControlCreationOptions(target, targetProperty);

                Type controlType = target.GetType();

                // 采用类型工厂
                foreach (IControlFactory typeFactory in ascUnsealedTypeFactories)
                {
                    if (!typeFactory.ControlType.IsAssignableFrom(controlType))
                    {
                        continue;
                    }

                    typeFactory.Extract(runningContext, creationOptions);
                }

                // 其次采用接口工厂
                foreach (IControlFactory interfaceFactory in interfaceFactories)
                {
                    if (!interfaceFactory.ControlType.IsAssignableFrom(controlType))
                    {
                        continue;
                    }

                    interfaceFactory.Extract(runningContext, creationOptions);
                }

                // 最后采用最接近的工厂
                IControlFactory sealedTypeFactory;
                if (sealedTypeFactories.TryGetValue(controlType, out sealedTypeFactory))
                {
                    sealedTypeFactory.Extract(runningContext, creationOptions);
                }

                return creationOptions;
            }
            finally
            {
                root.UnsetDesiningRunningContext(GetType().FullName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ControlFactoryManager GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            return kernel.ObjectPool.GetSingleton<ControlFactoryManager>(delegate { return new ControlFactoryManager(kernel); });
        }
    }
}

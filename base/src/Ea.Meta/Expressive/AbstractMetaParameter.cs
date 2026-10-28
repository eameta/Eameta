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
using Ea.Collections;
using Ea.Customization;
using Ea.Data;
using Ea.Globalization;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class AbstractMetaParameter<T> : AbstractMetaParameter
    {
        /// <summary>
        /// 
        /// </summary>
        public override Type Type
        {
            get { return typeof(T); }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual T DefaultValue
        {
            get;
            set;
        }

        /// <summary>
        /// 获取默认值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected override object GetDefaultValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return DefaultValue;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("5322a303-720e-4f82-b732-69c826ae7775")] //03a322530e72824fb73269c826ae7775
    public abstract class AbstractMetaParameter: PrimaryMetaModelWithDisplayNameCombIdentified, IParameter
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PREFIX = "Meta:";

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = @"Expressive\Parameter";

        /// <summary>
        /// 唯一标识
        /// </summary>
        public override Comb Id
        {
            get { return base.Id; }
            set
            {
                base.Id = value;
                Name = BuildName(value);
            }
        }

        /// <summary>
        /// 参数名（作用域内唯一）
        /// </summary>
        public string Name
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        protected static string BuildName(Comb id)
        {
            return META_PREFIX + id;
        }

        /// <summary>
        /// 参数分类
        /// </summary>
        public ParameterType ParameterType
        {
            get => ParameterType.Meta;
        }

        /// <summary>
        /// 是否是全局参数
        /// </summary>
        public bool IsGlobal
        {
            get { return true; }
        }

        /// <summary>
        /// 友好参数名（存储时不建议使用）
        /// </summary>
        [XmlIgnore]
        public string FriendlyName
        {
            get { return null; }
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public abstract Type Type { get; }

        /// <summary>
        /// 
        /// </summary>
        public Comb ModuleId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Module Module
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否是用户型参数（会话型参数值分用户存放，即每个用户有不同的参数值）
        /// </summary>
        public bool IsUser
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetFullDisplayName(IRunningContext runningContext)
        {
            return MetaUtil.CombineDisplayNames(Module.DisplayName.Get(runningContext), DisplayName.Get(runningContext) ?? Name);
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public abstract DataType GetDataType(IRunningContext runningContext);

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public virtual object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            MetaParameterValueCustom value;
            if (IsUser)
            {
                // 用户型参数值存于个性化数据
                if (MetaParameterValueIndividuality.TryGet(runningContext, this, out MetaParameterValueIndividuality individuality))
                {
                    return Validate(runningContext, expressionContext, individuality.TypedValue);
                }
            }
            else
            {
                if (runningContext.Service<ICustomService>().TryGet(runningContext, Id.ToString(), out value))
                {
                    return Validate(runningContext, expressionContext, value.TypedValue);
                }
            }
            return GetDefaultValue(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected virtual object Validate(IRunningContext runningContext, ExpressionContext expressionContext, object value)
        {
            return value;
        } 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public virtual string GetValueDisplayText(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return runningContext.Kernel.Plain.Serialize(GetValue(runningContext, expressionContext));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public virtual string GetDefaultValueDisplayText(IRunningContext runningContext)
        {
            return runningContext.Kernel.Plain.Serialize(GetDefaultValue(runningContext));
        }

        /// <summary>
        /// 获取默认值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public object GetDefaultValue(IRunningContext runningContext)
        {
            return GetDefaultValue(runningContext, ExpressionContext.Create(runningContext, ExpressionResource.Create(runningContext)));
        }

        /// <summary>
        /// 获取默认值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected abstract object GetDefaultValue(IRunningContext runningContext, ExpressionContext expressionContext);

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            return DisplayName.Get(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            Module module;
            if (!runningContext.Service<IModuleService>().TryGet(ModuleId, out module))
            {
                module = Module.Unknow;
            }
            Module = module;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<AbstractMetaParameter> CreateComparison(IRunningContext runningContext)
        {
            return CompareUtil.CreateComparison<AbstractMetaParameter>(runningContext, Compare);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, AbstractMetaParameter p1, AbstractMetaParameter p2)
        {
            int result = ModuleGroup.Compare(p1.Module.Group, p2.Module.Group);
            if (result != 0)
            {
                return result;
            }

            result = Module.Compare(p1.Module, p2.Module);
            if (result != 0)
            {
                return result;
            }
            
            result = string.Compare(p1.DisplayName.Get(runningContext), p2.DisplayName.Get(runningContext), true, CultureInfo.CurrentUICulture);
            if (result != 0)
            {
                return result;
            }

            return string.Compare(p1.MetaPath, p2.MetaPath, true, CultureInfo.InvariantCulture);
        }
    }
}

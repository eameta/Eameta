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

using Ea.Collections;
using Ea.Data.Primitive;
using Ea.Logging;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 表规格基类，用于描述符合指定要求的表结构
    /// </summary>
    [GuidAttribute("4d22a303-8505-4d33-ba0b-3b823f0465ac")] //03a3224d0585334dba0b3b823f0465ac
    public abstract class BentitySpec : PrimaryMetaModel
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\BentitySpec";

        /// <summary>
        /// 
        /// </summary>
        public const string SUFFIX_BENTITY_SPEC = "BentitySpec";

        /// <summary>
        /// 
        /// </summary>
        public const string SUFFIX_BFIELD = "Bfield";

        /// <summary>
        /// 
        /// </summary>
        public const string SUFFIX_NAME = "Name";

        /// <summary>
        /// 
        /// </summary>
        public const string SUFFIX_BFIELD_NAME = SUFFIX_BFIELD + SUFFIX_NAME;

        private Comb? id;

        /// <summary>
        /// 唯一标识
        /// </summary>
        [XmlIgnore]
        public Comb Id
        {
            get { return id != null ? id.Value : (id = Util.GetTypeFixedId(GetType())).Value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public bool IsEmpty
        {
            get;
            protected set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool IsValid()
        {
            return base.IsValid() && !IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override sealed string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override bool IsDynamicExpressionResource => false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Kernel kernel = runningContext.Kernel;

            if (String.IsNullOrEmpty(EntityName))
            {
                IsEmpty = true;
                return;
            }

            Bentity = runningContext.Service<IBentityService>().Get(EntityName);

            // 某些表需要禁止记录数据变动日志，提高效率
            if (Util.ContainsAttribute<DmLogIgnoreAttribute>(GetType(), false))
            {
                Bentity.Entity.EnableLogger = false;
            }

            XmlClass xmlClass = XmlClass.GetPool(kernel).Get(GetType());

            foreach (XmlProperty xmlProperty in xmlClass.Properties)
            {
                string propertyName = xmlProperty.Name;
                if (IsBfieldNameProperty(propertyName))
                {
                    try
                    {
                        string bfieldName = Eval.Do<string>(kernel, this, propertyName);
                        Bfield bfield = Bentity.Get(bfieldName);
                        string bfieldPropertyName = GetBfieldPropertyName(propertyName);
                        Type propertyDataType = GetType().GetProperty(bfieldPropertyName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).PropertyType;
                        // 这里要验证类型，因为通过估值调用的时候并不验证类型。
                        // 如果运行过程中因为类型不匹配的话，就会抛出ExecutionEngineException异常
                        if (!propertyDataType.IsAssignableFrom(bfield.GetType()))
                        {
                            throw new BentityException(string.Format("{0}.{1} ({2}) cannot be assigned to {3}.{4} ({5}).", EntityName, bfieldName, bfield.GetType().Name, GetType().Name, bfieldPropertyName, propertyDataType.Name));
                        }
                        // 初始化字段值
                        Eval.SetProperty(kernel, this, bfieldPropertyName, bfield);
                    }
                    catch(Exception ex)
                    {
                        HasError = true;
                        Logger.Error(this, String.Format("Fail to initial type \"{0}\"'s property \"{1}\".", GetType(), propertyName), ex);
                    }
                }
            }
        }

        /// <summary>
        /// 指定属性名是否为字段属性
        /// </summary>
        /// <param name="bfieldNamePropertyName"></param>
        /// <returns></returns>
        public static bool IsBfieldNameProperty(string bfieldNamePropertyName)
        {
            if (bfieldNamePropertyName == nameof(EntityName))
            {
                // 跳过表名属性
                return false;
            }

            // 处理字段名属性的初始化
            // 按规则：字段名属性去掉Name后缀，就是字段属性
            if (!bfieldNamePropertyName.EndsWith(SUFFIX_BFIELD_NAME))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldNamePropertyName"></param>
        /// <returns></returns>
        public static string GetBfieldPropertyName(string bfieldNamePropertyName)
        {
            return bfieldNamePropertyName.Remove(bfieldNamePropertyName.Length - SUFFIX_NAME.Length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldNamePropertyName"></param>
        /// <returns></returns>
        public static string ParseBfieldName(string bfieldNamePropertyName)
        {
            return bfieldNamePropertyName.Remove(bfieldNamePropertyName.Length - SUFFIX_BFIELD_NAME.Length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string ParseBentityName(Type type)
        {
            string name = type.Name;
            if (name.EndsWith(SUFFIX_BENTITY_SPEC))
            {
                return name.Remove(name.Length - SUFFIX_BENTITY_SPEC.Length);
            }
            return name;
        }

        /// <summary>
        /// 获取有效的表规格，找不到或找到的表规格无效时抛出异常
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static T Get<T>(IRunningContext runningContext) where T: BentitySpec
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<IBentitySpecService>().GetValid<T>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static bool IsValid<T>(IRunningContext runningContext) where T : BentitySpec
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return runningContext.Service<IBentitySpecService>().IsValid(typeof(T));
        }

        /// <summary>
        /// 尝试获取有效的表规格，找不到或找到的表规格无效时返回空
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="spec"></param>
        /// <returns></returns>
        public static bool TryGetValid<T>(IRunningContext runningContext, out T spec) where T : BentitySpec
        {
            BentitySpec bentitySpec;
            if (runningContext.Service<IBentitySpecService>().TryGetValid(typeof(T), out bentitySpec))
            {
                spec = (T)bentitySpec;
                return true;
            }

            spec = default(T);
            return false;
        }

        #region 帮助方法

        /// <summary>
        /// 获取全部表规格（已排序）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static List<BentitySpec> GetSortedAll(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            List<BentitySpec> specs = new List<BentitySpec>(runningContext.Service<IBentitySpecService>().GetAll());
            specs.Sort(CreateComparison(runningContext));
            return specs;
        }

        /// <summary>
        /// 获取筛选出的所有表规格（已排序）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static List<BentitySpec> GetSortedAll(IRunningContext runningContext, Predicate<BentitySpec> predicate)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(predicate), predicate);
            List<BentitySpec> specs = CUtil.Filter(runningContext.Service<IBentitySpecService>().GetAll(), predicate);
            specs.Sort(CreateComparison(runningContext));
            return specs;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<BentitySpec> CreateComparison(IRunningContext runningContext)
        {
            return CompareUtil.CreateComparison<BentitySpec>(runningContext, Compare);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="spec1"></param>
        /// <param name="spec2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, BentitySpec spec1, BentitySpec spec2)
        {
            Kernel kernel = runningContext.Kernel;
            // 先按插件排序
            int result = string.Compare(spec1.GetType().Assembly.GetName().Name, spec2.GetType().Assembly.GetName().Name);
            if (result != 0)
            {
                return result;
            }
            // 再按类型名排序
            result = string.Compare(kernel.Resource.GetString(spec1.GetType()), kernel.Resource.GetString(spec2.GetType()), true, CultureInfo.CurrentUICulture);
            if (result != 0)
            {
                return result;
            }
            return string.Compare(spec1.MetaPath, spec2.MetaPath, true, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}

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
using System.Data;
using System.Runtime.InteropServices;
using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 导入数据源项
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("7ef17e03-2f17-421c-8d20-b3cc27b7818d")] //037ef17e172f1c428d20b3cc27b7818d
    public sealed class ImportPlanSourceItem: SecondaryMetaModelWithCombIdentified
    {
        private string name;

        private string identityName;

        private Type netType;
        private int length;

        private string dynamicTitleNameCache;
        private string dynamicTitleIdentityNameCache;

        private ImportPlanSource source;

        private DataItemResource dataItemResource;
        private DataItemResource dynamicTitleDataItemResource;

        /// <summary>
        /// 所属表
        /// </summary>
        [XmlIgnore]
        public ImportPlanSource Source
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Source?.Plan;

        /// <summary>
        /// 来源的列名
        /// </summary>
        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                dynamicTitleNameCache = null;
            }
        }

        /// <summary>
        /// 动态列标题名称
        /// </summary>
        public string DynamicTitleName
        {
            get { return (dynamicTitleNameCache = String.Format("{0}:列标题", Name)); }
        }

        /// <summary>
        /// 
        /// </summary>
        public string IdentityName
        {
            get { return identityName ??= BuildIdentityName(); }
        }

        /// <summary>
        /// 动态列唯一名称
        /// </summary>
        public string DynamicTitleIdentityName
        {
            get { return (dynamicTitleIdentityNameCache = String.Format("{0}_Title", IdentityName)); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string BuildIdentityName()
        {
            return "F" + Id.ToString();
        }

        /// <summary>
        /// 动态列标题数据项的资源键后缀
        /// </summary>
        internal const string DYNAMIC_TITLE_ITEM_KEY_SUFFIX = "_Title";

        /// <summary>
        /// 是否必填项
        /// </summary>
        public bool IsRequired
        {
            get;
            set;
        }

        /// <summary>
        /// 数据类型
        /// </summary>
        public string NetTypeName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Type NetType
        {
            get
            {
                return netType;
            }
            set
            {
                netType = value;
                NetTypeName = Plain.Serialize(value);
            }
        }

        /// <summary>
        /// 长度或精度（如何确定列长度？）
        /// </summary>
        public int Length
        {
            get
            {
                if (length <= 0)
                {
                    if (NetType == typeof(string))
                    {
                        return 100;
                    }
                }
                return length;
            }
            set { length = value; }
        }

        /// <summary>
        /// 小数位数
        /// </summary>
        public int Scale
        {
            get;
            set;
        }

        /// <summary>
        /// 数据类型摘要
        /// </summary>
        public string TypeBrief
        {
            get { return Length <= 0 ? NetType.Name : (Scale <= 0 ? String.Format("{0}({1})", NetType.Name, Length) : String.Format("{0}({1},{2})", NetType.Name, Length, Scale)); }
        }

        /// <summary>
        /// 去掉前面空白
        /// </summary>
        public bool IsTrimStart
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 去掉后面空白
        /// </summary>
        public bool IsTrimEnd
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 转为半角字符
        /// </summary>
        public bool IsToDbc
        {
            get;
            set;
        }

        /// <summary>
        /// 是否为动态列，动态项（数量不确定，用户列转行导入形式，即把交叉还原为分组导入）
        /// </summary>
        public bool IsDynamic
        {
            get;
            set;
        }

        /// <summary>
        /// 动态列起始标题（第一个动态列的前一列标题）
        /// </summary>
        public string DynamicStartTitle
        {
            get;
            set;
        }

        /// <summary>
        /// 动态列结束标题（最后一个动态列的后一列标题）
        /// </summary>
        public string DynamicEndTitle
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataItemResource DataItemResource
        {
            get => dataItemResource;
        }

        /// <summary>
        /// 动态列标题的数据项资源（列转行时标题参与装填）
        /// </summary>
        internal DataItemResource DynamicTitleDataItemResource
        {
            get => dynamicTitleDataItemResource;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public object ProcessValue(Kernel kernel, object value)
        {
            if (NetType == typeof(string))
            {
                if (value == null)
                {
                    return String.Empty;
                }

                string valueString = kernel.Plain.Serialize(value);
                if (string.IsNullOrEmpty(valueString))
                {
                    return valueString;
                }

                if (IsTrimStart)
                {
                    valueString = IsTrimEnd ? valueString.Trim() : valueString.TrimStart();
                }
                else if (IsTrimEnd)
                {
                    valueString = valueString.TrimEnd();
                }

                if (IsToDbc)
                {
                    valueString = Util.ToDbc(valueString);
                }

                return valueString;
            }

            if (NetType == typeof(DateTime))
            {
                if (value == null)
                {
                    return DateTimeType.Default.MinValue;
                }

                if (value is string)
                {
                    DateTime dateTime;
                    if (DateTime.TryParse((string)value, out dateTime))
                    {
                        return dateTime;
                    }
                    try
                    {
                        return kernel.Plain.Deserialize<DateTime>((string)value);
                    }
                    catch
                    {
                        return DateTimeType.Default.MinValue;
                    }
                }

                return DateTimeType.Default.MinValue;
            }

            if (NetType == typeof(Decimal))
            {
                if (value == null)
                {
                    return 0m;
                }

                if (value is string)
                {
                    decimal decimalValue;
                    if (decimal.TryParse((string)value, out decimalValue))
                    {
                        return decimalValue;
                    }
                }

                return 0m;
            }

            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            netType = runningContext.Kernel.Plain.Deserialize<Type>(NetTypeName);
            dataItemResource = DataItemResource.Create(NetType, false, Source.Plan.Id, Id.ToString());
            if (IsDynamic)
            {
                dynamicTitleDataItemResource = DataItemResource.Create(typeof(string), false, Source.Plan.Id, Id.ToString() + DYNAMIC_TITLE_ITEM_KEY_SUFFIX);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public object GetExampleValue()
        {
            return DataTypeFactory.Instance.Get(NetType, Length, (byte)Length, (byte)Scale).DefaultValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        internal void AddModelItemsTo(Entity entity)
        {
            if (IsDynamic)
            {
                // 动态列增加标题行
                entity.Fields.Add(EntityField.Create(DynamicTitleIdentityName, new StringType(100)));
            }
            entity.Fields.Add(CreateModelItem());
        }

        /// <summary>
        /// 创建中间表的实体项定义
        /// </summary>
        /// <returns></returns>
        private EntityField CreateModelItem()
        {
            DataType dataType = DataTypeFactory.Instance.Get(NetType, Length, (byte)Length, (byte)Scale);
            return EntityField.Create(IdentityName, dataType);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="intermediateData"></param>
        internal void SetParameters(ParameterAccessObject parameters, Edata intermediateData)
        {
            parameters.Set(DataItemResource.GlobalName, intermediateData[IdentityName]);
            if (IsDynamic)
            {
                parameters.Set(DynamicTitleDataItemResource.GlobalName, intermediateData[DynamicTitleIdentityName]);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ImportPlanSource.Items), Id);
        }
    }
}

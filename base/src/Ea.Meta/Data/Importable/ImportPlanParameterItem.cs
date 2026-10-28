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

using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 导入数据参数项
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2b3c4d5e-6f70-4182-93a4-b5c6d7e8f901")] //03706f5e4d3c824193a4b5c6d7e8f901
    public sealed class ImportPlanParameterItem : SecondaryMetaModelWithCombIdentified
    {
        private string parameterName;

        private Type netType;
        private string position;

        private Point latticPosition;
        private DataItemResource dataItemResource;

        /// <summary>
        /// 所属计划
        /// </summary>
        [XmlIgnore]
        public ImportPlan Plan
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Plan;

        /// <summary>
        /// 
        /// </summary>
        public string ParameterName
        {
            get { return parameterName ??= BuildIdentityName(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string BuildIdentityName()
        {
            return "P" + Id.ToString();
        }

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
            get;
            set;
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
        /// 位置
        /// </summary>
        public string Position
        {
            get { return position; }
            set
            {
                position = value;
                if (!String.IsNullOrEmpty(value))
                {
                    latticPosition = ExcelColumnNumber.ToPoint(value);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public Point LatticPosition
        {
            get { return latticPosition; }
        }

        /// <summary>
        /// 数据源结束后计算位置
        /// </summary>
        public bool IsAfterSourceEnd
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

            return value;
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
        /// 创建装填用的参数
        /// </summary>
        /// <returns></returns>
        internal void SetParameterValue(ParameterAccessObject parameters, object value)
        {
            parameters.Set(DataItemResource.GlobalName, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            NetType = runningContext.Kernel.Plain.Deserialize<Type>(NetTypeName);
            dataItemResource = DataItemResource.Create(NetType, false, Plan.Id, Id.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(ImportPlan.Parameters), Id);
        }
    }
}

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

using Ea.Data.Primitive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 导入数据源
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("d1ef7e03-c83d-4767-b0a2-3ce1210dfc8e")] //037eefd13dc86747b0a23ce1210dfc8e
    public sealed class ImportPlanSource
    {
        private ImportPlanSourceItemCollection items;

        /// <summary>
        /// 
        /// </summary>
        public ImportPlanSource()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="plan"></param>
        internal ImportPlanSource(ImportPlan plan)
        {
            Plan = plan;
        }

        /// <summary>
        /// 所属方案
        /// </summary>
        [XmlIgnore]
        public ImportPlan Plan
        {
            get;
            internal set;
        }

        /// <summary>
        /// 工作簿名称
        /// </summary>
        public string SheetName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ImportPlanSourceItemCollection Items
        {
            get { return items ??= new ImportPlanSourceItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            foreach(ImportPlanSourceItem item in Items)
            {
                item.Initialize(runningContext);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expressionContext"></param>
        /// <param name="intermediateData"></param>
        internal void SetParameters(ParameterAccessObject parameters, Edata intermediateData)
        {
            foreach (ImportPlanSourceItem sourceItem in Items)
            {
                sourceItem.SetParameters(parameters, intermediateData);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public string BuildBrief(Edata data)
        {
            StringBuilder builder = new StringBuilder();

            bool first = true;
            foreach (ImportPlanSourceItem sourceItem in Items)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(", ");
                }
                builder.Append(data[sourceItem.IdentityName]);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 创建用于Sqlite的中间表实体定义
        /// </summary>
        /// <returns></returns>
        public Entity CreateDataEntity()
        {
            Entity entity = new Entity();
            entity.Name = ENTITY;

            // 加入固化实体项
            // 本地标识字段
            EntityField keyItem = EntityField.Create(FIELD_ID, CombType.Default);
            entity.Fields.Add(keyItem);
            entity.IntIdField = keyItem;

            // 序号列
            entity.Fields.Add(EntityField.Create(FIELD_NUMBER, Int32Type.Default));
            // 来源工作簿序号（0表示单工作簿或第一个工作簿）
            entity.Fields.Add(EntityField.Create(FIELD_SHEET, Int32Type.Default));
            // 导入成功列
            entity.Fields.Add(EntityField.Create(FIELD_SKIP, BooleanType.Default));
            // 导入成功列
            entity.Fields.Add(EntityField.Create(FIELD_RESULT, Int32Type.Default));
            // 目标数据标识
            entity.Fields.Add(EntityField.Create(FIELD_TARGET_ID, CombType.Default));

            foreach (ImportPlanSourceItem item in Items)
            {
                item.AddModelItemsTo(entity);
            }

            // 异常信息列及详情列
            entity.Fields.Add(EntityField.Create(FIELD_EXCEPTION, new StringType(210)));
            entity.Fields.Add(EntityField.Create(FIELD_EXCEPTION_DETAIL, new StringType(100000)));
            return entity;
        }

        /// <summary>
        /// 实体名
        /// </summary>
        public const string ENTITY = "data";

        /// <summary>
        /// 本地标识字段
        /// </summary>
        public const string FIELD_ID = "Id";

        /// <summary>
        /// 目标数据标识
        /// </summary>
        public const string FIELD_TARGET_ID = "TargetId";

        /// <summary>
        /// 数据序号列（从1开始）
        /// </summary>
        public const string FIELD_NUMBER = "NUMBER_6999da665c754b22954f9d5800c20d24";

        /// <summary>
        /// 来源工作簿序号列（从0开始）
        /// </summary>
        public const string FIELD_SHEET = "SHEET_a94ce7a30c384414aeb99d5900b9b58b";

        /// <summary>
        /// 是否跳过
        /// </summary>
        public const string FIELD_SKIP = "SKIP_githszpunzhwtr7fcnabsrxmqa";

        /// <summary>
        /// 导入结果列（0未导入，1导入成功，-1跳过，-2导入失败）
        /// </summary>
        public const string FIELD_RESULT = "RESULT_a94ce7a30c384414aeb99d5900b9b58b";

        /// <summary>
        /// 异常信息列
        /// </summary>
        public const string FIELD_EXCEPTION = "EX_ec88e96052be450eabf39d5700e0d1d2";

        /// <summary>
        /// 异常信息详情列
        /// </summary>
        public const string FIELD_EXCEPTION_DETAIL = "EX_ec88e96052be450eabf39d5700e0d1d9";

        public const int RESULT_SUCCESS = 1;
        public const int RESULT_NONE = 0;
        public const int RESULT_SKIP = -1;
        public const int RESULT_ERROR = -2;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public static string GetResultText(int result)
        {
            switch (result)
            {
                case 1:
                    return "成功";

                case -1:
                    return "跳过";

                case -2:
                    return "错误";

                default:
                    return "";
            }
        }
    }
}
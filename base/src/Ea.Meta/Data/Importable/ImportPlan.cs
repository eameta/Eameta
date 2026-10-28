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

using Ea.Data.Filling;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Operational;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("caea7e03-ec4b-42bf-bfb9-a4b1c1c40625")] //037eeaca4becbf42bfb9a4b1c1c40625
    public sealed class ImportPlan : PrimaryMetaModelWithDisplayNameCombIdentified
    {
        public static readonly IList<KeyValuePair<string, Type>> Support_Data_Types = new List<KeyValuePair<string, Type>>(new KeyValuePair<string, Type>[]
                                                                                                                              {
                                                                                                                               new KeyValuePair<string, Type>("字符串", typeof (string)),
                                                                                                                               new KeyValuePair<string, Type>("日期时间", typeof (DateTime)),
                                                                                                                               new KeyValuePair<string, Type>("数值", typeof (Decimal))
                                                                                                                              }).AsReadOnly();

        private AddOperation operation;
        private ModifyOperation modifyOperation;

        private int endReferringColumn = -1;
        private string endReferringColumnName;
        private int pieceSize = 10;

        private ImportPlanParameterItemCollection parameters;
        private ImportPlanSource source;
        private ImportPlanFilling filling;
        private ImportPlanAfterFilling afterFilling;

        private DataItemResource appendixDataItemResource;
        private DataItemResource targetDataItemResource;
        private DataItemResource sheetNameDataItemResource;
        private DataItemResource fileNameDataItemResource;
        private ExpressionResource expressionResource;

        /// <summary>
        /// 使用的批量导入操作Id
        /// </summary>
        public Comb OperationId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AddOperation Operation
        {
            get { return operation; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string TargetEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity TargetBizTable
        {
            get { return Operation.Bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int PieceSize
        {
            get { return pieceSize; }
            set { pieceSize = Math.Max(1, value); }
        }

        /// <summary>
        /// 启用导入后装填
        /// </summary>
        public bool EnableAfterFilling
        {
            get;
            set;
        }

        /// <summary>
        /// 多工作簿（一个数据文件含多个工作簿，逐工作簿导入）
        /// </summary>
        public bool MultipleSheet
        {
            get;
            set;
        }

        /// <summary>
        /// 默认选中的工作簿名
        /// </summary>
        public string SelectedSheetName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression IdentifyCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 相同数据二级验证
        /// </summary>
        public Expression IdentifyCondition2
        {
            get;
            set;
        }

        /// <summary>
        /// 跳过导入条件
        /// </summary>
        public Expression SkipCondition
        {
            get;
            set;
        }

        /// <summary>
        /// 参数集合，参数
        /// </summary>
        public ImportPlanParameterItemCollection Parameters
        {
            get { return parameters ??= new ImportPlanParameterItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public ImportPlanSource Source
        {
            get { return source ??= new ImportPlanSource(this); }
            set
            {
                value.Plan = this;
                source = value;
            }
        }

        /// <summary>
        /// 数据装填
        /// </summary>
        public ImportPlanFilling Filling
        {
            get { return filling ??= new ImportPlanFilling() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                filling = value;
            }
        }

        /// <summary>
        /// 导入后装填
        /// </summary>
        public ImportPlanAfterFilling AfterFilling
        {
            get { return afterFilling ??= new ImportPlanAfterFilling() { Parent = this }; }
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                afterFilling = value;
            }
        }

        /// <summary>
        /// 补充数据实体名
        /// </summary>
        public string AppendixEntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否去掉标题中的空格
        /// </summary>
        public bool IsRemovingTitleSpace
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 标题行偏移
        /// </summary>
        public int TitleRowOffset
        {
            get;
            set;
        }

        /// <summary>
        /// 标题列偏移
        /// </summary>
        public int TitleColumnOffset
        {
            get;
            set;
        }

        /// <summary>
        /// 结束参考列（这列内容为空表示结束，不填表示不判断）
        /// </summary>
        public string EndReferringColumnName
        {
            get { return endReferringColumnName; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                }
                endReferringColumnName = value;
                if (String.IsNullOrEmpty(value))
                {
                    endReferringColumn = -1;
                }
                else
                {
                    endReferringColumn = new ExcelColumnNumber(value).ToDecimal();
                }
            }
        }

        /// <summary>
        /// 结束参考列索引，-1表示不判断
        /// </summary>
        public int EndReferringColumn
        {
            get { return endReferringColumn; }
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => expressionResource ?? base.ExpressionResource;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            operation = runningContext.Service<IOperationService>().Get<AddOperation>(OperationId);
            if (TargetEntityName != operation.EntityName)
            {
                throw new EaException($"Target entity \"{TargetEntityName}\" is not equal with operation entity \"{operation.EntityName}\".");
            }

            targetDataItemResource = DataItemResource.Create<Edata>(false, Id, PARAM_SOURCE_IMPORTING).AddSpecs(TargetBizTable.ToSpecs());
            sheetNameDataItemResource = DataItemResource.Create(typeof(string), false, Id, PARAM_SHEET_NAME);
            fileNameDataItemResource = DataItemResource.Create(typeof(string), false, Id, PARAM_FILE_NAME);
            if (!String.IsNullOrEmpty(AppendixEntityName))
            {
                Bentity bentity = runningContext.Service<IBentityService>().Get(AppendixEntityName);
                appendixDataItemResource = DataItemResource.Create<Edata>(false, Id, PARAM_APPENDIX1).AddSpecs(bentity.ToSpecs());
            }

            Parameters.Initialize(runningContext);
            Source.Initialize(runningContext);

            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResource.Providers.Add(new ImportPlanExpressionResourceProvider(runningContext, this));

            // 数据装填与导入后装填（装填项要在宿主初始化时初始化，才能解析出目标字段）
            Filling.EnsureInitialized(runningContext);
            AfterFilling.EnsureInitialized(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="extension"></param>
        /// <returns></returns>
        public bool IsSupportFileNameExtension(Kernel kernel, string extension)
        {
            if (String.IsNullOrEmpty(extension))
            {
                return false;
            }

            return ImportPlanSourceHandlerFactory.GetInstance(kernel).Contains(extension.ToLower());
        }

        /// <summary>
        /// 特殊参数 - 工作簿名
        /// </summary>
        public const string PARAM_SHEET_NAME = "SHEET_NAME";

        /// <summary>
        /// 特殊参数 - 文件名（不含扩展名）
        /// </summary>
        public const string PARAM_FILE_NAME = "FILE_NAME";

        /// <summary>
        /// 补充数据1
        /// </summary>
        public const string PARAM_APPENDIX1 = "APPENDIX1";

        /// <summary>
        /// 数据源 - 待导入数据
        /// </summary>
        public const string PARAM_SOURCE_IMPORTING = "IMPORTING";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        internal Dictionary<string, DataItemResource> GetDataItemResources()
        {
            Dictionary<string, DataItemResource> map = new Dictionary<string, DataItemResource>();
            if (appendixDataItemResource != null)
            {
                map.Add(appendixDataItemResource.GlobalName, appendixDataItemResource);
            }
            map.Add(targetDataItemResource.GlobalName, targetDataItemResource);
            map.Add(sheetNameDataItemResource.GlobalName, sheetNameDataItemResource);
            map.Add(fileNameDataItemResource.GlobalName, fileNameDataItemResource);
            foreach(ImportPlanParameterItem parameterItem in Parameters)
            {
                map.Add(parameterItem.DataItemResource.GlobalName, parameterItem.DataItemResource);
            }
            foreach(ImportPlanSourceItem sourceItem in Source.Items)
            {
                map.Add(sourceItem.DataItemResource.GlobalName, sourceItem.DataItemResource);
                if (sourceItem.IsDynamic)
                {
                    map.Add(sourceItem.DynamicTitleDataItemResource.GlobalName, sourceItem.DynamicTitleDataItemResource);
                }
            }
            return map;
        }

        /// <summary>
        /// 待导入数据的数据项资源
        /// </summary>
        internal DataItemResource TargetDataItemResource
        {
            get { return targetDataItemResource; }
        }

        /// <summary>
        /// 补充数据的数据项资源
        /// </summary>
        internal DataItemResource AppendixDataItemResource
        {
            get { return appendixDataItemResource; }
        }

        /// <summary>
        /// 将导入参数值注入表达式参数（表达式中的参数名使用数据项资源的全局名称）
        /// </summary>
        /// <param name="parameters"></param>
        /// <param name="values">以参数名称（<see cref="ImportPlanParameterItem.ParameterName"/>）或特殊参数名称为键的参数值集合</param>
        internal void SetParameterValues(ParameterAccessObject parameters, IDictionary<string, object> values)
        {
            if (values == null)
            {
                return;
            }

            foreach (ImportPlanParameterItem parameterItem in Parameters)
            {
                if (values.TryGetValue(parameterItem.ParameterName, out object value))
                {
                    parameterItem.SetParameterValue(parameters, value);
                }
            }

            if (sheetNameDataItemResource != null && values.TryGetValue(PARAM_SHEET_NAME, out object sheetName))
            {
                parameters.Set(sheetNameDataItemResource.GlobalName, sheetName);
            }
            if (fileNameDataItemResource != null && values.TryGetValue(PARAM_FILE_NAME, out object fileName))
            {
                parameters.Set(fileNameDataItemResource.GlobalName, fileName);
            }
        }

        #region 静态方法

        /// <summary>
        /// 导入计划定义根路径
        /// </summary>
        public const string META_PATH = "Data" + MetaUtil.PATH_SEPARATOR + "ImportPlan";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH, TargetEntityName, Id.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static ImportPlan Get(IRunningContext runningContext, Comb id)
        {
            return runningContext.Service<ImportPlanService>().Get(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static ICollection<ImportPlan> GetAll(IRunningContext runningContext)
        {
            return runningContext.Service<ImportPlanService>().GetAll();
        }

        #endregion
    }
}

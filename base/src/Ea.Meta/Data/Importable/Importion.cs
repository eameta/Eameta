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

using Ea.Data.Command;
using Ea.Data.Importable.Source;
using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 数据导入器，用于记录一次数据导入的来源数据、中间数据、结果数据以及过程数据，并提供异步处理调度
    /// </summary>
    public sealed class Importion
    {
        public const string XML = "xml.xml";
        public const string ORIGINAL = "original";
        public const string INTERMEDIATE_DATA = "intermediate_data.db";
        public const string PARAMETER_VALUES = "parameter_values.data";

        private int pieceSize = 10;
        private DataKey appendixDataKey;

        private Dictionary<string, object> parameterValues = new Dictionary<string, object>();

        private string directoryPath;
        private ImportPlan plan;
        private ImportPlanSourceHandler handler;

        // 来源数据量
        private int sourceTotal;
        // 已处理序数（0表示尚未处理）
        private int completedNumber;

        private Edata appendixData;
        private TimeSpan timeConsuming = TimeSpan.Zero;

        private Dictionary<string, ImportionSourceItem> sourceItems = new Dictionary<string, ImportionSourceItem>();

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb PlanId
        {
            get;
            set;
        }

        /// <summary>
        /// 原始数据文件名
        /// </summary>
        public string OriginalFileName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ImportPlan Plan
        {
            get { return plan; }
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
        /// 参数值集合
        /// </summary>
        [XmlIgnore]
        public Dictionary<string, object> ParameterValues
        {
            get { return parameterValues; }
        }

        /// <summary>
        /// 
        /// </summary>
        public DataKey AppendixDataKey
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool SupportAdd
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public bool SupportModify
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool GetSupportAdd()
        {
            return SupportAdd && Plan.SupportAdd;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool GetSupportModify()
        {
            return SupportModify && Plan.SupportModify;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool OnlySaveToIsland
        {
            get;
            set;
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
        /// 获取当前工作簿名称
        /// </summary>
        /// <value></value>
        [XmlIgnore]
        public string CurrentSheetName
        {
            get
            {
                string[] sheetNames = Handler.GetSheetNames(this);
                if (sheetNames.Length == 0)
                {
                    return String.Empty;
                }

                if (String.IsNullOrEmpty(SheetName))
                {
                    return sheetNames[0];
                }

                foreach (string sn in sheetNames)
                {
                    if (sn == SheetName)
                    {
                        return sn;
                    }
                }
                return sheetNames[0];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ImportPlanSourceHandler Handler
        {
            get { return handler; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int SourceTotal
        {
            get { return sourceTotal; }
        }

        /// <summary>
        /// 已完成数据序号（最大值）
        /// </summary>
        public int CompletedNumber
        {
            get { return completedNumber; }
        }

        /// <summary>
        /// 导入总耗时（仅计算服务器端）
        /// </summary>
        public TimeSpan TimeConsuming
        {
            get { return timeConsuming; }
        }

        /// <summary>
        /// 初始化来源项
        /// </summary>
        /// <param name="titles"></param>
        internal void InitialSourceItems(List<string> titles)
        {
            Dictionary<string, int> title2Index = new Dictionary<string, int>();
            for (int index = 0; index < titles.Count; index++)
            {
                string title = titles[index];
                title2Index.Add(title, index);
            }
            foreach (KeyValuePair<string, int> pair in title2Index)
            {
                titles[pair.Value] = pair.Key;
            }

            foreach (ImportPlanSourceItem planSourceItem in Plan.Source.Items)
            {
                ImportionSourceItem importionSourceItem = new ImportionSourceItem();
                importionSourceItem.Name = planSourceItem.Name;
                if (planSourceItem.IsDynamic)
                {
                    int beforeIndex = String.IsNullOrEmpty(planSourceItem.DynamicStartTitle) ? -1 : title2Index[planSourceItem.DynamicStartTitle];
                    int afterIndex = String.IsNullOrEmpty(planSourceItem.DynamicEndTitle) ? titles.Count : title2Index[planSourceItem.DynamicEndTitle];
                    importionSourceItem.Index = beforeIndex + 1;
                    importionSourceItem.Colspan = afterIndex - beforeIndex - 1;
                }
                else
                {
                    if (!title2Index.ContainsKey(planSourceItem.Name))
                    {
                        // 排除不存在的列
                        continue;
                    }

                    importionSourceItem.Index = title2Index[planSourceItem.Name];
                    importionSourceItem.Colspan = 1;
                }
                sourceItems.Add(importionSourceItem.Name, importionSourceItem);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="importionSourceItem"></param>
        /// <returns></returns>
        public bool TryGetImportionSourceItem(string name, out ImportionSourceItem importionSourceItem)
        {
            return sourceItems.TryGetValue(name, out importionSourceItem);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            directoryPath = runningContext.Kernel.TempDir.GetDirectoryPath(Id);
            plan = runningContext.Service<ImportPlanService>().Get(PlanId);
            handler = ImportPlanSourceHandlerFactory.GetInstance(kernel).GetHandler(Path.GetExtension(OriginalFileName));

            string parameterValuesPath = Path.Combine(directoryPath, PARAMETER_VALUES);
            if (File.Exists(parameterValuesPath))
            {
                parameterValues = (Dictionary<string, object>)XmlUtil.Deserialize<Dictionary<string, object>>(kernel, File.ReadAllText(parameterValuesPath));
            }

            ImportPlanSourceAccessObject ipsao = GetAccessObject(runningContext);
            sourceTotal = ipsao.GetCount();
            completedNumber = ipsao.GetCompletedMaxNumber();

            if (!appendixDataKey.IsEmpty)
            {
                if (appendixData == null)
                {
                    appendixData = Inquiry.Get(runningContext, appendixDataKey);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetOriginalFilePath()
        {
            return Path.Combine(directoryPath, OriginalFileName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetIntermediateDataFilePath()
        {
            return Path.Combine(directoryPath, INTERMEDIATE_DATA);
        }

        /// <summary>
        /// 开始分析数据，并转换为中间数据（采用异步方式）
        /// </summary>
        public void BeginGenerateIntermediateData()
        {
            ParallelCommand.Normal(new GenerateIntermediateDataCommand(this));
        }

        /// <summary>
        /// 开始分析数据，并转换为中间数据（采用同步方式）
        /// </summary>
        /// <param name="runningContext"></param>
        public void GenerateIntermediateData(IRunningContext runningContext)
        {
            handler.GenerateIntermediateData(runningContext, this);
        }

        /// <summary>
        /// 导入
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resultCode">待导入数据结果值（用于筛选要导入的数据，比如重新导入错误数据）</param>
        /// <param name="saving"></param>
        /// <remarks></remarks>
        public ImportReturn Import(IRunningContext runningContext, int resultCode, IImportSaving saving)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            ImportPlanSourceAccessObject ipsao = GetAccessObject(runningContext);
            List<Edata> intermediateDataList = ipsao.List(resultCode, CompletedNumber + 1, PieceSize + 1);

            int actualCount = Math.Min(intermediateDataList.Count, PieceSize);
            int success = 0, skip = 0, error = 0, next = 0;
            string dataBrief = String.Empty;
            for (int i = 0; i < actualCount; i++)
            {
                Edata intermediateData = intermediateDataList[i];
                completedNumber = intermediateData.GetInt32(ImportPlanSource.FIELD_NUMBER);
                dataBrief = Plan.Source.BuildBrief(intermediateData);
                if (intermediateData.GetBoolean(ImportPlanSource.FIELD_SKIP))
                {
                    intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_SKIP;
                    skip++;
                    continue;
                }

                using (ITransactionalRunningContext rtc = runningContext.BeginTransaction($"数据导入-执行：“{Plan.GetDesigningDisplayName(runningContext)}”第{CompletedNumber + 1 + i}条。"))
                {
                    try
                    {
                        Edata target;
                        ImportOne(rtc, intermediateData, saving, out target);
                        int result = intermediateData.GetInt32(ImportPlanSource.FIELD_RESULT);
                        if (result == ImportPlanSource.RESULT_SUCCESS)
                        {
                            success++;
                            rtc.CommitTransaction();
                        }
                        else
                        {
                            skip++;
                        }
                    }
                    catch (Exception ex)
                    {
                        intermediateData[ImportPlanSource.FIELD_EXCEPTION] = EaException.Brief(ex);
                        intermediateData[ImportPlanSource.FIELD_EXCEPTION_DETAIL] = EaException.MessageAndStack(ex);
                        intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_ERROR;
                        error++;
                    }
                }
            }

            if (intermediateDataList.Count > PieceSize)
            {
                next = intermediateDataList[PieceSize].GetInt32(ImportPlanSource.FIELD_NUMBER);
            }

            // 保存到中间数据
            using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"数据导入-结果保存到中间数据：“{Plan.GetDesigningDisplayName(runningContext)}”，从{CompletedNumber + 1}起共{actualCount}条。"))
            {
                for (int i = 0; i < actualCount; i++)
                {
                    Edata intermediateData = intermediateDataList[i];
                    ipsao.Save(intermediateData);
                }
                trc.CommitTransaction();
            }

            stopwatch.Stop();
            timeConsuming += stopwatch.Elapsed;

            return new ImportReturn(success, skip, error, dataBrief, next);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intermediateData"></param>
        /// <param name="saving"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        private bool ImportOne(IRunningContext runningContext, Edata intermediateData, IImportSaving saving, out Edata target)
        {
            target = plan.TargetBizTable.CreateNew(runningContext, true);

            // 判断是否跳过
            if (!Expression.IsNullOrEmpty(Plan.SkipCondition))
            {
                ExpressionContext expressionContext = ExpressionContext.Create(runningContext, Plan.ExpressionResource);

                if (appendixData != null)
                {
                    expressionContext.VariableSources.Set(ImportPlan.PARAM_APPENDIX1, appendixData);
                }
                foreach (KeyValuePair<string, object> parameterNameValue in parameterValues)
                {
                    expressionContext.Parameters.Set(parameterNameValue.Key, parameterNameValue.Value);
                }

                if (Plan.SkipCondition.Evaluate<bool>(runningContext, expressionContext))
                {
                    intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_SKIP;
                    intermediateData[ImportPlanSource.FIELD_EXCEPTION] = "主动跳过";
                    intermediateData[ImportPlanSource.FIELD_EXCEPTION_DETAIL] = "本条数据符合跳过条件，故而跳过";
                    return false;
                }
            }


            FillTarget(runningContext, intermediateData, target);

            // 判断是否已有重复数据
            Edata existed = TryFindExistedData(runningContext, intermediateData, target);
            if (existed != null)
            {
                if (GetSupportModify())
                {
                    // 修改已有数据
                    target = existed;
                    FillTarget(runningContext, intermediateData, existed);
                    if (saving != null)
                    {
                        saving.Modify(runningContext, existed);
                    }
                    else
                    {
                        EdataModifyCommand.Execute(runningContext, existed);
                    }
                    intermediateData[ImportPlanSource.FIELD_TARGET_ID] = target.DataKey.Id;
                    intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_SUCCESS;
                    DoAfterFilling(runningContext, intermediateData, saving, ref target);
                    return true;
                }

                // 不支持修改，则跳过
                intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_SKIP;
                intermediateData[ImportPlanSource.FIELD_EXCEPTION] = "数据重复";
                intermediateData[ImportPlanSource.FIELD_EXCEPTION_DETAIL] = "待导入的数据与目标表的已有数据重复，无法执行新增导入";
                return false;
            }

            // 无重复数据的情况
            // 支持新增，则进行新增
            if (GetSupportAdd())
            {
                if (saving != null)
                {
                    saving.Add(runningContext, target);
                }
                else
                {
                    EdataAddCommand.Execute(runningContext, target);
                }
                intermediateData[ImportPlanSource.FIELD_TARGET_ID] = target.DataKey.Id;
                intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_SUCCESS;
                DoAfterFilling(runningContext, intermediateData, saving, ref target);
                return true;
            }
            else
            {
                // 不支持新增，则跳过
                intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_SKIP;
                intermediateData[ImportPlanSource.FIELD_EXCEPTION] = "找不到修改目标";
                intermediateData[ImportPlanSource.FIELD_EXCEPTION_DETAIL] = "在目标表中找不到待修改的数据，无法执行修改";
                return false;
            }
        }

        /// <summary>
        /// 导入后装填
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intermediateData"></param>
        /// <param name="saving"></param>
        /// <param name="target"></param>
        private void DoAfterFilling(IRunningContext runningContext, Edata intermediateData, IImportSaving saving, ref Edata target)
        {
            if (!Plan.EnableAfterFilling)
            {
                return;
            }

            // 重新加载数据
            target = Inquiry.Get(runningContext, target.DataKey);
            AfterFillTarget(runningContext, intermediateData, target);
            if (target.IsUpdated())
            {
                if (saving != null)
                {
                    saving.Modify(runningContext, target);
                }
                else
                {
                    EdataModifyCommand.Execute(runningContext, target);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="number"></param>
        /// <returns></returns>
        public Edata[] ImportTest(IRunningContext runningContext, int number)
        {
            using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"数据导入-测试。"))
            {
                ImportPlanSourceAccessObject ipsao = GetAccessObject(trc);
                if (number == 0)
                {
                    // 随机选择一个
                    number = new Random().Next(ipsao.GetCount() + 1);
                }

                List<Edata> intermediateDataList = ipsao.List(ImportPlanSource.RESULT_NONE, number, 1);

                if (intermediateDataList.Count == 0)
                {
                    return new Edata[2];
                }
                Edata intermediateData = intermediateDataList[0];

                Edata target = null;
                try
                {
                    // 为了避免测试对数据造成不良影响，只允许保存到数据库，方便回滚
                    ImportOne(runningContext, intermediateData, null, out target);
                }
                catch (Exception ex)
                {
                    intermediateData[ImportPlanSource.FIELD_EXCEPTION] = EaException.Brief(ex);
                    intermediateData[ImportPlanSource.FIELD_EXCEPTION_DETAIL] = EaException.MessageAndStack(ex);
                    intermediateData[ImportPlanSource.FIELD_RESULT] = ImportPlanSource.RESULT_ERROR;
                }

                // 不提交，自动回滚
                return new Edata[] { intermediateData, target };
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intermediateData"></param>
        /// <param name="target"></param>
        private void FillTarget(IRunningContext runningContext, Edata intermediateData, Edata target)
        {
            if (plan.Filling == null || plan.Filling.IsEmpty)
            {
                return;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, Plan.ExpressionResource);
            expressionContext.VariableSources.Set(ImportPlan.PARAM_SOURCE_IMPORTING, target);
            if (appendixData != null)
            {
                expressionContext.VariableSources.Set(ImportPlan.PARAM_APPENDIX1, appendixData);
            }
            foreach (KeyValuePair<string, object> parameterNameValue in parameterValues)
            {
                expressionContext.Parameters.Set(parameterNameValue.Key, parameterNameValue.Value);
            }
            plan.Filling.Fill(runningContext, expressionContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intermediateData"></param>
        /// <param name="target"></param>
        private void AfterFillTarget(IRunningContext runningContext, Edata intermediateData, Edata target)
        {
            if (plan.AfterFilling == null || plan.AfterFilling.IsEmpty)
            {
                return;
            }

            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, Plan.ExpressionResource);
            expressionContext.VariableSources.Set(ImportPlan.PARAM_SOURCE_IMPORTING, target);
            if (appendixData != null)
            {
                expressionContext.VariableSources.Set(ImportPlan.PARAM_APPENDIX1, appendixData);
            }
            foreach (KeyValuePair<string, object> parameterNameValue in parameterValues)
            {
                expressionContext.Parameters.Set(parameterNameValue.Key, parameterNameValue.Value);
            }

            plan.AfterFilling.Fill(runningContext, expressionContext);
        }

        #region 处理重复数据

        /// <summary>
        /// 查找与将导入数据重复的数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="intermediateData"></param>
        /// <param name="importingData"></param>
        /// <returns></returns>
        private Edata TryFindExistedData(IRunningContext runningContext, Edata intermediateData, Edata importingData)
        {
            // 根据相同数据判断条件来判断
            if (!Expression.IsNullOrEmpty(Plan.IdentifyCondition))
            {
                ExpressionContext expressionContext = new ExpressionContext(null, Plan.ExpressionResource);

                //ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(Plan.TargetBizTable.EntityName, true)
                ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, true)
                   .Add(Plan.IdentifyCondition);
                criteria.ExpressionContext.VariableSources.Set(ImportPlan.PARAM_SOURCE_IMPORTING, importingData);

                if (appendixData != null)
                {
                    criteria.ExpressionContext.VariableSources.Set(ImportPlan.PARAM_APPENDIX1, appendixData);
                }
                foreach (KeyValuePair<string, object> parameterNameValue in parameterValues)
                {
                    criteria.ExpressionContext.Parameters.Set(parameterNameValue.Key, parameterNameValue.Value);
                }
                foreach (ImportPlanSourceItem sourceItem in plan.Source.Items)
                {
                    criteria.ExpressionContext.Parameters.Set(sourceItem.IdentityName, intermediateData[sourceItem.IdentityName]);
                }

                List<Edata> existeds = criteria.List();
                if (existeds.Count == 1)
                {
                    return existeds[0];
                }
                else if (existeds.Count == 0)
                {
                    return null;
                }
                else
                {
                    // 结果不唯一
                    // 根据相同数据二级判断条件来判断
                    if (!Expression.IsNullOrEmpty(Plan.IdentifyCondition2))
                    {
                        //criteria = runningContext.Actuator<IDao>().CreateCriteria(Plan.TargetBizTable.EntityName, true)
                        criteria = runningContext.Actuator<IDao>().CreateCriteria(expressionContext, true)
                           .Add(Plan.IdentifyCondition2);
                        criteria.ExpressionContext.VariableSources.Set(ImportPlan.PARAM_SOURCE_IMPORTING, importingData);

                        if (appendixData != null)
                        {
                            criteria.ExpressionContext.VariableSources.Set(ImportPlan.PARAM_APPENDIX1, appendixData);
                        }
                        foreach (KeyValuePair<string, object> parameterNameValue in parameterValues)
                        {
                            criteria.ExpressionContext.Parameters.Set(parameterNameValue.Key, parameterNameValue.Value);
                        }
                        foreach (ImportPlanSourceItem sourceItem in plan.Source.Items)
                        {
                            criteria.ExpressionContext.Parameters.Set(sourceItem.IdentityName, intermediateData[sourceItem.IdentityName]);
                        }

                        return criteria.First();
                    }
                }
            }


            // 根据唯一性约束来判断
            foreach (EntityField field in Plan.TargetBizTable.Entity.Fields)
            {
                if (!field.Unique)
                {
                    continue;
                }

                Edata target = TryFindRepeatedData(runningContext, importingData, field);
                if (target != null)
                {
                    return target;
                }
            }
            return null;
        }

        /// <summary>
        /// 查找与将导入数据重复的数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="importingData"></param>
        /// <param name="uniqueElement"></param>
        /// <returns></returns>
        private static Edata TryFindRepeatedData(IRunningContext runningContext, Edata importingData, EntityField uniqueElement)
        {
            ICriteria criteria = runningContext.Actuator<IDao>().CreateCriteria(uniqueElement.Parent.Name, true);
            foreach (string itemName in uniqueElement.GetUniqueFieldNames())
            {
                criteria.Add(VariableExpression.Eq(itemName, importingData[itemName]));
            }
            return criteria.First();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ImportPlanSourceAccessObject GetAccessObject(IRunningContext runningContext)
        {
            RegisterToRunningContext(runningContext);
            return runningContext.Actuator<ImportPlanSourceAccessObject>();
        }

        #region 生成中间数据命令

        /// <summary>
        /// 生成中间数据命令
        /// </summary>
        private sealed class GenerateIntermediateDataCommand : AbstractCommand
        {
            private readonly Importion importion;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="importion"></param>
            public GenerateIntermediateDataCommand(Importion importion)
            {
                this.importion = importion;
            }

            protected override void Execute()
            {
                importion.handler.GenerateIntermediateData(RunningContext, importion);
            }
        }

        #endregion

        internal const string KEY_IMPORTION = "IMPORTION_43w56ejt5zbrpxkyypke8f8kqc";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public void RegisterToRunningContext(IRunningContext runningContext)
        {
            runningContext.SetObject(KEY_IMPORTION, this);
        }

        /// <summary>
        /// 保存导入信息到文件
        /// </summary>
        /// <param name="kernel"></param>
        public void SaveToFile(Kernel kernel)
        {
            File.WriteAllText(Path.Combine(directoryPath, XML), XmlUtil.Serialize(kernel, this));
            File.WriteAllBytes(Path.Combine(directoryPath, PARAMETER_VALUES), Util.Serialize(parameterValues));
        }
    }
}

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
using System.Data;
using System.IO;
using System.Text;

namespace Ea.Data.Importable.Source
{
    /// <summary>
    /// 
    /// </summary>
    sealed class ImportPlanSourceCsvHandler : ImportPlanSourceHandler
    {
        /// <summary>
        /// 
        /// </summary>
        public override string[] Extensions
        {
            get { return new string[] { ".csv" }; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="importion"></param>
        /// <returns></returns>
        public override bool TestOpen(Importion importion)
        {
            return DetectSourceItems(importion) != null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="importion"></param>
        /// <returns></returns>
        public override List<ImportPlanSourceItem> DetectSourceItems(Importion importion)
        {
            Encoding encoding = CsvReader.DetectEncoding(importion.GetOriginalFilePath());

            DataTable dataTable;
            using (FileStream fs = File.OpenRead(importion.GetOriginalFilePath()))
            using (CsvReader reader = new CsvReader(fs, encoding))
            {
                dataTable = reader.GetSchemaTable();
            }

            List<ImportPlanSourceItem> items = new List<ImportPlanSourceItem>(dataTable.Columns.Count);
            foreach (DataColumn column in dataTable.Columns)
            {
                ImportPlanSourceItem item = new ImportPlanSourceItem();
                item.Name = column.ColumnName.Trim();
                item.NetType = typeof(string);
                items.Add(item);
            }

            return items;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="importion"></param>
        /// <returns></returns>
        public override int DetectCount(Importion importion)
        {
            Encoding encoding = CsvReader.DetectEncoding(importion.GetOriginalFilePath());

            int counter = -1;
            using (FileStream fs = File.OpenRead(importion.GetOriginalFilePath()))
            using (CsvReader reader = new CsvReader(fs, encoding))
            {
                while (reader.Read())
                {
                    counter++;
                }
            }
            return Math.Max(0, counter);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="importion"></param>
        public override void GenerateIntermediateData(IRunningContext runningContext, Importion importion)
        {
            Encoding encoding = CsvReader.DetectEncoding(importion.GetOriginalFilePath());

            DataTable dataSchema;
            using (FileStream fs = File.OpenRead(importion.GetOriginalFilePath()))
            using (CsvReader reader = new CsvReader(fs, encoding))
            {
                dataSchema = reader.GetSchemaTable();
            }

            List<string> columnStrings = new List<string>();
            foreach (DataColumn column in dataSchema.Columns)
            {
                columnStrings.Add(column.ColumnName);
            }
            importion.InitialSourceItems(columnStrings);

            using (FileStream fs = File.OpenRead(importion.GetOriginalFilePath()))
            using (CsvReader reader = new CsvReader(fs, encoding))
            using (ITransactionalRunningContext trc = runningContext.BeginTransaction($"数据导入-读取csv并写入中间表：“{importion.Plan.GetDesigningDisplayName(runningContext)}”。"))
            {
                importion.RegisterToRunningContext(runningContext);
                ImportPlanSourceAccessObject ipsao = runningContext.Actuator<ImportPlanSourceAccessObject>();

                reader.Read();
                while (reader.Read())
                {
                    ipsao.AddData(runningContext.Kernel, dataSchema, reader, 0);
                }

                trc.CommitTransaction();
            }
        }
    }
}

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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Computing.FeatureExtract
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class FeatureExtractComputingCommand: AbstractCommand
    {
        readonly FeatureExtractComputing computing;
        readonly DataKey sourceKey;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="computing"></param>
        /// <param name="source"></param>
        public FeatureExtractComputingCommand(FeatureExtractComputing computing, DataKey sourceKey)
        {
            this.computing = computing;
            this.sourceKey = sourceKey;
        }

        protected override string CommandKey => base.CommandKey;

        /// <summary>
        /// 
        /// </summary>
        protected override void Execute()
        {
            IDao dao = RunningContext.Actuator<IDao>();
            if (!dao.TryLoad(sourceKey, out Edata source))
            {
                // 来源数据已不存在（如主数据删除过程中子表删除触发了本联动，
                // 而本命令要等根命令执行完才运行），无需再进行特征采集联动。
                // 目标数据由目标线索字段的引用删除规则一并处理。
                return;
            }

            ICriteria criteria = dao.CreateCriteria(computing.TargetEntityName, false)
                .Add(computing.TargetIdCiteBfield.EntityIdCite.BuildEq(null, null, source.DataKey));
            List<Edata> olds = Inquiry.List(criteria, null);
            IEnumerable<Edata> news = computing.Extract(RunningContext, source);

            List<Edata> addings = new List<Edata>();
            List<Edata> deletings = new List<Edata>();

            // 比较出新数据
            foreach (Edata _new in news)
            {
                if (!olds.Exists(old => computing.TargetEqualityComparer.Equals(old, _new)))
                {
                    addings.Add(_new);
                }
            }

            // 比较出旧数据
            foreach (Edata old in olds)
            {
                if (!news.Any(_new => computing.TargetEqualityComparer.Equals(old, _new)))
                {
                    deletings.Add(old);
                }
            }

            // 删除旧数据
            if (deletings.Count > 0)
            {
                foreach (Edata deleting in deletings)
                {
                    Delete(deleting);
                }
            }

            // 添加新数据
            if (addings.Count > 0)
            {
                foreach (Edata adding in addings)
                {
                    Add(adding);
                }
            }
        }

        /// <summary>
        /// 删除指定数据
        /// </summary>
        /// <param name="data"></param>
        private void Delete(Edata data)
        {
            if (data.Entity.HasIdField)
            {
                EdataDeleteCommand.Execute(RunningContext, data.DataKey);
            }
            else
            {
                IDao dao = RunningContext.Actuator<IDao>();
                ICriteria criteria = dao.CreateCriteria(computing.TargetEntityName, false);
                foreach (EntityField field in computing.TargetEqualityComparer.Fields)
                {
                    criteria.Add(field.BuildEq(data));
                }
                dao.Delete(criteria);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        private void Add(Edata data)
        {
            if (data.Entity.HasIdField)
            {
                EdataAddCommand.Execute(RunningContext, data);
            }
            else
            {
                RunningContext.Actuator<IDao>().Save(data);
            }

        }
    }
}

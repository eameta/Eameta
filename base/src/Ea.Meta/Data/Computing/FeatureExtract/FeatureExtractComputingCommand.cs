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
            Edata source = dao.Load(sourceKey);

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

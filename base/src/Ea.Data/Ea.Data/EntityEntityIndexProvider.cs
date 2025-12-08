using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class EntityEntityIndexProvider : IEntityIndexProvider
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<EntityIndex> GetAll(IRunningContext runningContext)
        {
            List<EntityIndex> indexes = new List<EntityIndex>();
            foreach(Entity entity in runningContext.Service<IEntityService>().GetModels(runningContext))
            {
                if (entity.Type != EntityType.Table)
                {
                    continue;
                }

                // 标志字段 且 没有唯一索引
                if (entity.TokenField != null && !entity.TokenField.Unique && !entity.TokenField.IsLob)
                {
                    EntityIndex entityIndex = new EntityIndex(true)
                    {
                        EntityName = entity.Name
                    };
                    entityIndex.Fields.Add(new EntityIndexField()
                    {
                        FieldName = entity.TokenField.Name
                    });
                    entityIndex.SetSourceKey(MetaUtil.BuildKey(entity));
                    entityIndex.ModelComment = "由标志字段自动生成";
                    indexes.Add(entityIndex);
                }

                // 流水号字段 且 没有唯一索引
                if (entity.RunningNumberField != null && !entity.RunningNumberField.Unique)
                {
                    EntityIndex entityIndex = new EntityIndex(true)
                    {
                        EntityName = entity.Name
                    };
                    entityIndex.Fields.Add(new EntityIndexField()
                    {
                        FieldName = entity.RunningNumberField.Name
                    });
                    entityIndex.SetSourceKey(MetaUtil.BuildKey(entity));
                    entityIndex.ModelComment = "由流水号自动生成";
                    indexes.Add(entityIndex);
                }

                // 子表
                foreach(EntityChild entityChild in entity.Children)
                {
                    EntityIndex entityIndex = new EntityIndex(true)
                    {
                        EntityName = entityChild.ChildEntityName
                    };
                    entityIndex.Fields.Add(new EntityIndexField()
                    {
                        FieldName = entityChild.ChildSicite.LocalIdFieldName
                    });
                    entityIndex.SetSourceKey(MetaUtil.BuildKey(entityChild.ChildEntity));
                    entityIndex.ModelComment = "由子表自动生成";
                    indexes.Add(entityIndex);
                }
            }
            return indexes;
        }
    }
}

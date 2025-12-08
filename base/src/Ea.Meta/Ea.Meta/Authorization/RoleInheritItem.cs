using System;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Xml;

namespace Ea.Authorization
{
    /// <summary>
    /// 角色传递
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("94d77403-aadd-4228-a623-c1c079e9bf7a")] //0374d794ddaa2842a623c1c079e9bf7a
    public sealed class RoleInheritItem
    {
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
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Entity Entity
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string From
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence FromJoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string To
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence ToJoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityFieldBits ListenFields
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            EntityConfigurator entityConfigurator = runningContext.Service<IEntityService>().Configurator;
            Entity = entityConfigurator.Get(EntityName);
            FromJoinSequence = JoinSequence.Parse(entityConfigurator, EntityName, From);
            ToJoinSequence = JoinSequence.Parse(entityConfigurator, EntityName, To);

            EntityFieldBits fields = new EntityFieldBits(Entity);
            if (!FromJoinSequence.IsEmpty)
            {
                fields.Set(FromJoinSequence.First.IdCiting.Fields, true);
            }
            if (!ToJoinSequence.IsEmpty)
            {
                fields.Set(ToJoinSequence.First.IdCiting.Fields, true);
            }
            ListenFields = fields.AsReadOnly();
        }
    }
}


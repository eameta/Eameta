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

using Ea.Data.Expressive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Redundant
{
    /// <summary>
    /// 冗余订阅，冗余源数据变化时，出发影响所有引用数据
    /// </summary>
    sealed class RedundantSubscribing
    {
        private readonly List<AbstractNativeBfield> bfields = new List<AbstractNativeBfield>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        internal RedundantSubscribing(AbstractNativeBfield bfield)
        {
            SiciteBfield = bfield.RedundantSiciteBfield;
            DependentFields = bfield.GetRedundantSourceDependentFields();
            bfields.Add(bfield);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public void Add(AbstractNativeBfield bfield)
        {
            DependentFields.Bits.Or(bfield.GetRedundantSourceDependentFields().Bits);
            bfields.Add(bfield);
        }

        /// <summary>
        /// 引用业务元素
        /// </summary>
        public AbstractSiciteBfield SiciteBfield
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinEntityFieldBits DependentFields
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<AbstractNativeBfield> Bfields
        {
            get => bfields.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<Duality<EntityField, EntityField>> FieldPairs
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        public void AssignTo(Edata source, Edata target)
        {
            foreach(Duality<EntityField, EntityField> fieldPair in FieldPairs)
            {
                target[fieldPair.Two.Index] = source[fieldPair.One.Index];
            }
        }

        internal void Initialize()
        {
            List<Duality<EntityField, EntityField>> list = new List<Duality<EntityField, EntityField>>();
            foreach(AbstractNativeBfield bfield in bfields)
            {
                IList<EntityField> sourceFields = bfield.BfieldOfRedundantSource.EntityFields;
                IList<EntityField> targetFields = bfield.EntityFields;
                for(int i = 0; i < sourceFields.Count; i++)
                {
                    list.Add(new Duality<EntityField, EntityField>(sourceFields[i], targetFields[i]));
                }
            }
            FieldPairs = list.AsReadOnly();
        }
    }
}

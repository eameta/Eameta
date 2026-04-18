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

using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Validating
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BentityValidatingScene), false)]
    public sealed class BentityValidatingSceneCollection: IEnumerable<BentityValidatingScene>, IXmlEnumerable
    {
        private readonly List<BentityValidatingScene> list = new List<BentityValidatingScene>();
        private readonly Dictionary<string, BentityValidatingScene> dictionary = new Dictionary<string, BentityValidatingScene>();

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get => list.Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        public bool Contains(BentityValidatingScene scene)
        {
            ArgumentValidation.CheckNull(nameof(scene), scene);
            return dictionary.ContainsKey(scene.BuildKey());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataStatus"></param>
        /// <param name="moment"></param>
        /// <returns></returns>
        public bool Contains(DataStatus dataStatus, BentityValidatingMoment moment)
        {
            return dictionary.ContainsKey(BentityValidatingScene.BuildKey(dataStatus, moment));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="scene"></param>
        public void Add(BentityValidatingScene scene)
        {
            ArgumentValidation.CheckNull(nameof(scene), scene);
            dictionary.Add(scene.BuildKey(), scene);
            list.Add(scene);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        public void Add(object item)
        {
            Add((BentityValidatingScene)item);
        }

        /// <summary>
        /// 
        /// </summary>
        public void Clear()
        {
            dictionary.Clear();
            list.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="status"></param>
        /// <param name="moment"></param>
        /// <returns></returns>
        public bool IsMatch(DataStatus status, BentityValidatingMoment moment)
        {
            return dictionary.ContainsKey(BentityValidatingScene.BuildKey(status, moment));
        }

        #region IEnumerator

        IEnumerator<BentityValidatingScene> IEnumerable<BentityValidatingScene>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion
    }
}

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
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Scheduling
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(ScheduleTime), true)]
    public sealed class ScheduleTimes: IEnumerable<ScheduleTime>, IXmlEnumerable, ISecondaryMetaModelEnumerable
    {
        private readonly Schedule schedule;
        private readonly Dictionary<Comb, ScheduleTime> dictionary = new Dictionary<Comb, ScheduleTime>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="schedule"></param>
        internal ScheduleTimes(Schedule schedule)
        {
            this.schedule = schedule;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time"></param>
        void IXmlEnumerable.Add(object time)
        {
            Add((ScheduleTime)time);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="time"></param>
        public void Add(ScheduleTime time)
        {
            ArgumentValidation.CheckNull(nameof(time), time);
            ArgumentValidation.CheckEmpty(nameof(time.Id), time.Id);

            dictionary.Add(time.Id, time);
            time.Schedule = schedule;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public bool Remove(Comb id)
        {
            return dictionary.Remove(id);
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ScheduleTime Get(Comb id)
        {
            return dictionary[id];
        }

        #region IEnumerator 成员

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<ScheduleTime> IEnumerable<ScheduleTime>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        #endregion

        #region ISecondaryMetaModelEnumerable

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
        {
            return Get(Plain.DeserializeComb(index));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        void ISecondaryMetaModelEnumerable.Remove(string index)
        {
            Remove(Plain.DeserializeComb(index));
        }

        #endregion

    }
}

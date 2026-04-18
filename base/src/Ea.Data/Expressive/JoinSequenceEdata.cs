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
using System.Text;

namespace Ea.Data.Expressive
{
    /// <summary>
    /// TODO: 考虑专用于的聚合的估值计算，且必须规定那个数据源为聚合主数据源（与查询数据源类似）
    /// </summary>
    public sealed class JoinSequenceEdata
    {
        private readonly JoinSegmentEdata start;
        private readonly Dictionary<string, List<JoinSegmentEdata>> levels = new Dictionary<string, List<JoinSegmentEdata>>();
        private string maxJoinPrefix = String.Empty;
        private int maxNegetiveCount = -1;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        public JoinSequenceEdata(Edata start)
        {
            this.start = new JoinSegmentEdata(start, null, null);
            List<JoinSegmentEdata> list = new List<JoinSegmentEdata>();
            list.Add(this.start);
            levels.Add(String.Empty, list);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public int MaxLevelCount()
        {
            return levels[maxJoinPrefix].Count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public Edata Get(IRunningContext runningContext, string joinPrefix, int index)
        {
            JoinSegmentEdata searchStart = levels[maxJoinPrefix][index];
            JoinSegmentEdata[] searchSegments = GetSegments(searchStart);
            JoinSegment[] targetJoinSegments = JoinSequence.Parse(runningContext, start.Data.EntityName, joinPrefix).ToSegments();

            int targetIndex = -1;
            searchStart = start;
            int searchLength = Math.Min(searchSegments.Length, targetJoinSegments.Length);
            for(int i = 0; i < searchLength; i++)
            {
                if (searchSegments[i].JoinSegment.ToString() == targetJoinSegments[i].ToString())
                {
                    targetIndex = i;
                    searchStart = searchSegments[targetIndex];
                }
            }

            JoinSegmentEdata result = searchStart;
            targetIndex++;
            while (targetIndex < targetJoinSegments.Length)
            {
                List<JoinSegmentEdata> nexts;
                if (result.TryGetNext(targetJoinSegments[targetIndex].ToString(), out nexts))
                {
                    result = nexts[0];
                }
                else
                {
                    throw new EaException(String.Format("Cannot find {0}.", joinPrefix));
                }
                targetIndex++;
            }
            return result.Data;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="start"></param>
        /// <returns></returns>
        private static JoinSegmentEdata[] GetSegments(JoinSegmentEdata start)
        {
            List<JoinSegmentEdata> list = new List<JoinSegmentEdata>();
            JoinSegmentEdata current = start;
            while(current != null)
            {
                list.Add(current);
                current = current.Parent;
            }
            list.Reverse();
            return list.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="joinSequence"></param>
        public void Load(IRunningContext runningContext, JoinSequence joinSequence)
        {
            if (joinSequence.IsEmpty)
            {
                return;
            }

            JoinSegment[] joinSegments = joinSequence.ToSegments();
            RecursiveLoadNext(runningContext, start, joinSegments, -1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="joinSegments"></param>
        /// <param name="segmentIndex"></param>
        /// <returns>是否有效（至少有一个有效下级，或当前是最后一级）</returns>
        private bool RecursiveLoadNext(IRunningContext runningContext, JoinSegmentEdata current, JoinSegment[] joinSegments, int segmentIndex)
        {
            segmentIndex++;
            JoinSegment currentJoinSegment = joinSegments[segmentIndex];

            if (segmentIndex + 1 == joinSegments.Length)
            {
                // 当前已到最后一级
                Register(current);
                return true;
            }

            List<JoinSegmentEdata> nextJoinSegmentEdataList;
            if (!current.TryGetNext(currentJoinSegment.ToString(), out nextJoinSegmentEdataList))
            {
                List<Edata> nextDataList = currentJoinSegment.Inquiry(runningContext.Actuator<IDao>(), current.Data.ToList(), null);
                if (nextDataList.Count == 0)
                {
                    current.Register(currentJoinSegment, new List<JoinSegmentEdata>());
                    return false;
                }
                nextJoinSegmentEdataList = CUtil.Convert<Edata, JoinSegmentEdata>(nextDataList, delegate(Edata data) { return new JoinSegmentEdata(data, current, currentJoinSegment); });
                current.Register(currentJoinSegment, nextJoinSegmentEdataList);
            }

            int validChildCount = 0;
            foreach (JoinSegmentEdata nextJoinSegmentEdata in nextJoinSegmentEdataList)
            {
                nextJoinSegmentEdataList.Add(nextJoinSegmentEdata);
                if (RecursiveLoadNext(runningContext, nextJoinSegmentEdata, joinSegments, segmentIndex))
                {
                    validChildCount++;
                }
            }

            if (segmentIndex == 0)
            {
                // 跳过根节点的注册
                return false;
            }

            if (validChildCount == 0)
            {
                Unregister(current);
                return false;
            }

            Register(current);
            current.Register(currentJoinSegment, nextJoinSegmentEdataList);
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinSegmentEdata"></param>
        private void Unregister(JoinSegmentEdata joinSegmentEdata)
        {
            if (!joinSegmentEdata.IsRegistered)
            {
                return;
            }

            string joinPrefix = BuildJoinPrefix(joinSegmentEdata);
            CUtil.EnsureGet<string, List<JoinSegmentEdata>>(levels, joinPrefix).Add(joinSegmentEdata);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinSegmentEdata"></param>
        private void Register(JoinSegmentEdata joinSegmentEdata)
        {
            string joinPrefix = BuildJoinPrefix(joinSegmentEdata);
            List<JoinSegmentEdata> list;
            if (!levels.TryGetValue(joinPrefix, out list))
            {
                levels.Add(joinPrefix, list = new List<JoinSegmentEdata>());
                int negativeSegmentCount = CountNegativeSegments(joinSegmentEdata.JoinSegment);
                if (negativeSegmentCount > maxNegetiveCount)
                {
                    maxJoinPrefix = joinPrefix;
                    maxNegetiveCount = negativeSegmentCount;
                }
            }
            CUtil.EnsureGet<string, List<JoinSegmentEdata>>(levels, joinPrefix).Add(joinSegmentEdata);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinSegmentEdata"></param>
        /// <returns></returns>
        private static string BuildJoinPrefix(JoinSegmentEdata joinSegmentEdata)
        {
            return joinSegmentEdata == null ? String.Empty : (BuildJoinPrefix(joinSegmentEdata.Parent) + joinSegmentEdata.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segment"></param>
        /// <returns></returns>
        private static int CountNegativeSegments(JoinSegment segment)
        {
            return segment.Previous == null ? (segment.IsNegative ? 1 : 0) : CountNegativeSegments(segment.Previous) + (segment.IsNegative ? 1 : 0);
        }
    }
}

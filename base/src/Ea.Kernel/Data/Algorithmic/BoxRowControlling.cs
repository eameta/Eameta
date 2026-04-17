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

namespace Ea.Data.Algorithmic
{
   /// <summary>
   /// 盒子分配行控制方式
   /// </summary>
   public enum BoxRowControlling
   {
      /// <summary>
      /// 不控制
      /// </summary>
      Default,

      /// <summary>
      /// 此后断行
      /// </summary>
      BreakRow,

      /// <summary>
      /// 与下一个同行
      /// </summary>
      JoinNext
   }
}


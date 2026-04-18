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

namespace Ea.Data.Importable
{
   /// <summary>
   /// 
   /// </summary>
   public sealed class ImportReturn
   {
      private readonly int success;
      private readonly int skip;
      private readonly int error;
      private readonly string dataBrief;
      private readonly int next;

      /// <summary>
      /// 
      /// </summary>
      /// <param name="success"></param>
      /// <param name="skip"></param>
      /// <param name="error"></param>
      /// <param name="dataBrief"></param>
      /// <param name="next"></param>
      public ImportReturn(int success, int skip, int error, string dataBrief, int next)
      {
         this.success = success;
         this.skip = skip;
         this.error = error;
         this.dataBrief = dataBrief;
         this.next = next;
      }

      public int Success
      {
         get { return success; }
      }

      public int Skip
      {
         get { return skip; }
      }

      public int Error
      {
         get { return error; }
      }

      public string DataBrief
      {
         get { return dataBrief; }
      }

      public int Next
      {
         get { return next; }
      }
   }
}

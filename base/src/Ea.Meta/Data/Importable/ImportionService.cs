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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Data.Importable
{
   /// <summary>
   /// 
   /// </summary>
   [Service(typeof(ImportionService), typeof(ImportPlanService))]
   public class ImportionService: AbstractService
   {
      private ConcurrentDictionary<Comb, Importion> cache;

      /// <summary>
      /// 
      /// </summary>
      /// <param name="runningContext"></param>
      /// <param name="id"></param>
      /// <returns></returns>
      public Importion Get(IRunningContext runningContext, Comb id)
      {
         return cache.GetOrAdd(id, new Creator(runningContext).Get);
      }

      /// <summary>
      /// 创建一次导入
      /// </summary>
      /// <param name="runningContext"></param>
      /// <param name="planId">导入计划标识</param>
      /// <param name="originalFileName">保存到导入临时目录中的文件名（含扩展名）</param>
      /// <param name="pieceSize">分片大小（每次导入的数据条数）</param>
      /// <returns></returns>
      /// <remarks>
      /// 调用方获取到导入对象后，应依次执行：SaveOriginalFile（保存上传的数据文件）、
      /// GenerateIntermediateData（生成中间数据）、Import（分片导入）。
      /// 如需在请求之间恢复导入对象，请另外调用 Importion.SaveToFile。
      /// </remarks>
      public Importion Create(IRunningContext runningContext, Comb planId, string originalFileName, int pieceSize = 10)
      {
         ArgumentValidation.CheckEmpty(nameof(originalFileName), originalFileName);

         Importion importion = new Importion();
         importion.Id = runningContext.Kernel.TempDir.NewId();
         importion.PlanId = planId;
         importion.OriginalFileName = originalFileName;
         importion.RawFileName = originalFileName;
         importion.PieceSize = pieceSize;
         importion.Initialize(runningContext);
         Register(importion);
         return importion;
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="importion"></param>
      public void Register(Importion importion)
      {
         cache.TryAdd(importion.Id, importion);
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="runningContext"></param>
      protected override void OnStart(IRunningContext runningContext)
      {
         cache = new ConcurrentDictionary<Comb, Importion>();
      }

      /// <summary>
      /// 
      /// </summary>
      private sealed class Creator
      {
         private readonly IRunningContext runningContext;

         public Creator(IRunningContext runningContext)
         {
            this.runningContext = runningContext;
         }

         public Importion Get(Comb id)
         {
            string temporaryDirectoryPath = runningContext.Kernel.TempDir.GetDirectoryPath(id);
            string xml = File.ReadAllText(Path.Combine(temporaryDirectoryPath, Importion.XML));
            Importion importion = XmlUtil.Deserialize<Importion>(runningContext.Kernel, xml);
            importion.Initialize(runningContext);
            return importion;
         }
      }
   }
}

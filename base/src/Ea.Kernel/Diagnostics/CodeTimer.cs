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
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Ea.Diagnostics
{
    /// <summary>
    /// 
    /// </summary>
    /// <remarks>
    /// http://www.cnblogs.com/jeffreyzhao/archive/2009/03/10/codetimer.html
    /// 以及
    /// http://www.cnblogs.com/eaglet/archive/2009/03/10/1407791.html
    /// </remarks>
    public static class CodeTimer
    {
        [DllImport( "kernel32.dll", SetLastError = true )]
        static extern bool GetThreadTimes( IntPtr hThread, out long lpCreationTime, out long lpExitTime, out long lpKernelTime, out long lpUserTime );

        [DllImport( "kernel32.dll" )]
        static extern IntPtr GetCurrentThread();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private static long GetCurrentThreadTimes()
        {
            long l;
            long kernelTime, userTimer;
            GetThreadTimes( GetCurrentThread(), out l, out l, out kernelTime, out userTimer );
            return kernelTime + userTimer;
        }

        /// <summary>
        /// 预热
        /// </summary>
        /// <remarks>
        /// 应该在测试开始前调用。首先它会把当前进程及当前线程的优先级设为最高，这样便可以相对减少操作系统在调度上造成的干扰。
        /// 然后调用一次Time方法进行“预热”，让JIT将IL编译成本地代码，让Time方法尽快“进入状态”。
        /// </remarks>
        public static void Initialize()
        {
            Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.High;
            Thread.CurrentThread.Priority = ThreadPriority.Highest;
            Time( String.Empty, 1, delegate { } );
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="iteration"></param>
        /// <param name="action"></param>
        public static void Time( string name, int iteration, Action action )
        {
            if ( String.IsNullOrEmpty( name ) )
            {
                return;
            }

            if ( action == null )
            {
                return;
            }

            //1. Print name
            ConsoleColor currentForeColor = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine( name );


            // 2. Record the latest GC counts
            //GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced);
            GC.Collect( GC.MaxGeneration );
            int[] gcCounts = new int[GC.MaxGeneration + 1];
            for ( int i = 0; i <= GC.MaxGeneration; i++ )
            {
                gcCounts[i] = GC.CollectionCount( i );
            }

            // 3. Run action
            Stopwatch watch = new Stopwatch();
            watch.Start();
            long ticksFst = GetCurrentThreadTimes(); //100 nanosecond one tick

            for ( int i = 0; i < iteration; i++ ) action();
            long ticks = GetCurrentThreadTimes() - ticksFst;
            watch.Stop();

            // 4. Print CPU
            Console.ForegroundColor = currentForeColor;
            Console.WriteLine( "\tTime Elapsed:\t\t" + watch.ElapsedMilliseconds.ToString( "N0" ) + "ms" );
            Console.WriteLine( "\tTime Elapsed (one time):" + ( watch.ElapsedTicks / iteration * 10 ).ToString( "N0" ) + "us" );
            Console.WriteLine( "\tCPU time:\t\t" + ( ticks * 100 ).ToString( "N0" ) + "ns" );
            Console.WriteLine( "\tCPU time (one time):\t" + ( ticks * 100 / iteration ).ToString( "N0" ) + "ns" );

            // 5. Print GC
            for ( int i = 0; i <= GC.MaxGeneration; i++ )
            {
                int count = GC.CollectionCount( i ) - gcCounts[i];
                Console.WriteLine( "\tGen " + i + ": \t\t\t" + count );
            }

            Console.WriteLine();
        }
    }
}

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

namespace Ea
{
    /// <summary>
    /// CPU信息
    /// </summary>
    public static class CpuInfo
    {
        internal static readonly IntPtr INVALID_HANDLE_VALUE;

        private static int numberOfProcessors;

        /// <summary>
        /// 
        /// </summary>
        static CpuInfo()
        {
            INVALID_HANDLE_VALUE = new IntPtr( -1 );
        }

        /// <summary>
        /// 获取CPU数量
        /// </summary>
        /// <returns></returns>
        internal static int GetNumProcessCPUs()
        {
            if ( numberOfProcessors == 0 )
            {
                SYSTEM_INFO system_info;
                GetSystemInfo( out system_info );
                if ( system_info.dwNumberOfProcessors == 1 )
                {
                    numberOfProcessors = 1;
                }
                else
                {
                    IntPtr ptr2;
                    IntPtr ptr3;
                    if ( GetProcessAffinityMask( INVALID_HANDLE_VALUE, out ptr2, out ptr3 ) == 0 )
                    {
                        numberOfProcessors = 1;
                    }
                    else
                    {
                        int num2 = 0;
                        if ( IntPtr.Size == 4 )
                        {
                            for ( uint i = (uint)( (int)ptr2 ); i != 0; i = i >> 1 )
                            {
                                if ( ( i & 1 ) == 1 )
                                {
                                    num2++;
                                }
                            }
                        }
                        else
                        {
                            for ( ulong j = (ulong)( (long)ptr2 ); j != 0L; j = j >> 1 )
                            {
                                if ( ( j & ( (ulong)1L ) ) == 1L )
                                {
                                    num2++;
                                }
                            }
                        }
                        numberOfProcessors = num2;
                    }
                }
            }
            return numberOfProcessors;
        }

        /// <summary>
        /// 
        /// </summary>
        [StructLayout( LayoutKind.Sequential, Pack = 1 )]
        internal struct SYSTEM_INFO
        {
            public ushort wProcessorArchitecture;
            public ushort wReserved;
            public uint dwPageSize;
            public IntPtr lpMinimumApplicationAddress;
            public IntPtr lpMaximumApplicationAddress;
            public IntPtr dwActiveProcessorMask;
            public uint dwNumberOfProcessors;
            public uint dwProcessorType;
            public uint dwAllocationGranularity;
            public ushort wProcessorLevel;
            public ushort wProcessorRevision;
        }
 
        [DllImport( "kernel32.dll", CharSet = CharSet.Unicode )]
        internal static extern void GetSystemInfo( out SYSTEM_INFO si );

        [DllImport( "kernel32.dll" )]
        internal static extern int GetProcessAffinityMask( IntPtr handle, out IntPtr processAffinityMask, out IntPtr systemAffinityMask );
    }
}

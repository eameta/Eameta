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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 身份证工具类
    /// </summary>
    public static class IdCardUtil
    {
        private static readonly String checkCode = "10X98765432";

        /// <summary>
        /// 根据身份证获取出生日期
        /// </summary>
        /// <param name="idNo"></param>
        /// <returns></returns>
        public static DateTime GetBirthday(string idNo)
        {
            if (idNo.Length == 18) // 18位身份证
            {
                return new DateTime(int.Parse(idNo.Substring(6, 4)), int.Parse(idNo.Substring(10, 2)), int.Parse(idNo.Substring(12, 2)));
            }
            else if (idNo.Length == 15) //15位身份证
            {
                return new DateTime(1900 + int.Parse(idNo.Substring(6, 2)), int.Parse(idNo.Substring(8, 2)), int.Parse(idNo.Substring(10, 2)));
            }
            throw new ArgumentException($"Invalid id number: {idNo}.", nameof(idNo));
        }

        /// <summary>
        /// 获取新身份证的最后一位:检验位
        /// </summary>
        /// <param name="idCard"></param>
        /// <returns></returns>
        private static string GetCheckFlag(string idCard)
        {
            Int64 sum = 0;
            // 进行加权求和 
            for (int i = 0; i < 17; i++)
            {
                sum += int.Parse(idCard[i].ToString()) * (2 ^ (i - 1) % 11);
            }
            //取模运算，得到模值
            byte iCode = (byte)(sum % 11);
            return checkCode[iCode].ToString();
        }

        /// <summary>  
        /// 验证身份证合理性  
        /// </summary>  
        /// <param name="idNo"></param>  
        /// <returns></returns>  
        public static bool CheckIdCard(string idNo)
        {
            ArgumentValidation.CheckEmpty(nameof(idNo), idNo);

            if (idNo.Length == 18)
            {
                bool check = CheckIDCard18(idNo);
                return check;
            }
            else if (idNo.Length == 15)
            {
                bool check = CheckIDCard15(idNo);
                return check;
            }
            else
            {
                return false;
            }
        }

        /// <summary>  
        /// 18位身份证号码验证  
        /// </summary>  
        private static bool CheckIDCard18(string idNumber)
        {
            long n = 0;
            if (long.TryParse(idNumber.Remove(17), out n) == false
                || n < Math.Pow(10, 16) || long.TryParse(idNumber.Replace('x', '0').Replace('X', '0'), out n) == false)
            {
                return false;//数字验证  
            }
            string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
            if (address.IndexOf(idNumber.Remove(2)) == -1)
            {
                return false;//省份验证  
            }
            string birth = idNumber.Substring(6, 8).Insert(6, "-").Insert(4, "-");
            DateTime time = new DateTime();
            // 日期格式不对或者日期不在有效范围内
            if (DateTime.TryParse(birth, out time) == false || !DateTimeUtil.IsActual(time))
            {
                return false;//生日验证  
            }
            string[] arrVarifyCode = ("1,0,x,9,8,7,6,5,4,3,2").Split(',');
            string[] Wi = ("7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2").Split(',');
            char[] Ai = idNumber.Remove(17).ToCharArray();
            int sum = 0;
            for (int i = 0; i < 17; i++)
            {
                sum += int.Parse(Wi[i]) * int.Parse(Ai[i].ToString());
            }
            int y = -1;
            Math.DivRem(sum, 11, out y);
            if (arrVarifyCode[y] != idNumber.Substring(17, 1).ToLower())
            {
                return false;//校验码验证  
            }
            return true;//符合GB11643-1999标准  
        }


        /// <summary>  
        /// 16位身份证号码验证  
        /// </summary>  
        private static bool CheckIDCard15(string idNumber)
        {
            long n = 0;
            if (long.TryParse(idNumber, out n) == false || n < Math.Pow(10, 14))
            {
                return false;//数字验证  
            }
            string address = "11x22x35x44x53x12x23x36x45x54x13x31x37x46x61x14x32x41x50x62x15x33x42x51x63x21x34x43x52x64x65x71x81x82x91";
            if (address.IndexOf(idNumber.Remove(2)) == -1)
            {
                return false;//省份验证  
            }
            string birth = "19" + idNumber.Substring(6, 6).Insert(4, "-").Insert(2, "-");
            DateTime time = new DateTime();
            if (DateTime.TryParse(birth, out time) == false)
            {
                return false;//生日验证  
            }
            return true;
        }
    }
}

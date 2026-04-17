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

namespace Ea.Globalization.Chinese
{
    /// <summary>
    /// 拼音帮助类
    /// </summary>
    public static class Pinyin
    {
        private const string CODE_DATA = "CJWGNSPGCENEGYPBTWXZDXYKYGTPJNMJQMBSGZSCYJSYYFPGGBZGYDYWJKGALJSWKBJQHYJWPDZLSGMR"
                        + "YBYWWCCGZNKYDGTTNGJEYEKZYDCJNMCYLQLYPYQBQRPZSLWBDGKJFYXJWCLTBNCXJJJJCXDTQSQZYCDXXHGCKBPHFFSS"
                        + "PYBGMXJBBYGLBHLSSMZMPJHSOJNGHDZCDKLGJHSGQZHXQGKEZZWYMCSCJNYETXADZPMDSSMZJJQJYZCJJFWQJBDZBJGD"
                        + "NZCBWHGXHQKMWFBPBQDTJJZKQHYLCGXFPTYJYYZPSJLFCHMQSHGMMXSXJPKDCMBBQBEFSJWHWWGCKPYLQBGLDLCCTNMA"
                        + "EDDKSJNGKCSGXLHZAYBDBTSDKDYLHGYMYLCXPYCJNDQJWXQXFYYFJLEJBZRWCCQHQCSBZKYMGPLBMCRQCFLNYMYQMSQT"
                        + "RBCJTHZTQFRXCHXMCJCJLXQGJMSHZKBSWXEMDLCKFSYDSGLYCJJSSJNQBJCTYHBFTDCYJDGWYGHQFRXWCKQKXEBPDJPX"
                        + "JQSRMEBWGJLBJSLYYSMDXLCLQKXLHTJRJJMBJHXHWYWCBHTRXXGLHJHFBMGYKLDYXZPPLGGPMTCBBAJJZYLJTYANJGBJ"
                        + "FLQGDZYQCAXBKCLECJSZNSLYZHLXLZCGHBXZHZNYTDSBCJKDLZAYFFYDLABBGQSZKGGLDNDNYSKJSHDLXXBCGHXYGGDJ"
                        + "MMZNGMMCCGWZSZXSJBZNMLZDTHCQYDBDLLSCDDNLKJYHJSYCJLKOHQASDHNHCSGAEHDAASHTCPLCPQYBSDMPJLPCJAQL"
                        + "CDHJJASPRCHNGJNLHLYYQYHWZPNCCGWWMZFFJQQQQXXACLBHKDJXDGMMYDJXZLLSYGXGKJRYWZWYCLZMCSJZLDBNDCFC"
                        + "XYHLSCHYCJQPPQAGMNYXPFRKSSBJLYXYJJGLNSCMHCWWMNZJJLHMHCHSYPPTTXRYCSXBYHCSMXJSXNBWGPXXTAYBGAJC"
                        + "XLYPDCCWQOCWKCCSBNHCPDYZNBCYYTYCKSKYBSQKKYTQQXFCWCHCWKELCQBSQYJQCCLMTHSYWHMKTLKJLYCHWHEQJHTJ"
                        + "HPPQPQSCFYMMCMGBMHGLGSLLYSDLLLJPCHMJHWLJCYHZJXHDXJLHXRSWLWZJCBXMHZQXSDZPMGFCSGLSDYMJSHXPJXOM"
                        + "YQKNMYBLRTHBCFTPMGYXLCHLHLZYLXGSSSSCCLSLDCLEPBHSHXYYFHBMGDFYCNJQWLQHJJCYWJZTEJJDHFBLQXTQKWHD"
                        + "CHQXAGTLXLJXMSLJHDZKZJECXJCJNMBBJCSFYWKBJZGHYSDCPQYRSLJPCLPWXSDWEJBJCBCNAYTMGMBAPCLYQBCLZXCB"
                        + "NMSGGFNZJJBZSFQYNDXHPCQKZCZWALSBCCJXPOZGWKYBSGXFCFCDKHJBSTLQFSGDSLQWZKXTMHSBGZHJCRGLYJBPMLJS"
                        + "XLCJQQHZMJCZYDJWBMJKLDDPMJEGXYHYLXHLQYQHKYCWCJMYHXNATJHYCCXZPCQLBZWWWTWBQCMLBMYNJCCCXBBSNZZL"
                        + "JPLJXYZTZLGCLDCKLYRZZGQTGJHHGJLJAXFGFJZSLCFDQZLCLGJDJCSNCLLJPJQDCCLCJXMYZFTSXGCGSBRZXJQQCCZH"
                        + "GYJDJQQLZXJYLDLBCYAMCSTYLBDJBYREGKLZDZHLDSZCHZNWCZCLLWJQJJJKDGJCOLBBZPPGLGHTGZCYGEZMYCNQCYCY"
                        + "HBHGXKAMTXYXNBSKYZZGJZLQJDFCJXDYGJQJJPMGWGJJJPKJSBGBMMCJSSCLPQPDXCDYYKYPCJDDYYGYWCHJRTGCNYQL"
                        + "DKLJCZZGZCCJGDYKSGPZMDLCPHNJAFYZDJCNMWESCSGLBTZCGMSDLLYXQSXSBLJSBBSGGHFJLWPMZJNLYYWDQSHZXTYY"
                        + "WHMCYHYWDBXBTLMSWYYFSBJCBDXXLHJHFPSXZQHFZMQCZTQCXZXRDKDJHNNYZQQFNQDMMGNYDXMJGDHCDYCBFFALLZTD"
                        + "LTFKMXQZDNGEQDBDCZJDXBZGSQQDDJCMBKXFFXMKDMCSYCHZCMLJDJYNHPRSJMKMPCKLGDBQTFZSWTFGGLYPLLJZHGJJ"
                        + "GYPZLTCSMCNBTJBHFKDHBYZGKPBBYMTDLSXSBNPDKLEYCJNYCDYKZDDHQGSDZSCTARLLTKZLGECLLKJLJJAQNBDGGGHF"
                        + "JTZQJSECSHALQFMMGJNLYJBBTMLYCXDCJPLDLPCQDHSYCBZSCKBZMSLJFLHRBJSNBRGJHXPDGDJYBZGDLGCSEZGXLBLG"
                        + "YXTWMABCHECMWYJYZLLJJSHLGNDJLSLYGKDZPZXJYYZLPCXSZFGWYYDLYHCLJSCMBJHBLYJLYCBLYDPDQYSXKTBYTDKD"
                        + "XJYPCNRJMFDJGKLCCJBCTBJDDBBLBLCDQRPPXJCGLZCSHLTOLJNMDDDLNGKAQAKGJGYHHEZNMSHRPHQQJCHGMFPRXCJG"
                        + "DYCHGHLYRZQLCNGJNZSQDKQJYMSZSWLCFQJQXGBGGXMDJWLMCRNFKKFSYYLJBMQAMMMYCCTBSHCPTXXZZSMPHFSHMCLM"
                        + "LDJFYQXSDYJDJJZZHQPDSZGLSSJBCKBXYQZJSGPSXJZQZNQTBDKWXJKHHGFLBCSMDLDGDZDBLZKYCQNNCSYBZBFGLZZX"
                        + "SWMSCCMQNJQSBDQSJTXXMBLDXCCLZSHZCXRQJGJYLXZFJPHYMZQQYDFQJJLCZNZJCDGZYGCDXMZYSCTLKPHTXHTLBJXJ"
                        + "LXSCDQCCBBQJFQZFSLTJBTKQBSXJJLJCHCZDBZJDCZJCCPRNLQCGPFCZLCLCXZDMXMPHGSGZGSZZQJXLWTJPFSYASLCJ"
                        + "BTCKWCWMYTCSJJLJCQLWZMALBXYFBPNLSCHTGJWEJJXXGLLJSTGSHJQLZFKCGNNDSZFDEQFHBSAQDGYLBXMMYGSZLDYD"
                        + "JMJJRGBJGKGDHGKBLGKBDMBYLXWCXYTTYBKMRJJZXQJBHLMHMJJZMQASLDCYXYQDLQCAFYWYXQHZ";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static string GetPinYin(string text)
        {
            return GetPinYin(text, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <param name="withoutWhiteSpace"></param>
        /// <returns></returns>
        public static string GetPinYin(string text, bool withoutWhiteSpace)
        {
            if (String.IsNullOrEmpty(text))
            {
                if (withoutWhiteSpace)
                {
                    return String.Empty;
                }
                else
                {
                    return text;
                }
            }
            else
            {
                if (withoutWhiteSpace)
                {
                    // 排除空白字符
                    List<char> results = new List<char>();
                    for (int i = 0; i < text.Length; i++)
                    {
                        char pinYin = GetPinYin(text[i]);
                        if (!char.IsWhiteSpace(pinYin))
                        {
                            results.Add(pinYin);
                        }
                    }
                    return new string(results.ToArray());
                }
                else
                {
                    // 不排除空白字符
                    char[] results = new char[text.Length];
                    for (int i = 0; i < text.Length; i++)
                    {
                        results[i] = GetPinYin(text[i]);
                    }
                    return new string(results);
                }
            }
        }

        /// <summary>
        /// 得到单个字符的拼音首字母
        /// </summary>
        /// <param name="chr"></param>
        /// <returns></returns>
        public static Char GetPinYin(Char chr)
        {
            if (chr >= 0 && chr < 256)
            {
                return chr;
            }
            else
            {
                Int16 high;
                Int16 low;
                ParseHighLow(chr, out high, out low);

                if (high < 0 || low < 0)
                {
                    return ' ';
                    // 尝试转换繁体为简体
                    //chr = SimplifiedTraditional.ToSimplified(chr);
                    //ParseHighLow(chr, out high, out low);
                    //if (high < 0 || low < 0)
                    //{
                    //    return ' ';
                    //}
                }

                return GetX(Convert.ToInt32(String.Format("{0:D2}", high) + String.Format("{0:D2}", low)));
            }
        }

        /// <summary>
        /// 分析高位和低位
        /// </summary>
        /// <param name="chr"></param>
        /// <param name="high"></param>
        /// <param name="low"></param>
        private static void ParseHighLow(Char chr, out Int16 high, out Int16 low)
        {
            Encoding gb2312 = Encoding.GetEncoding("gb2312");
            byte[] unicodeBytes = Encoding.Unicode.GetBytes(new Char[] { chr });
            try
            {
                byte[] gb2312Bytes = Encoding.Convert(Encoding.Unicode, gb2312, unicodeBytes);
                if (gb2312Bytes != null && gb2312Bytes.Length == 2)
                {
                    high = (Int16)(Convert.ToInt16(gb2312Bytes[0]) - 160);
                    low = (Int16)(Convert.ToInt16(gb2312Bytes[1]) - 160);
                    return;
                }
            }
            catch (EncoderFallbackException)
            {
                // 字符无法被GB2312编码
            }

            high = low = -1;
        }

        /// <summary>
        /// 根据区位得到首字母
        /// </summary>
        /// <param name="gb2312Code"></param>
        /// <returns></returns>
        private static Char GetX(int gb2312Code)
        {
            if (gb2312Code >= 1601 && gb2312Code < 1637) return 'A';
            if (gb2312Code >= 1637 && gb2312Code < 1833) return 'B';
            if (gb2312Code >= 1833 && gb2312Code < 2078) return 'C';
            if (gb2312Code >= 2078 && gb2312Code < 2274) return 'D';
            if (gb2312Code >= 2274 && gb2312Code < 2302) return 'E';
            if (gb2312Code >= 2302 && gb2312Code < 2433) return 'F';
            if (gb2312Code >= 2433 && gb2312Code < 2594) return 'G';
            if (gb2312Code >= 2594 && gb2312Code < 2787) return 'H';
            if (gb2312Code >= 2787 && gb2312Code < 3106) return 'J';
            if (gb2312Code >= 3106 && gb2312Code < 3212) return 'K';
            if (gb2312Code >= 3212 && gb2312Code < 3472) return 'L';
            if (gb2312Code >= 3472 && gb2312Code < 3635) return 'M';
            if (gb2312Code >= 3635 && gb2312Code < 3722) return 'N';
            if (gb2312Code >= 3722 && gb2312Code < 3730) return 'O';
            if (gb2312Code >= 3730 && gb2312Code < 3858) return 'P';
            if (gb2312Code >= 3858 && gb2312Code < 4027) return 'Q';
            if (gb2312Code >= 4027 && gb2312Code < 4086) return 'R';
            if (gb2312Code >= 4086 && gb2312Code < 4390) return 'S';
            if (gb2312Code >= 4390 && gb2312Code < 4558) return 'T';
            if (gb2312Code >= 4558 && gb2312Code < 4684) return 'W';
            if (gb2312Code >= 4684 && gb2312Code < 4925) return 'X';
            if (gb2312Code >= 4925 && gb2312Code < 5249) return 'Y';
            if (gb2312Code >= 5249 && gb2312Code <= 5589) return 'Z';
            if (gb2312Code >= 5601 && gb2312Code <= 8794)
            {
                String _gbcode = gb2312Code.ToString();
                int pos = (Convert.ToInt16(_gbcode.Substring(0, 2)) - 56) * 94 + Convert.ToInt16(_gbcode.Substring(_gbcode.Length - 2, 2));
                return CODE_DATA[pos - 1];
            }
            return ' ';
        }
    }
}

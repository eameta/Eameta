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
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Captcha
{
    /// <summary>
    /// 
    /// </summary>
    public class CaptchaVO
    {

        /**
         * 验证码id(后台申请)
         */
        private String captchaId;

        private String projectCode;

        /**
         * 验证码类型:(clickWord,blockPuzzle)
         */
        private String captchaType;

        private String captchaOriginalPath;

        private String captchaFontType;

        private int captchaFontSize;

        private String secretKey;

        /**
         * 原生图片base64
         */
        private String originalImageBase64;

        /**
         * 滑块点选坐标
         */
        private PointVO point;

        /**
         * 滑块图片base64
         */
        private String jigsawImageBase64;

        /**
         * 点选文字
         */
        private List<String> wordList;

        /**
         * 点选坐标
         */
        private List<Point> pointList;


        /**
         * 点坐标(base64加密传输)
         */
        private String pointJson;


        /**
         * UUID(每次请求的验证码唯一标识)
         */
        private String token;

        /**
         * 校验结果
         */
        private Boolean result = false;

        /**
         * 后台二次校验参数
         */
        private String captchaVerification;

        /***
         * 客户端UI组件id,组件初始化时设置一次，UUID
         */
        private String clientUid;
        /***
         * 客户端的请求时间，预留字段
         */
        private long ts;

        /***
         * 客户端ip+userAgent
         */
        private String browserInfo;
        public void resetClientFlag()
        {
            this.browserInfo = null;
            this.clientUid = null;
        }

        public String getCaptchaId()
        {
            return captchaId;
        }

        public void setCaptchaId(String captchaId)
        {
            this.captchaId = captchaId;
        }

        public String getProjectCode()
        {
            return projectCode;
        }

        public void setProjectCode(String projectCode)
        {
            this.projectCode = projectCode;
        }

        public String getCaptchaType()
        {
            return captchaType;
        }

        public void setCaptchaType(String captchaType)
        {
            this.captchaType = captchaType;
        }

        public String getCaptchaOriginalPath()
        {
            return captchaOriginalPath;
        }

        public void setCaptchaOriginalPath(String captchaOriginalPath)
        {
            this.captchaOriginalPath = captchaOriginalPath;
        }

        public String getCaptchaFontType()
        {
            return captchaFontType;
        }

        public void setCaptchaFontType(String captchaFontType)
        {
            this.captchaFontType = captchaFontType;
        }

        public int getCaptchaFontSize()
        {
            return captchaFontSize;
        }

        public void setCaptchaFontSize(int captchaFontSize)
        {
            this.captchaFontSize = captchaFontSize;
        }

        public String getOriginalImageBase64()
        {
            return originalImageBase64;
        }

        public void setOriginalImageBase64(String originalImageBase64)
        {
            this.originalImageBase64 = originalImageBase64;
        }

        public PointVO getPoint()
        {
            return point;
        }

        public void setPoint(PointVO point)
        {
            this.point = point;
        }

        public String getJigsawImageBase64()
        {
            return jigsawImageBase64;
        }

        public void setJigsawImageBase64(String jigsawImageBase64)
        {
            this.jigsawImageBase64 = jigsawImageBase64;
        }

        public List<String> getWordList()
        {
            return wordList;
        }

        public void setWordList(List<String> wordList)
        {
            this.wordList = wordList;
        }

        public List<Point> getPointList()
        {
            return pointList;
        }

        public void setPointList(List<Point> pointList)
        {
            this.pointList = pointList;
        }

        public String getPointJson()
        {
            return pointJson;
        }

        public void setPointJson(String pointJson)
        {
            this.pointJson = pointJson;
        }

        public String getToken()
        {
            return token;
        }

        public void setToken(String token)
        {
            this.token = token;
        }

        public Boolean getResult()
        {
            return result;
        }

        public void setResult(Boolean result)
        {
            this.result = result;
        }

        public String getCaptchaVerification()
        {
            return captchaVerification;
        }

        public void setCaptchaVerification(String captchaVerification)
        {
            this.captchaVerification = captchaVerification;
        }

        public String getSecretKey()
        {
            return secretKey;
        }

        public void setSecretKey(String secretKey)
        {
            this.secretKey = secretKey;
        }

        public String getClientUid()
        {
            return clientUid;
        }

        public void setClientUid(String clientUid)
        {
            this.clientUid = clientUid;
        }

        public long getTs()
        {
            return ts;
        }

        public void setTs(long ts)
        {
            this.ts = ts;
        }

        public String getBrowserInfo()
        {
            return browserInfo;
        }

        public void setBrowserInfo(String browserInfo)
        {
            this.browserInfo = browserInfo;
        }
    }
}

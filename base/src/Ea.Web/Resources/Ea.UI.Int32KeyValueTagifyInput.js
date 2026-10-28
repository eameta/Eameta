/*
* Int32KeyValueTagifyInput 整数键值对Tagify输入控件
*/
export function Int32KeyValueTagifyInput(options) {
    const input = document.getElementById(options.input);
    const tagify = new Tagify(input, {
        enforceWhitelist: false,
        delimiters: ',| ',
        validate: function (tagData) {
            const tagValue = typeof tagData === 'object' ? tagData.value : tagData;
            if (tagValue.includes('.')) {
                const keyValuePattern = /^\d+\..+$/;
                if (!keyValuePattern.test(tagValue)) {
                    return "格式错误，手动输入请遵循 '数字.文本' 格式";
                }
            }
            return true;
        },
        templates: {
            tag: function (tagData) {
                const parts = tagData.value.split('.');
                const key = parts[0] || '';           // 安全取第一个
                const value = parts.slice(1).join('.');
                return `
                <tag title="${tagData.value}" contenteditable='false' spellcheck="false" 
                     class='tagify__tag ${tagData.class ? tagData.class : ""}' 
                     ${this.getAttributes(tagData)}>
                    <x title='remove tag' class='tagify__tag__removeBtn'></x>
                    <div>
                        <span class="tag-key" style="font-weight:bold; color:#1976d2; margin-right:4px;">${key}.</span>
                        <span class="tag-value">${value}</span>
                    </div>
                </tag>
            `;
            }
        }
    });

    let autoIndex = 1;

    // 1. 监听 before:add —— 仅用于更新计数器（检测手动输入的数字）
    tagify.on('before:add', function (e) {
        const tagData = e.detail.data;
        const val = tagData.value.trim();
        const match = val.match(/^(\d+)\.(.+)$/);
        if (match) {
            const manualNum = parseInt(match[1], 10);
            if (manualNum >= autoIndex) {
                autoIndex = manualNum + 1;
            }
        }
        // 不修改 tagData.value，留给 add 处理
    });

    // 2. 监听 add —— 执行自动编号并替换标签
    tagify.on('add', function (e) {
        const tagData = e.detail.data;
        const tagElm = e.detail.tag;              // 标签 DOM 元素
        const originalValue = tagData.value.trim();
        const match = originalValue.match(/^(\d+)\.(.+)$/);

        if (!match) {
            // 纯文本 → 自动编号
            const finalValue = `${autoIndex}.${originalValue}`;
            autoIndex++;

            // 替换当前标签的内容（确保最终显示正确）
            tagify.replaceTag(tagElm, { value: finalValue });
        }
        // 已有编号则无需操作（计数器已在 before:add 更新）
    });

    // 3. 导出最终键值对（使用 tagify.value 避免类型错误）
    tagify.on('change', function () {
        const parsedKeyValues = tagify.value.map(tag => {
            const val = tag.value || '';
            const parts = val.split('.', 2);
            return {
                key: parseInt(parts[0], 10) || 0,
                text: parts.length > 1 ? parts[1] : val
            };
        });
        console.log('最终解析的键值对:', parsedKeyValues);
    });
}
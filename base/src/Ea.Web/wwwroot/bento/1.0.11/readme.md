在 Bento 页面中，`window.bento` 提供了两个核心接口：

- **`window.bento.doc`** —— 返回当前文档的完整 JSON 对象（引用，可直接序列化）。
- **`window.bento.loadDoc(json)`** —— 接收 JSON 对象或字符串，替换当前文档（可撤销）。

因此，**“复制文档 JSON 到服务器”**和**“从服务器加载 JSON 替换”**都可以通过简单的 `fetch` 调用来实现。

---

### 1️⃣ 将当前文档 JSON 发送到服务器

你可以在浏览器的开发者工具控制台中执行，或将其添加为页面中的一个按钮点击事件。

```javascript
// 获取当前文档 JSON
const docJson = window.bento.doc;

// 发送到你的后端 API
fetch('/api/save', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(docJson)
})
  .then(response => response.json())
  .then(data => console.log('保存成功', data))
  .catch(err => console.error('保存失败', err));
```

> 如果只需要**复制到剪贴板**（本地调试用）：
> ```javascript
> navigator.clipboard.writeText(JSON.stringify(window.bento.doc, null, 2));
> ```

---

### 2️⃣ 从服务器加载 JSON 并替换当前文档

```javascript
// 从服务器获取文档 JSON
fetch('/api/get/my-deck')
  .then(response => response.json())
  .then(json => {
    // 直接替换（可撤销）
    window.bento.loadDoc(json);
  })
  .catch(err => console.error('加载失败', err));
```

> 如果服务器返回的是纯文本（JSON 字符串），`loadDoc` 也接受字符串，无需提前解析。

---

### 3️⃣ 在页面中添加永久按钮（自定义 UI）

如果你想在 Bento 界面中集成这两个功能，可以在页面中额外注入 HTML 按钮，并绑定上述逻辑。例如：

```html
<button id="saveBtn">保存到服务器</button>
<button id="loadBtn">从服务器加载</button>
<script>
  document.getElementById('saveBtn').addEventListener('click', () => {
    fetch('/api/save', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(window.bento.doc)
    }).then(res => res.json()).then(console.log);
  });

  document.getElementById('loadBtn').addEventListener('click', () => {
    fetch('/api/get/my-deck')
      .then(res => res.json())
      .then(json => window.bento.loadDoc(json));
  });
</script>
```

> 注意：如果直接修改原始的 `.bento.html` 文件，这些按钮会永久存在于页面中。但这样做会改变文档本身的结构（添加了非 Bento 规范的 HTML），可能不是最佳实践。更推荐的方式是使用浏览器扩展或用户脚本，或者通过 Bento 的“About → Replace document from JSON…”手动粘贴，但既然你问“如何实现”，上述代码足以实现需求。

---

### 4️⃣ 加载指定文档的其他方式

- 通过 URL 参数：例如 `https://your-domain.com/deck.bento.html?docId=myDeck`，然后在页面加载时用 JavaScript 读取参数，从服务器获取对应的 JSON 并调用 `loadDoc`。
- 直接托管不同文件：每个 `.bento.html` 本身就是一个完整的文档，服务器只需提供静态文件即可直接访问（无需 `loadDoc`）。这是最自然的方式，适合只读播放。

---

### 总结

- **保存**：`fetch` 发送 `window.bento.doc`。
- **加载**：`fetch` 获取 JSON 后传入 `window.bento.loadDoc(json)`。

所有逻辑都在前端完成，服务器端只需提供相应的 API 接口即可。
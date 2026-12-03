# FSharp.Idioms

F# 惯用法（idioms）工具库，`netstandard2.0`，无第三方运行时依赖（仅 `System.Text.Json` / `System.Text.Encoding.CodePages`）。

本文只讲**库的分类与边界**，不逐个介绍函数。

- 查某个函数的签名与语义 → 同名 `.fsi`（唯一权威签名 + `///` 文档，编译期强制校验）
- 查某个函数的实际行为与边界 → `FSharp.Idioms.Tests/<模块名>Test.fs`
- 本文不重复这两者的内容

---

## 分类总览

| 分类 | 模块 |
| --- | --- |
| 集合与序列 | `Array` `List` `Seq` `Set` `Map` |
| 迭代器与缓冲 | `Iterator` `ArrayStack` `CircularBuffer` `CircularBufferIterator` `CompletionObserver` |
| 字符串与文本 | `String` `Char` `Line` `Tsv` `OrdinalIgnoreCase` `RegularExpressions` `Utf8bom` |
| 文件与编码 | `File` |
| 数值与进制 | `Byte` `Int64` `UInt64` `Hexadecimal` `Decimal`（已废弃） |
| 函数式基础 | `Either` `Pair` `Triple` `Memoization` `PointFree` `ActivePatterns` `ComparisonActivePatterns` |
| 图算法 | `Graph` `Eulerian` |
| JSON | `Json` `Jsons/*` `JsonString` `JsonNumber` `JsonPath` `JsonNode` `JsonElement` `JsonDocument` |
| 反射与字面量 | `Reflection/*` `Literals/*` `Zeros/*` `Literal` `FSharpCodeUtils` |
| 比较器 | `EqualityComparers/EqualityComparerUtils` |

### 集合与序列

`Array` / `List` / `Seq` / `Set` / `Map` 是 BCL 同名模块的**补充**，均带 `[<RequireQualifiedAccess>]`，与原模块并存而不遮蔽。定位是 BCL 未覆盖的缺口：结构级操作（对齐、切分、前缀判断、交叉）、带副作用的 `tap` / `tapi`、以及少量转换辅助。核心能力仍应优先用 BCL。

### 迭代器与缓冲

一组**有状态、可推进**的小类型，用于流式读取与背压场景。

- `Iterator<'a>`：带当前位置，逐步前进；`ArrayStack<'T>`：以数组为栈底的游标式遍历
- `CircularBuffer<'T>`：定容环形队列，满时覆盖；`CircularBufferIterator<'a>`：定容缓存迭代器（容量 99），支持回退重读
- `CompletionObserver<'p>`：`IObserver` 的完成回调封装

### 字符串与文本

纯函数式的字符串处理，不依赖正则的走手写扫描。

- `String`：运算符与大小写/截断/前后缀等补充
- `Char`：字符分类（汉字、ASCII、数字等）
- `Line`：行级操作（缩进、去缩进、按行规范化）
- `Tsv`：制表符分隔的行 ↔ 单元格数组
- `OrdinalIgnoreCase`：`Ordinal` 忽略大小写的比较运算符
- `RegularExpressions`：正则的 `option` 化封装
- `Utf8bom`：UTF-8 BOM 判定与带 BOM 的 `UTF8Encoding`

### 文件与编码

`File` 是本库唯一的 IO 模块：按 BOM / 内容自动识别编码（UTF-8、UTF-16/32、GBK），并统一返回**编码名 + 文本 / 行数组**，同时提供同步与异步入口。设计取向是"猜错也不崩"——严格解码失败时回退到宽松解码，而非抛异常。

### 数值与进制

- `Byte` / `Hexadecimal`：字符与数值的互转
- `Int64` / `UInt64`：从 `char list` 流式解析整数，失败时返回剩余输入而非异常
- `Decimal`：已标 `[<Obsolete>]`，改用 `JsonNumber`，保留仅为兼容

### 函数式基础

与业务无关的通用构件：`Either` 二选一结果、`Pair` / `Triple` 分组与转换、`Memoization` 线程安全记忆化、`PointFree` 无点风格辅助（`flip` 等）、`ActivePatterns` 把返回 `option` 的函数提升为活动模式、`ComparisonActivePatterns` 比较类活动模式。

### 图算法

- `Graph`：集合列表 → 邻接结构、分组与遍历相关的通用操作
- `Eulerian`：欧拉路径 / 回路的构造

仅覆盖"够用"的一层，不做通用图库；复杂需求请换专门的图库。

### JSON

库内体量最大的一块，**核心是 `FSharp.Idioms.Jsons.Json` 这个不可变、保序、基于 `list` 的 DU**，其余模块都围绕它展开：

- `Jsons/JsonReaders` `Jsons/JsonWriters`：按类型分派的读写单元；`JsonReaderApp` `JsonWriterApp`：分派表与应用逻辑
- `Jsons/JsonRender`：DU → 文本（标准 / 键去引号两种形态）；`JsonCapture` `JsonKeyIndex`：解析侧辅助
- `Json`（模块）：对外门面，含 `from` / `deserialize` / `just` 等
- `JsonString` / `JsonNumber`：字符串转义与数字的词法处理
- `JsonPath`：按路径取值 / 更新 / 枚举
- `JsonNode` `JsonElement` `JsonDocument`：与 `System.Text.Json` 的双向互转

`Json` DU 的结构、访问器语义、编码约定与精度陷阱，见 `FSharp.Idioms/Jsons/Json.fsi` 中的类型与成员文档。

### 反射与字面量

用于**把 F# 值打印成可回读的源码文本**，是一条自洽的小流水线：

- `Reflection/*`：按类型分类的检查器（record / union / list / map / set / option / 数组 / 字典 / 枚举 / 类 …）
- `Literals/TypePrinters` `Literals/TypePrinterApp`：类型 → 文本
- `Literals/ValuePrinters` `Literals/ValuePrinterApp`：值 → 文本
- `Zeros/ZeroUtils` `Zeros/TryZeros`：按类型取"零值"，供反序列化兜底
- `Literal`：对外门面；`FSharpCodeUtils`：F# 标识符与转义序列判定

---

## 使用约定

- **`.fsi` 即契约**：每个 `.fs` 旁边有同名 `.fsi`，列出全部公开面。改实现签名必须同步改 `.fsi`，否则编译失败。`private` 成员不出现在 `.fsi`。
- **文档只在 `.fsi`**：`///` 全部写在签名文件里，生成 `FSharp.Idioms.xml`；`.fs` 不重复，避免两处漂移。
- **源码编码**：全部 UTF-8 with BOM + CRLF。

## 构建与测试

```bash
dotnet build FSharp.Idioms/FSharp.Idioms.fsproj
dotnet build FSharp.Idioms.Tests/FSharp.Idioms.Tests.fsproj
```

本机 .NET 10 + Microsoft.Testing.Platform 下 `dotnet test` 不可用（VSTest 目标已移除），直接在测试 exe 上跑：

```bash
FSharp.Idioms.Tests/bin/Debug/net10.0/FSharp.Idioms.Tests.exe            # 全量
FSharp.Idioms.Tests/bin/Debug/net10.0/FSharp.Idioms.Tests.exe -class FSharp.Idioms.FileTest   # 按类
```

namespace FSharp.Idioms.Jsons

    /// JSON 的值：对象、数组、空、布尔、字符串、数字
    [<RequireQualifiedAccess>]
    type Json =
        | Object of entries: (string * Json) list
        | Array of elements: Json list
        | Null
        | False
        | True
        | String of text: string
        | Number of value: float

        /// 空值 Json.Null
        static member just: unit -> Json

        /// 由数组元素构造 Json.Array
        static member just: [<System.ParamArray>] elements: Json array -> Json

        /// 由元素列表构造 Json.Array
        static member just: elements: Json list -> Json

        /// 由键值对数组构造 Json.Object
        static member
          just: [<System.ParamArray>] entries: (string * Json) array -> Json

        /// 由键值对列表构造 Json.Object
        static member just: entries: (string * Json) list -> Json

        /// 整数转 Json.Number
        static member just: value: int -> Json

        /// 浮点数转 Json.Number
        static member just: value: float -> Json

        /// 字符串转 Json.String
        static member just: value: string -> Json

        /// 布尔值转 Json.True / Json.False
        static member just: value: bool -> Json

        /// 已废弃，用 assign
        [<System.Obsolete ("Json.assign")>]
        member addProperty: key: string * value: Json -> Json

        /// Object.assign
        member assign: obj2: Json -> Json

        /// Object.assign：保持先来者顺序，取后来者数值
        member assign: entries: (string * Json) seq -> Json

        /// 先来者赢，后来者只补充缺失的键
        member coalesce: obj2: Json -> Json

        /// 保持先来者顺序，先来者赢，后来者补充coalesce
        member coalesce: entries: (string * Json) seq -> Json

        /// 取布尔值；非布尔时报错
        member getBooleanValue: unit -> bool

        /// 取数组元素；非数组时报错
        member getElements: unit -> Json list

        /// 取对象键值对；非对象时报错
        member getEntries: unit -> (string * Json) list

        /// 取字符串；非字符串时报错
        member getText: unit -> string

        /// 取数值；非数字时报错
        member getValue: unit -> float

        /// 对象是否含有指定键
        member hasProperty: key: string -> bool

        /// 已废弃，用 assign / setProperty
        [<System.Obsolete ("Json.assign")>]
        member replaceProperty: key: string * value: Json -> Json

        /// 替换数组中指定位置的元素
        member setElement: index: int * value: Json -> Json

        /// 设置对象属性，存在则替换
        member setProperty: propertyName: string * value: Json -> Json

        /// 按键取对象成员，缺失时报错
        member Item: key: string -> Json with get

        /// 按下标取数组元素
        member Item: idx: int -> Json with get

        /// 布尔值属性
        member boolValue: bool

        /// 数组元素属性
        member elements: Json list

        /// 对象键值对属性
        member entries: (string * Json) list

        /// 数值属性
        member floatValue: float

        /// 字符串属性
        member stringText: string

namespace FSharp.Idioms.Jsons

    /// JSON 路径的一段：数组下标或对象键
    type JsonKeyIndex =
        | ArrayIndex of int
        | FieldKey of string

        /// 由 int 或 string 构造
        static member from: obj: obj -> JsonKeyIndex

        /// 还原成 int 或 string
        member toObject: unit -> obj

module FSharp.Idioms.Literal

/// print dynamic value
val stringifyTypeDynamic: tp: System.Type -> string

/// print generic value
val stringifyType<'t> : string

/// print dynamic value
val stringifyDynamic: tp: System.Type -> value: obj -> string

/// print generic value
val stringify: value: 't -> string

/// 取指定类型的默认值（运行时）
val defaultofDynamic: (System.Type -> obj)

/// 取类型参数的默认值
val defaultof<'t> : 't

/// 按 .NET 格式串输出值
val formatValue: format: string -> value: 'T -> string

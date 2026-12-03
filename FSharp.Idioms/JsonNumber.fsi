module FSharp.Idioms.JsonNumber

type private ExponentNumber =
    | Exponent of int
    | OnlyE

    /// 解析指数部分：e / E 后跟有符号整数
    static member parse: chars: char list -> ExponentNumber option * char list

type private RealNumber =
    | Integer of sign: int option * integer: uint64
    | DotEnded of sign: int option * integer: uint64
    | DotNumber of
      sign: int option * integer: uint64 * places: int * fraction: uint64

    /// 解析小数点之前的整数部分
    static member parse: chars: char list -> (RealNumber * char list) option

    /// 获取有效数字（保留原始小数位数信息）
    member significantDigits: unit -> int option * uint64 * int

    /// 转换为浮点数
    member toFloat: unit -> float

/// 解析 JSON 数字字符数组，返回浮点数和剩余字符列表
val take: chars: char list -> float option * char list

///  Try to parse a string as a JSON number. Returns Some(float) if successful, or None if the input is not a valid JSON number.
val tryParse: inp: string -> float option

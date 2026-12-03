[<System.Obsolete ("use `FSharp.Idioms.JsonNumber` instead.")>]
module FSharp.Idioms.Decimal

/// 从头尽可能取出数字字符，直到遇到非法字符。转换为整数，记录位数
val takeDigitsValueAndCount: buff: char list -> int64 * int * char list

/// 取出输入开头的数字，并转化为整数值，保留剩余字符
val takeDigits: buff: char list -> int64 * char list

/// 取出输入开头可能有的‘+’‘-’符号，并转化为整数值，保留剩余字符
val takeSign: chars: char list -> int * char list

/// 取有符号整数，输入开头可能有‘+’‘-’符号
val takeSInt: chars: char list -> int64 * char list

/// 从头解析符合json Number格式的数字: sign? digit+ fraction? exponent?，保留剩余字符
val takeNumber: buff: char list -> float * char list

/// 由符号、整数位、小数位、指数位合成浮点数
val getValue: s: int -> d: int -> n: int -> e: int -> float

///如果输入是有符号整数，解析为整数值
val tryInt: str: string -> int64 option

///如果输入是浮点数的格式，Json Number 解析为浮点数
val tryFloat: str: string -> float option

///直接解析有符号整数，解析失败抛出异常
val parseInt: str: string -> int64

///直接解析浮点数的格式，Json Number，解析失败抛出异常
val parseFloat: str: string -> float

/// 尝试取出输入开头的数字，并转化为整数值，保留剩余字符
/// 如果开头有数字则返回 Some (value, rest)，否则返回 None
val tryTakeDigits: buff: char list -> (int64 * char list) option

/// 尝试取有符号整数，输入开头可能有 '+' '-' 符号
/// 如果成功取出整数则返回 Some (value, rest)，否则返回 None
val tryTakeSInt: chars: char list -> (int64 * char list) option

module FSharp.Idioms.Literals.TypePrinterApp

/// 默认的打印器列表，按顺序尝试
val typePrinters:
  (#System.Type -> ((System.Type -> int -> string) -> int -> string) option) list

/// 根据优先级确定表达式是否带括号
val typeStringify:
  printers: (System.Type ->
               ((System.Type -> int -> string) -> int -> string) option) list ->
    (System.Type -> int -> string)
